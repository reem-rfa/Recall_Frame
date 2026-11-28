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
    private readonly Func<ScreenshotSource, CancellationToken, Task>? _applyMonitoring;
    private ScreenshotSource? _currentSource;
    private bool _loadingControls;
    private bool _busy;

    // MDI navigation keeps pages alive. Track when this page is hidden so a
    // rejected/unsaved path is replaced by the actual SQL setting on return.
    private bool _settingsLoadedOnce;
    private bool _hiddenSinceLastVisit;
    private bool _refreshingWhenReopened;

    // Required by the Visual Studio WinForms Designer.
    // Do NOT use this overload at runtime: it is a preview without database wiring.
    public ScreenshotSourcesForm()
    {
        InitializeComponent();
        // Allow manual path entry so invalid paths can be validated on Save Settings.
        // Browse remains available; no folder is changed until the user saves.
        folderPathTextBox.ReadOnly = false;
        folderPathTextBox.TabStop = true;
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
        _applyMonitoring = applyMonitoring;
        UpdateButtons();
    }

    // Keep the content in the same left-aligned workspace used by MainForm.
    // Keep the settings card responsive inside the MDI workspace.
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
            workspaceLabel.Width = width;
            titleLabel.Width = width;
            subtitleLabel.Width = width;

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
        VisibleChanged += ScreenshotSourcesForm_VisibleChanged;
        browseButton.Click += BrowseButton_Click;
        saveSettingsButton.Click += async (_, _) => await SaveSettingsAsync();
        monitorCheckBox.CheckedChanged += (_, _) => MarkAsChanged();
        subfoldersCheckBox.CheckedChanged += (_, _) => MarkAsChanged();
        folderPathTextBox.TextChanged += (_, _) => MarkAsChanged();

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
        _settingsLoadedOnce = true;
    }

    /// <summary>
    /// MainForm hides MDI pages instead of destroying them. When returning from
    /// another page, discard unsaved UI edits and reload the committed SQL data.
    /// The initial Load event remains responsible for the first load.
    /// </summary>
    private async void ScreenshotSourcesForm_VisibleChanged(object? sender, EventArgs e)
    {
        if (!Visible)
        {
            if (_settingsLoadedOnce)
                _hiddenSinceLastVisit = true;
            return;
        }

        if (!_hiddenSinceLastVisit || !_settingsLoadedOnce ||
            _refreshingWhenReopened || _sourceRepository is null || _busy)
            return;

        _hiddenSinceLastVisit = false;
        _refreshingWhenReopened = true;
        try
        {
            await LoadSettingsAsync();
        }
        finally
        {
            _refreshingWhenReopened = false;
        }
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
                monitorCheckBox.Checked = _currentSource?.MonitorEnabled ?? false;
                subfoldersCheckBox.Checked = _currentSource?.IncludeSubfolders ?? false;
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
        SetStatus("Unsaved changes", Color.FromArgb(175, 105, 32));
        UpdateButtons();
    }

    // Validation 1 — screenshot source folder. Read-only inspection.
    private bool TryValidateScreenshotFolder(out string validPath)
    {
        validPath = string.Empty;
        string input = folderPathTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(input))
            return ShowFolderValidationError("Please select a screenshot folder.");

        // Relative paths depend on the process working directory and can point
        // to the wrong folder when the application is launched elsewhere.
        if (!Path.IsPathFullyQualified(input))
            return ShowFolderValidationError("Enter a full folder path, such as E:\\Screenshots, or use Browse.");

        try
        {
            validPath = Path.GetFullPath(input);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return ShowFolderValidationError("This folder path is not valid. Please check it or use Browse.");
        }

        // The database column/approved repository limits the path to 450 chars.
        if (validPath.Length > 450)
            return ShowFolderValidationError("The folder path cannot exceed 450 characters.");

        if (!Directory.Exists(validPath))
            return ShowFolderValidationError("The selected folder does not exist or cannot be accessed.");

        try
        {
            // Force a directory enumeration now. Directory.Exists alone cannot
            // establish that we can scan the selected folder for images.
            using var entries = Directory.EnumerateFileSystemEntries(validPath).GetEnumerator();
            entries.MoveNext(); // Empty folders are valid.
        }
        catch (UnauthorizedAccessException)
        {
            return ShowFolderValidationError("RecallFrame does not have permission to read this folder.");
        }
        catch (System.Security.SecurityException)
        {
            return ShowFolderValidationError("Windows blocked access to this folder.");
        }
        catch (DirectoryNotFoundException)
        {
            return ShowFolderValidationError("This folder is no longer available. Please select it again.");
        }
        catch (IOException)
        {
            return ShowFolderValidationError("This folder cannot be read right now. Check the drive and try again.");
        }

        return true;
    }

    private bool ShowFolderValidationError(string message)
    {
        SetStatus(message, Color.FromArgb(174, 58, 58));
        folderPathTextBox.Focus();
        folderPathTextBox.SelectAll();
        MessageBox.Show(this, message, "Screenshot Folder Validation",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }

    private async Task SaveSettingsAsync()
    {
        if (_sourceRepository is null || _busy) return;

        // Validation 1: Do not write SQL settings or start monitoring until the
        // selected folder is valid and readable. No test files are created.
        if (!TryValidateScreenshotFolder(out string path))
            return;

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
            // Save deactivation instead of deleting the source row, because
            // historical screenshots may reference its SourceId.
            int savedId = await _sourceRepository.SaveAsync(settings);
            settings.SourceId = savedId;

            _currentSource = settings.MonitorEnabled ? settings : null;
            _loadingControls = true;
            try
            {
                folderPathTextBox.Text = settings.MonitorEnabled
                    ? settings.FolderPath : string.Empty;
                monitorCheckBox.Checked = settings.MonitorEnabled;
                if (!settings.MonitorEnabled)
                    subfoldersCheckBox.Checked = false;
            }
            finally { _loadingControls = false; }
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
                    : "Stopped — folder unlinked; Sync Now will not scan it",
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

    }

    private void SetStatus(string message, Color foreground)
    {
        statusLabel.Text = message;
        statusLabel.ForeColor = foreground;
        toolTip.SetToolTip(statusLabel, message);
    }
}
