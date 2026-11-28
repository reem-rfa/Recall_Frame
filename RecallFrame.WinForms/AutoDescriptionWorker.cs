using System.Diagnostics;
using System.Net;
using System.Text.Json;
using RecallFrame.Core.Interfaces;
using RecallFrame.DataAccess.Repositories;
using RecallFrame.Services.AI;

namespace RecallFrame.WinForms;

internal sealed record DescriptionApproval(int SourceId, string FolderPath, bool IncludeSubfolders);

internal sealed class AutoDescriptionWorker
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(4);
    private static readonly TimeSpan ProviderBackoff = TimeSpan.FromMinutes(1);
    private readonly string _settingsPath;
    private readonly IImageDescriptionService? _describer;
    private readonly Func<DescriptionApproval, int, CancellationToken, Task<(int Id, string Path)?>> _getNext;
    private readonly Func<int, string, CancellationToken, Task> _save;
    private readonly CancellationTokenSource _stop = new();
    private readonly object _gate = new();
    private volatile DescriptionApproval? _approval;
    private volatile string _status = "Waiting for screenshots.";
    private CancellationTokenSource? _request;
    private Task? _loop;

    public AutoDescriptionWorker() : this(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RecallFrame", "automatic-descriptions.json"),
        LoadProvider(),
        new ScreenshotRepository())
    {
    }

    private AutoDescriptionWorker(string settingsPath, IImageDescriptionService? describer, ScreenshotRepository screenshots)
        : this(settingsPath, describer,
            (approval, afterId, token) => screenshots.GetNextForAutoDescriptionAsync(
                approval.SourceId, approval.FolderPath, approval.IncludeSubfolders, afterId, token),
            screenshots.SaveAutoDescriptionIfEmptyAsync)
    {
    }

    internal AutoDescriptionWorker(
        string settingsPath,
        IImageDescriptionService? describer,
        Func<DescriptionApproval, int, CancellationToken, Task<(int Id, string Path)?>> getNext,
        Func<int, string, CancellationToken, Task> save)
    {
        _settingsPath = settingsPath;
        _describer = describer;
        _getNext = getNext;
        _save = save;
        _approval = ReadApproval();
    }

    public bool IsConfigured => _describer is not null;
    public DescriptionApproval? Approval => _approval;
    public string Status => _status;

    public void Apply(DescriptionApproval? approval)
    {
        lock (_gate)
        {
            if (approval == ReadApproval() && approval == _approval)
                return;

            Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
            string pendingPath = _settingsPath + "." + Guid.NewGuid().ToString("N");
            try
            {
                File.WriteAllText(pendingPath, JsonSerializer.Serialize(approval));
                File.Move(pendingPath, _settingsPath, overwrite: true);
            }
            finally
            {
                if (File.Exists(pendingPath))
                    File.Delete(pendingPath);
            }

            _approval = approval;
            _status = "Waiting for screenshots.";
            _request?.Cancel();
        }
    }

    public void Start() => _loop ??= Task.Run(() => RunAsync(_stop.Token));

    public async Task StopAsync()
    {
        await _stop.CancelAsync().ConfigureAwait(false);
        if (_loop is not null)
            await _loop.ConfigureAwait(false);
        _stop.Dispose();
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        DescriptionApproval? previousApproval = null;
        int afterId = 0;
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var approval = RefreshApproval();
                if (!ReferenceEquals(previousApproval, approval))
                {
                    previousApproval = approval;
                    afterId = 0;
                }

                TimeSpan delay = PollInterval;
                if (approval is not null && _describer is not null)
                {
                    try
                    {
                        // Another RecallFrame window may use the same local settings and database.
                        using var lease = TryTakeWorkerLease();
                        if (lease is not null && ReferenceEquals(RefreshApproval(), approval))
                        {
                            var next = await _getNext(approval, afterId, cancellationToken);
                            if (next is { } screenshot)
                            {
                                await DescribeAsync(approval, screenshot, cancellationToken);
                                afterId = screenshot.Id;
                            }
                        }
                    }
                    catch (HttpRequestException error)
                    {
                        _status = error.Message + " Automatic retry in one minute.";
                        delay = ProviderBackoff;
                    }
                    catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                    {
                        // Approval changed during the request, or the provider timed out.
                        if (ReferenceEquals(_approval, approval))
                        {
                            _status = "Gemini timed out. Automatic retry in one minute.";
                            delay = ProviderBackoff;
                        }
                    }
                    catch (Exception error) when (!cancellationToken.IsCancellationRequested)
                    {
                        Debug.WriteLine("[Automatic descriptions] " + error.Message);
                        _status = "Could not read or save screenshots. Retrying in one minute.";
                        delay = ProviderBackoff;
                    }
                }

                await Task.Delay(delay, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
    }

    private async Task DescribeAsync(
        DescriptionApproval approval, (int Id, string Path) screenshot,
        CancellationToken cancellationToken)
    {
        if (!ReferenceEquals(RefreshApproval(), approval) ||
            !IsApprovedPath(approval, screenshot.Path) || !File.Exists(screenshot.Path))
            return;

        CancellationTokenSource request;
        lock (_gate)
        {
            if (!ReferenceEquals(_approval, approval))
                return;

            request = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            request.CancelAfter(TimeSpan.FromSeconds(60));
            _request = request;
        }

        try
        {
            _status = "Generating a screenshot description…";
            string description;
            try
            {
                description = (await _describer!.DescribeAsync(screenshot.Path, request.Token)).Trim();
            }
            catch (Exception error) when (error is IOException or InvalidOperationException or NotSupportedException ||
                error is HttpRequestException { StatusCode: HttpStatusCode.BadRequest })
            {
                _status = $"Skipped {Path.GetFileName(screenshot.Path)}. {error.Message}";
                return;
            }

            if (!ReferenceEquals(RefreshApproval(), approval))
                return;

            request.Token.ThrowIfCancellationRequested();
            if (description.Length > 0)
            {
                await _save(screenshot.Id, description[..Math.Min(description.Length, 20_000)], request.Token);
                _status = $"Description saved for {Path.GetFileName(screenshot.Path)}.";
            }
        }
        finally
        {
            lock (_gate)
            {
                _request = null;
                request.Dispose();
            }
        }
    }

    private static bool IsApprovedPath(DescriptionApproval approval, string path)
    {
        string relative = Path.GetRelativePath(approval.FolderPath, path);
        if (Path.IsPathRooted(relative) || relative == ".." ||
            relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            return false;

        return approval.IncludeSubfolders || string.IsNullOrEmpty(Path.GetDirectoryName(relative));
    }

    private DescriptionApproval? ReadApproval()
    {
        try
        {
            if (File.Exists(_settingsPath))
                return JsonSerializer.Deserialize<DescriptionApproval>(File.ReadAllText(_settingsPath));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            Debug.WriteLine("[Automatic descriptions settings] " + error.Message);
        }

        return null;
    }

    private DescriptionApproval? RefreshApproval()
    {
        lock (_gate)
        {
            var stored = ReadApproval();
            if (_approval != stored)
            {
                _approval = stored;
                _status = "Waiting for screenshots.";
            }
            return _approval;
        }
    }

    private FileStream? TryTakeWorkerLease()
    {
        try
        {
            return new FileStream(_settingsPath + ".lock", FileMode.OpenOrCreate,
                FileAccess.ReadWrite, FileShare.None);
        }
        catch (IOException)
        {
            return null;
        }
    }

    private static IImageDescriptionService? LoadProvider()
    {
        try
        {
            return GeminiImageDescriptionService.FromEnvironment(bilingual: true);
        }
        catch (ArgumentException error)
        {
            Debug.WriteLine("[Automatic descriptions Gemini settings] " + error.Message);
            return null;
        }
    }
}
