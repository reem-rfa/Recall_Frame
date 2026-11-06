using System.ComponentModel;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;

namespace RecallFrame.WinForms.Forms.Platform;

/// <summary>
/// Displays the single screenshot-folder configuration and persists it via ISourceRepository.
/// Folder watching and OCR are deliberately not implemented in this form.
/// </summary>
public partial class ScreenshotSourcesForm : Form
{
    private readonly ISourceRepository? _sourceRepository;
    private readonly Func<ScreenshotSource, CancellationToken, Task>? _scanNow;
    private readonly Func<ScreenshotSource, CancellationToken, Task>? _applyMonitoring;
    private ScreenshotSource? _currentSource;
    private CancellationTokenSource? _scanCancellation;
    private bool _loadingControls;
    private bool _busy;
    private bool _unsavedChanges;

    // Required by the Visual Studio WinForms Designer.
    // Do NOT use this overload at runtime: it is a preview without database wiring.
    public ScreenshotSourcesForm()
    {
        InitializeComponent();
        WireEvents();
        viewportPanel.ClientSizeChanged += (_, _) => FitWorkspaceWidth();
        FitWorkspaceWidth();
        SetStatus("Not configured", Color.FromArgb(112, 126, 144));
        UpdateButtons();
    }

    // Call this overload from the application's navigation/composition layer.
    public ScreenshotSourcesForm(
        ISourceRepository sourceRepository,
        Func<ScreenshotSource, CancellationToken, Task>? scanNow = null,
        Func<ScreenshotSource, CancellationToken, Task>? applyMonitoring = null) : this()
    {
        _sourceRepository = sourceRepository ?? throw new ArgumentNullException(nameof(sourceRepository));
        _scanNow = scanNow;
        _applyMonitoring = applyMonitoring;
        UpdateButtons();
    }

    // Keep the content in the same left-aligned workspace used by MainForm.
    // Keep both setting and scan cards responsive inside the MDI workspace.
    private bool _fittingWorkspace;

    private void FitWorkspaceWidth()
    {
        if (_fittingWorkspace || IsDisposed || Disposing) return;
        _fittingWorkspace = true;
        try
        {
            float scale = DeviceDpi / 96f;
            int gutter = (int)Math.Round(44 * scale);
            int maxWidth = (int)Math.Round(980 * scale);
            int minWidth = (int)Math.Round(520 * scale);
            int usable = Math.Max(0, viewportPanel.ClientSize.Width - gutter * 2);
            int width = Math.Max(minWidth, Math.Min(maxWidth, usable));

            if (cardFrame.Width != width) cardFrame.Width = width;
            if (scanFrame.Width != width) scanFrame.Width = width;
            workspaceLabel.Width = width;
            titleLabel.Width = width;
            subtitleLabel.Width = width;
            footerHintLabel.Width = width;

            // Scroll rather than overlap when an exceptionally narrow MDI area is used.
            var scrollSize = new Size(gutter * 2 + width, pagePanel.Height);
            if (viewportPanel.AutoScrollMinSize != scrollSize)
                viewportPanel.AutoScrollMinSize = scrollSize;
        }
        finally { _fittingWorkspace = false; }
    }

    private void WireEvents()
    {
        Load += ScreenshotSourcesForm_Load;
        FormClosed += (_, _) =>
        {
            _scanCancellation?.Cancel();
            _scanCancellation?.Dispose();
        };
        browseButton.Click += BrowseButton_Click;
        saveSettingsButton.Click += async (_, _) => await SaveSettingsAsync();
        scanNowButton.Click += async (_, _) => await ScanNowAsync();
        monitorCheckBox.CheckedChanged += (_, _) => MarkAsChanged();
        subfoldersCheckBox.CheckedChanged += (_, _) => MarkAsChanged();
        folderPathTextBox.TextChanged += (_, _) => MarkAsChanged();

        toolTip.SetToolTip(scanNowButton,
            "Scan the saved folder and register images as Pending jobs. Uses SQL Server.");
    }

    private async void ScreenshotSourcesForm_Load(object? sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return;

        if (_sourceRepository is null)
        {
            SetStatus("Preview mode: repository not connected", Color.FromArgb(175, 105, 32));
            UpdateButtons();
            return;
        }

        await LoadSettingsAsync();
    }

    private async Task LoadSettingsAsync()
    {
        if (_sourceRepository is null) return;
        SetBusy(true);
        SetStatus("Loading saved settings...", Color.FromArgb(70, 83, 101));
        try
        {
            _currentSource = await _sourceRepository.GetCurrentAsync();
            _loadingControls = true;
            try
            {
                folderPathTextBox.Text = _currentSource?.FolderPath ?? string.Empty;
                monitorCheckBox.Checked = _currentSource?.MonitorEnabled ?? true;
                subfoldersCheckBox.Checked = _currentSource?.IncludeSubfolders ?? false;
                _unsavedChanges = false;
            }
            finally { _loadingControls = false; }

            SetStatus(_currentSource is null
                    ? "Not configured"
                    : "Saved settings loaded — scanning ready",
                _currentSource is null
                    ? Color.FromArgb(112, 126, 144)
                    : Color.FromArgb(58, 105, 160));
        }
        catch (Exception ex)
        {
            SetStatus("Could not load settings", Color.FromArgb(174, 58, 58));
            MessageBox.Show(this, "Failed to read screenshot folder settings.\n\n" + ex.Message,
                "RecallFrame - Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { SetBusy(false); }
    }

    private void BrowseButton_Click(object? sender, EventArgs e)
    {
        using FolderBrowserDialog picker = new()
        {
            Description = "Select the folder where Windows saves your screenshots",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = true
        };

        if (Directory.Exists(folderPathTextBox.Text))
            picker.SelectedPath = folderPathTextBox.Text;

        if (picker.ShowDialog(this) == DialogResult.OK)
            folderPathTextBox.Text = picker.SelectedPath;
    }

    private void MarkAsChanged()
    {
        if (_loadingControls) return;
        _unsavedChanges = true;
        SetStatus("Unsaved changes", Color.FromArgb(175, 105, 32));
        UpdateButtons();
    }

    private async Task SaveSettingsAsync()
    {
        if (_sourceRepository is null || _busy) return;

        string path = folderPathTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
        {
            SetStatus("Choose an existing folder", Color.FromArgb(174, 58, 58));
            MessageBox.Show(this, "Select an existing screenshot folder using Browse.",
                "Folder Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try { path = Path.GetFullPath(path); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            MessageBox.Show(this, "The folder path is invalid.\n\n" + ex.Message,
                "Invalid Path", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (path.Length > 450)
        {
            MessageBox.Show(this, "The folder path cannot exceed 450 characters.",
                "Path Too Long", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var settings = new ScreenshotSource
        {
            SourceId = _currentSource?.SourceId ?? 0,
            FolderPath = path,
            MonitorEnabled = monitorCheckBox.Checked,
            IncludeSubfolders = subfoldersCheckBox.Checked
        };

        // Explicit consent before StartAsync: it scans all existing images in the folder.
        // Declining means nothing is changed in SQL or the running watcher.
        if (settings.MonitorEnabled && _applyMonitoring is not null)
        {
            DialogResult answer = MessageBox.Show(this,
                "Enabling automatic monitoring will register existing and new images " +
                "in the following folder:\n\n" + path + "\n\n" +
                "Please use an EMPTY TEST FOLDER for the first run.\n\n" +
                "Save the settings and start monitoring?",
                "Confirm Folder Monitoring", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                SetStatus("Save canceled — monitoring not changed", Color.FromArgb(175, 105, 32));
                return;
            }
        }

        SetBusy(true);
        SetStatus("Saving settings...", Color.FromArgb(70, 83, 101));
        try
        {
            int savedId = await _sourceRepository.SaveAsync(settings);
            settings.SourceId = savedId;
            _currentSource = settings;
            _loadingControls = true;
            try { folderPathTextBox.Text = settings.FolderPath; }
            finally { _loadingControls = false; }
            _unsavedChanges = false;
        }
        catch (Exception ex)
        {
            SetStatus("Save failed", Color.FromArgb(174, 58, 58));
            MessageBox.Show(this, "Could not save screenshot folder settings.\n\n" + ex.Message,
                "RecallFrame - Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetBusy(false);
            return;
        }

        try
        {
            if (_applyMonitoring is not null)
                await _applyMonitoring(settings, CancellationToken.None);
            SetStatus(settings.MonitorEnabled
                    ? "Saved — monitoring active; new images create Pending jobs"
                    : "Saved — monitoring disabled (Scan Now remains available)",
                Color.FromArgb(47, 112, 82));
        }
        catch (Exception ex)
        {
            // SQL save is complete even if starting FileSystemWatcher fails.
            SetStatus("Saved, but monitoring could not start", Color.FromArgb(174, 58, 58));
            MessageBox.Show(this,
                "Settings were saved, but monitoring failed to start.\n\n" + ex.Message,
                "RecallFrame - Monitoring Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally { SetBusy(false); }
    }

    // Manual scan works even when automatic monitoring is off.
    private async Task ScanNowAsync()
    {
        if (_busy || _unsavedChanges || _scanNow is null || _currentSource is null)
            return;

        SetBusy(true);
        _scanCancellation = new CancellationTokenSource();
        SetStatus("Scanning screenshots...", Color.FromArgb(70, 83, 101));
        try
        {
            await _scanNow(_currentSource, _scanCancellation.Token);
            SetStatus("Scan request completed", Color.FromArgb(47, 112, 82));
        }
        catch (OperationCanceledException) when (_scanCancellation.IsCancellationRequested)
        {
            SetStatus("Scan canceled", Color.FromArgb(175, 105, 32));
        }
        catch (Exception ex)
        {
            SetStatus("Scan failed", Color.FromArgb(174, 58, 58));
            MessageBox.Show(this, "The screenshot scan failed.\n\n" + ex.Message,
                "RecallFrame - Scan Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _scanCancellation?.Dispose();
            _scanCancellation = null;
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        browseButton.Enabled = !busy;
        folderPathTextBox.Enabled = !busy;
        monitorCheckBox.Enabled = !busy;
        subfoldersCheckBox.Enabled = !busy;
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        saveSettingsButton.Enabled = _sourceRepository is not null && !_busy;
        scanNowButton.Enabled = _scanNow is not null && _currentSource is not null
            && !_busy && !_unsavedChanges;
    }

    private void SetStatus(string message, Color foreground)
    {
        statusLabel.Text = message;
        statusLabel.ForeColor = foreground;
        toolTip.SetToolTip(statusLabel, message);
    }
}
