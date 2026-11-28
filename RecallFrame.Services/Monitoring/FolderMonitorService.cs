using System.Buffers.Binary;
using System.Data.Common;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;

namespace RecallFrame.Services.Monitoring;

/// <summary>
/// Reconciles an approved screenshot folder into SQL and queues Pending jobs.
/// Uses FileSystemWatcher plus periodic reconciliation to recover missed events.
/// The application must explicitly call StartAsync after loading saved settings.
/// </summary>
public sealed class FolderMonitorService : IAsyncDisposable
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".bmp"
    };

    private readonly IScreenshotRepository _screenshots;
    private readonly IProcessingQueueService _queue;
    private readonly SemaphoreSlim _scanGate = new(1, 1);
    private readonly SemaphoreSlim _configGate = new(1, 1);
    private readonly object _stateLock = new();
    private readonly HashSet<string> _seenInThisSession = new(StringComparer.OrdinalIgnoreCase);

    private ScreenshotSource? _currentSource;
    private FileSystemWatcher? _watcher;
    private CancellationTokenSource? _watchCancellation;
    private Task? _reconciliationTask;
    private bool _disposed;
    private int _scheduledScan;

    /// <summary>Observability hook. The caller can log or display errors.</summary>
    public event Action<Exception>? MonitoringError;

    public FolderMonitorService(IScreenshotRepository screenshots, IProcessingQueueService queue)
    {
        _screenshots = screenshots ?? throw new ArgumentNullException(nameof(screenshots));
        _queue = queue ?? throw new ArgumentNullException(nameof(queue));
    }

    /// <summary>
    /// Enables live monitoring when MonitorEnabled=true. Also scans files
    /// already in the folder so new files from an offline session are found.
    /// </summary>
    public async Task StartAsync(ScreenshotSource source, CancellationToken cancellationToken = default)
    {
        ValidateSource(source);
        await _configGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ThrowIfDisposed();
            await StopCoreAsync().ConfigureAwait(false);
            if (!source.MonitorEnabled) return;

            var snapshot = CopySource(source);
            var lifetime = new CancellationTokenSource();
            var watcher = new FileSystemWatcher(snapshot.FolderPath)
            {
                Filter = "*.*",
                IncludeSubdirectories = snapshot.IncludeSubfolders,
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size,
                InternalBufferSize = 32 * 1024
            };

            watcher.Created += OnFileChanged;
            watcher.Changed += OnFileChanged;
            watcher.Deleted += OnFileDeleted;
            watcher.Renamed += OnFileRenamed;
            watcher.Error += OnWatcherError;

            lock (_stateLock)
            {
                _currentSource = snapshot;
                _watchCancellation = lifetime;
                _watcher = watcher;
                _seenInThisSession.Clear();
            }

            watcher.EnableRaisingEvents = true;
            _reconciliationTask = ReconcilePeriodicallyAsync(snapshot, lifetime.Token);

            // Initial catch-up happens only for a saved/approved source.
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken, lifetime.Token);
            await ScanNowAsync(snapshot, linked.Token).ConfigureAwait(false);
        }
        catch
        {
            await StopCoreAsync().ConfigureAwait(false);
            throw;
        }
        finally
        {
            _configGate.Release();
        }
    }

    /// <summary>Stops watcher events; already-saved data remain in SQL.</summary>
    public async Task StopAsync()
    {
        await _configGate.WaitAsync().ConfigureAwait(false);
        try { await StopCoreAsync().ConfigureAwait(false); }
        finally { _configGate.Release(); }
    }

    /// <summary>Manual Scan Now works even if automatic monitoring is off.</summary>
    public async Task ScanNowAsync(ScreenshotSource source, CancellationToken cancellationToken = default)
    {
        ValidateSource(source);
        ThrowIfDisposed();
        await _scanGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var options = new EnumerationOptions
            {
                RecurseSubdirectories = source.IncludeSubfolders,
                IgnoreInaccessible = true,
                AttributesToSkip = FileAttributes.ReparsePoint
            };

            foreach (string path in Directory.EnumerateFiles(source.FolderPath, "*", options))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!SupportedExtensions.Contains(Path.GetExtension(path))) continue;
                await RegisterIfReadyAsync(path, source, cancellationToken).ConfigureAwait(false);
            }
            // Reconcile deletions ONLY for this source, never for a previous folder.
            // A missing/unavailable root must never trigger mass deletion.
            await DeleteMissingFromSourceAsync(source, cancellationToken).ConfigureAwait(false);
        }
        finally { _scanGate.Release(); }
    }

    /// <summary>
    /// Remove records for files confirmed missing inside the currently scanned source.
    /// The SQL schema cascades ProcessingJobs, ScreenshotTags and
    /// CollectionScreenshots; OCR, AI and favorite fields live in Screenshots.
    /// Old sources are NEVER scanned when the active source changes.
    /// </summary>
    private async Task DeleteMissingFromSourceAsync(ScreenshotSource source, CancellationToken token)
    {
        string root = Path.GetFullPath(source.FolderPath);
        if (!Directory.Exists(root)) return;

        // Verify that the root can actually be enumerated (File.Exists alone is
        // false for both missing and inaccessible files).
        if (!CanReadDirectory(root)) return;

        var records = await _screenshots.GetFilePathsBySourceAsync(source.SourceId)
            .ConfigureAwait(false);
        foreach (var (id, savedPath) in records)
        {
            token.ThrowIfCancellationRequested();
            if (!BelongsToScan(savedPath, root, source.IncludeSubfolders)) continue;
            if (File.Exists(savedPath)) continue;

            // Debounce delete/rename bursts and temporary atomic file replacements.
            await Task.Delay(600, token).ConfigureAwait(false);
            if (!Directory.Exists(root) || !CanReadDirectory(root)) return;
            if (!IsConfirmedMissing(savedPath)) continue;

            // If OCR is running, its follow-up status write may fail harmlessly;
            // it must not restore a deleted screenshot.
            await _screenshots.DeleteAsync(id).ConfigureAwait(false);
            lock (_stateLock) _seenInThisSession.Remove(Path.GetFullPath(savedPath));
        }
    }

    private static bool BelongsToScan(string filePath, string root, bool includeSubfolders)
    {
        string relative = Path.GetRelativePath(root, Path.GetFullPath(filePath));
        if (Path.IsPathRooted(relative) || relative == ".." ||
            relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
            relative.StartsWith(".." + Path.AltDirectorySeparatorChar, StringComparison.Ordinal))
            return false;
        return includeSubfolders || Path.GetDirectoryName(relative) is null or "";
    }

    private static bool CanReadDirectory(string directory)
    {
        try
        {
            using var iterator = Directory.EnumerateFileSystemEntries(directory).GetEnumerator();
            iterator.MoveNext();
            return true;
        }
        catch (IOException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
    }

    private static bool IsConfirmedMissing(string path)
    {
        if (File.Exists(path)) return false;
        string? parent = Path.GetDirectoryName(path);
        if (parent is null) return false;
        // Never interpret an inaccessible/missing subfolder as permission to
        // purge all of its screenshots; handle individual file deletion only.
        if (!Directory.Exists(parent)) return false;
        // Enumerating the exact parent distinguishes an absent file from a
        // file hidden by File.Exists due to access/IO errors.
        try
        {
            return !Directory.EnumerateFiles(parent, "*", SearchOption.TopDirectoryOnly)
                .Any(p => string.Equals(Path.GetFullPath(p), Path.GetFullPath(path),
                    StringComparison.OrdinalIgnoreCase));
        }
        catch (IOException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
    }

    private async Task RegisterIfReadyAsync(string path, ScreenshotSource source, CancellationToken token)
    {
        path = Path.GetFullPath(path);
        lock (_stateLock)
            if (_seenInThisSession.Contains(path)) return;

        var file = await WaitForStableImageAsync(path, token).ConfigureAwait(false);
        if (file is null) return; // Retry on a later file event or periodic scan.
        if (path.Length > 450 || Path.GetFileName(path).Length > 260) return;

        var title = Path.GetFileNameWithoutExtension(path);
        if (title.Length > 200) title = title[..200];
        int screenshotId;
        try
        {
            screenshotId = await _screenshots.InsertAsync(new ScreenshotItem
            {
                SourceId = source.SourceId,
                FilePath = path,
                FileName = Path.GetFileName(path),
                Title = title,
                CapturedAt = file.Value.CapturedAt,
                FileSize = file.Value.FileSize,
                Width = file.Value.Width,
                Height = file.Value.Height,
                OcrStatus = OcrStatus.Pending
            }).ConfigureAwait(false);
        }
        catch (DbException ex) when (IsSqlUniqueViolation(ex))
        {
            // The existing ScreenshotRepository has no GetByFilePathAsync.
            // Unique index UX_Screenshots_FilePath prevents a second row.
            lock (_stateLock) _seenInThisSession.Add(path);
            return;
        }

        // Do NOT mark as seen until the Pending job exists. If job creation
        // fails, notify the caller. A path lookup is needed to repair an
        // orphaned insert after a crash (requires the leader's approval).
        await _queue.EnqueueAsync(screenshotId).ConfigureAwait(false);
        lock (_stateLock) _seenInThisSession.Add(path);
    }

    private static async Task<ImageMetadata?> WaitForStableImageAsync(
        string path, CancellationToken cancellationToken)
    {
        long lastSize = -1;
        DateTime lastWrite = DateTime.MinValue;

        // Check stability and ability to acquire an exclusive read lock.
        for (int i = 0; i < 12; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var info = new FileInfo(path);
                info.Refresh();
                if (!info.Exists || info.Length <= 0) return null;
                if (info.Length == lastSize && info.LastWriteTimeUtc == lastWrite)
                {
                    using var stream = new FileStream(
                        path, FileMode.Open, FileAccess.Read, FileShare.None);
                    var dimensions = ImageDimensions.TryRead(stream, Path.GetExtension(path));
                    if (dimensions is not null && stream.Length == info.Length)
                        return new ImageMetadata(info.Length, info.LastWriteTime, dimensions.Value.Width,
                            dimensions.Value.Height);
                }
                lastSize = info.Length;
                lastWrite = info.LastWriteTimeUtc;
            }
            catch (IOException) { /* image is still being written */ }
            catch (UnauthorizedAccessException) { return null; }
            await Task.Delay(250, cancellationToken).ConfigureAwait(false);
        }
        return null;
    }

    private async Task ReconcilePeriodicallyAsync(ScreenshotSource source, CancellationToken token)
    {
        try
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
            while (await timer.WaitForNextTickAsync(token).ConfigureAwait(false))
            {
                try { await ScanNowAsync(source, token).ConfigureAwait(false); }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { break; }
                catch (Exception ex) { MonitoringError?.Invoke(ex); }
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
    }

    private void OnFileChanged(object sender, FileSystemEventArgs e) => ScheduleScan();
    private void OnFileDeleted(object sender, FileSystemEventArgs e) => ScheduleScan();
    private void OnFileRenamed(object sender, RenamedEventArgs e) => ScheduleScan();
    private void OnWatcherError(object sender, ErrorEventArgs e)
    {
        MonitoringError?.Invoke(e.GetException());
        ScheduleScan();
    }

    private void ScheduleScan()
    {
        ScreenshotSource? source;
        CancellationToken token;
        lock (_stateLock)
        {
            source = _currentSource;
            token = _watchCancellation?.Token ?? new CancellationToken(true);
        }
        if (source is null || token.IsCancellationRequested) return;

        // Coalesce bursts of Changed/Created events into one scan.
        if (Interlocked.Exchange(ref _scheduledScan, 1) == 1) return;
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(750, token).ConfigureAwait(false);
                await ScanNowAsync(source, token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            catch (Exception ex) { MonitoringError?.Invoke(ex); }
            finally { Interlocked.Exchange(ref _scheduledScan, 0); }
        }, CancellationToken.None);
    }

    private async Task StopCoreAsync()
    {
        FileSystemWatcher? watcher;
        CancellationTokenSource? lifetime;
        Task? reconciliation;
        lock (_stateLock)
        {
            watcher = _watcher;
            lifetime = _watchCancellation;
            reconciliation = _reconciliationTask;
            _watcher = null;
            _watchCancellation = null;
            _reconciliationTask = null;
            _currentSource = null;
        }

        if (watcher is not null)
        {
            watcher.EnableRaisingEvents = false;
            watcher.Created -= OnFileChanged;
            watcher.Changed -= OnFileChanged;
            watcher.Deleted -= OnFileDeleted;
            watcher.Renamed -= OnFileRenamed;
            watcher.Error -= OnWatcherError;
            watcher.Dispose();
        }
        lifetime?.Cancel();
        if (reconciliation is not null)
        {
            try { await reconciliation.ConfigureAwait(false); }
            catch (OperationCanceledException) { }
        }
        lifetime?.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        await StopAsync().ConfigureAwait(false);
        _disposed = true;
        _scanGate.Dispose();
        _configGate.Dispose();
    }

    private void ThrowIfDisposed()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(FolderMonitorService));
    }

    private static ScreenshotSource CopySource(ScreenshotSource source) => new()
    {
        SourceId = source.SourceId,
        FolderPath = Path.GetFullPath(source.FolderPath),
        MonitorEnabled = source.MonitorEnabled,
        IncludeSubfolders = source.IncludeSubfolders
    };

    private static void ValidateSource(ScreenshotSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.SourceId <= 0)
            throw new ArgumentException("Save the folder in SQL before scanning it.", nameof(source));
        if (string.IsNullOrWhiteSpace(source.FolderPath) || !Directory.Exists(source.FolderPath))
            throw new DirectoryNotFoundException("The configured screenshot folder does not exist.");
    }

    private static bool IsSqlUniqueViolation(DbException ex)
    {
        var number = ex.GetType().GetProperty("Number")?.GetValue(ex);
        return number is int n && (n == 2601 || n == 2627);
    }

    private readonly record struct ImageMetadata(long FileSize, DateTime CapturedAt, int Width, int Height);

    /// <summary>Minimal PNG/JPEG/BMP size reader, avoiding new NuGet dependencies.</summary>
    private static class ImageDimensions
    {
        public static (int Width, int Height)? TryRead(Stream stream, string extension)
        {
            try
            {
                stream.Position = 0;
                return extension.ToLowerInvariant() switch
                {
                    ".png" => ReadPng(stream),
                    ".bmp" => ReadBmp(stream),
                    ".jpg" or ".jpeg" => ReadJpeg(stream),
                    _ => null
                };
            }
            catch (IOException) { return null; }
            catch (ArgumentException) { return null; }
        }

        private static (int Width, int Height)? ReadPng(Stream stream)
        {
            Span<byte> header = stackalloc byte[24];
            stream.ReadExactly(header);
            ReadOnlySpan<byte> signature = stackalloc byte[] { 137, 80, 78, 71, 13, 10, 26, 10 };
            if (!header[..8].SequenceEqual(signature) ||
                !header.Slice(12, 4).SequenceEqual("IHDR"u8)) return null;
            uint w = BinaryPrimitives.ReadUInt32BigEndian(header.Slice(16, 4));
            uint h = BinaryPrimitives.ReadUInt32BigEndian(header.Slice(20, 4));
            return w > 0 && h > 0 && w <= int.MaxValue && h <= int.MaxValue
                ? ((int)w, (int)h) : null;
        }

        private static (int Width, int Height)? ReadBmp(Stream stream)
        {
            Span<byte> header = stackalloc byte[26];
            stream.ReadExactly(header);
            if (header[0] != 'B' || header[1] != 'M') return null;
            int w = BinaryPrimitives.ReadInt32LittleEndian(header.Slice(18, 4));
            int h = BinaryPrimitives.ReadInt32LittleEndian(header.Slice(22, 4));
            return w > 0 && h != 0 && h != int.MinValue ? (w, Math.Abs(h)) : null;
        }

        private static (int Width, int Height)? ReadJpeg(Stream stream)
        {
            if (stream.ReadByte() != 0xFF || stream.ReadByte() != 0xD8) return null;
            while (stream.Position < stream.Length)
            {
                int prefix;
                do { prefix = stream.ReadByte(); }
                while (prefix != -1 && prefix != 0xFF);
                if (prefix == -1) return null;
                int marker;
                do { marker = stream.ReadByte(); }
                while (marker == 0xFF);
                if (marker < 0 || marker == 0xD9 || marker == 0xDA) return null;
                if (marker is 0x01 or >= 0xD0 and <= 0xD7) continue;
                int hi = stream.ReadByte();
                int lo = stream.ReadByte();
                if (hi < 0 || lo < 0) return null;
                int length = (hi << 8) | lo;
                if (length < 2 || stream.Length - stream.Position < length - 2) return null;
                bool isSof = marker is >= 0xC0 and <= 0xCF &&
                    marker is not (0xC4 or 0xC8 or 0xCC);
                if (isSof)
                {
                    if (length < 7) return null;
                    int precision = stream.ReadByte();
                    int h1 = stream.ReadByte(), h2 = stream.ReadByte();
                    int w1 = stream.ReadByte(), w2 = stream.ReadByte();
                    if (precision < 0 || h1 < 0 || h2 < 0 || w1 < 0 || w2 < 0) return null;
                    int width = (w1 << 8) | w2, height = (h1 << 8) | h2;
                    return width > 0 && height > 0 ? (width, height) : null;
                }
                stream.Position += length - 2;
            }
            return null;
        }
    }
}
