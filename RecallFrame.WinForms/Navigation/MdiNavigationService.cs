
using RecallFrame.Core.DTOs;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Repositories;
using RecallFrame.Services.Monitoring;
using RecallFrame.WinForms.Forms.Platform;
using System.Diagnostics;

namespace RecallFrame.WinForms.Navigation;

using RecallFrame.DataAccess.Repositories;
using RecallFrame.Services.AI;
using RecallFrame.WinForms.Forms.Content;
using RecallFrame.WinForms.Forms.Library;

public sealed class MdiNavigationService : INavigationService
{
    private readonly MainForm mainForm;

    private readonly Dictionary<string, Form> openPages =
        new(StringComparer.OrdinalIgnoreCase);


    // Shared services for the entire running application.
    private readonly SourceRepository sourceRepository = new();
    private readonly FolderMonitorService folderMonitor;
    private readonly ProcessingQueueService processingQueue;




    

    

    public MdiNavigationService(MainForm mainForm)
    {
        this.mainForm = mainForm;

        // Reuse the existing repositories.
        var screenshots = new ScreenshotRepository();
        var jobs = new ProcessingJobRepository();

        // Shared processing queue.
        processingQueue = new ProcessingQueueService(
            screenshots,
            jobs
        );

        // One monitor instance per application.
        folderMonitor = new FolderMonitorService(
            screenshots,
            processingQueue
        );

        folderMonitor.MonitoringError += ex =>
            Debug.WriteLine("[RecallFrame monitor] " + ex);

        // Restore saved monitoring settings at startup.
        mainForm.Shown += MainForm_Shown;

        // Clean up monitoring when the application closes.
        mainForm.FormClosed += async (_, _) =>
        {
            try
            {
                await folderMonitor.DisposeAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "[RecallFrame monitor cleanup] " + ex
                );
            }
        };
    }

    // START SAVED MONITORING AUTOMATICALLY
    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        try
        {
            ScreenshotSource? source =
                await sourceRepository.GetCurrentAsync();

            if (source is null || !source.MonitorEnabled)
                return;

            if (string.IsNullOrWhiteSpace(source.FolderPath) ||
                !Directory.Exists(source.FolderPath))
            {
                Debug.WriteLine(
                    "[RecallFrame monitor] Saved folder is unavailable."
                );
                return;
            }

            await folderMonitor.StartAsync(source);

            Debug.WriteLine(
                "[RecallFrame monitor] Monitoring started: " +
                source.FolderPath
            );
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                "[RecallFrame monitor startup] " + ex
            );

            MessageBox.Show(
                mainForm,
                "Could not start screenshot monitoring.\n\n" +
                ex.Message,
                "RecallFrame - Monitoring Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    // MANUAL SCANNING
    private Task ScanSavedFolderAsync(
        ScreenshotSource source,
        CancellationToken token)
    {
        return folderMonitor.ScanNowAsync(source, token);
    }

    // APPLY MONITORING SETTINGS
    private Task ApplyMonitorSettingsAsync(
        ScreenshotSource source,
        CancellationToken token)
    {
        return source.MonitorEnabled
            ? folderMonitor.StartAsync(source, token)
            : folderMonitor.StopAsync();
    }

    // HOME SYNC
    // Uses the same saved source and monitoring service.
    private async Task SyncHomeAsync()
    {
        ScreenshotSource? source =
            await sourceRepository.GetCurrentAsync();

        if (source is null ||
            string.IsNullOrWhiteSpace(source.FolderPath) ||
            !Directory.Exists(source.FolderPath))
        {
            throw new InvalidOperationException(
                "Choose a valid screenshot folder in Screenshot Sources first."
            );
        }

        await folderMonitor.ScanNowAsync(
            source,
            CancellationToken.None
        );
    }

    // HOME - REAL FORM
    public void OpenHome() =>
        OpenPage(
            "home",
            "Home",
            "Your screenshot workspace is ready.",
            () =>new HomeForm(
                new ScreenshotRepository(),
                SyncHomeAsync,
                OpenScreenshotSources,
                OpenProcessingStatus,
                OpenScreenshotDetails
            )
        );

    // SCREENSHOT SOURCES
    public void OpenScreenshotSources() =>
        OpenPage(
            "sources",
            "Screenshot Sources",
            "Connect and manage the places where screenshots are collected.",
            () => new ScreenshotSourcesForm(
                sourceRepository,
                ScanSavedFolderAsync,
                ApplyMonitorSettingsAsync
            )
        );

    // PROCESSING STATUS
    public void OpenProcessingStatus() =>
        OpenPage(
            "processing",
            "Processing Status",
            "Monitor OCR and image processing jobs.",
            () => new ProcessingStatusForm(
                new ProcessingStatusReadRepository(),
                processingQueue,
                OpenScreenshotDetails
            )
        );


    // SCREENSHOT DETAILS - REAL FORM
    public void OpenScreenshotDetails(int screenshotId) =>
        OpenPage(
            $"details:{screenshotId}",
            "Screenshot Details",
            $"Details for screenshot #{screenshotId}.",
            () => new ScreenshotDetailsForm(
                screenshotId,
                new ScreenshotRepository(),
                this,
                new TagRepository()
            )
        );

    // OCR READER - REAL FORM
    public void OpenOcrReader(int screenshotId) =>
        OpenPage(
            $"ocr:{screenshotId}",
            "OCR Reader",
            $"OCR text for screenshot #{screenshotId}.",
            () => new OcrReaderForm(
                screenshotId,
                new ScreenshotRepository(),
                this
            )
        );

    // AI DESCRIPTION
    //يسوي generate للوصف
    public void OpenAiDescription(int screenshotId) =>
       OpenPage(
           $"ai:{screenshotId}",
           "AI Description",
           $"AI-generated description for screenshot #{screenshotId}.",
           () => new AiDescriptionForm(
               screenshotId,
               new ScreenshotRepository(),
               this,
               GeminiImageDescriptionService.FromEnvironment()
           )
       );

    // SMART SEARCH
    public void OpenSmartSearch() =>
        OpenPage(
            "smart-search",
            "Smart Search",
            "Search your screenshot library by text, tags, and meaning."
        );

    // SEARCH RESULTS
    public void OpenSearchResults(SearchCriteria criteria)
    {
        string query = criteria?.Query ?? string.Empty;

        OpenPage(
            $"results:{query}",
            "Search Results",
            $"Results for \"{query}\"."
        );
    }

    // IMAGE PREVIEW
    public void OpenImagePreview(int screenshotId) =>
        OpenPage(
            $"preview:{screenshotId}",
            "Image Preview",
            $"Preview for screenshot #{screenshotId}."
        );

    // COLLECTIONS
    public void OpenCollections() =>
         OpenPage(
             "collections",
             "Collections",
             "Organize screenshots into curated collections.",
             () => new CollectionsForm(
                 new CollectionRepository(),
                 new ScreenshotRepository()
             )
         );

    // FAVORITES
    public void OpenFavorites() =>
        OpenPage(
            "favorites",
            "Favorites",
            "Your favorite screenshots appear here.",
            () => new FavoritesForm(
                new ScreenshotRepository(),
                this
            )
        );

    // STATISTICS
    public void OpenStatistics() =>
        OpenPage(
            "statistics",
            "Statistics",
            "Insights into your screenshot library.",
            () => new StatisticsForm(
                new StatisticsRepository()
            )
        );

    // SHARED MDI NAVIGATION
    private void OpenPage(
        string key,
        string title,
        string description,
        Func<Form>? formFactory = null)
    {
        if (openPages.TryGetValue(key, out Form? existing)
            && !existing.IsDisposed)
        {
            mainForm.ActivateTabbedPage(existing);
            return;
        }

        Form page = formFactory?.Invoke()
            ?? new TemporaryNavigationForm(title, description);

        page.Text = title;
        page.MdiParent = mainForm;
        page.FormBorderStyle = FormBorderStyle.None;
        page.WindowState = FormWindowState.Normal;
        page.ShowInTaskbar = false;
        page.Tag = false;

        page.FormClosed += (_, _) => openPages.Remove(key);

        openPages[key] = page;

        page.Show();

        // Keep MDI pages without window chrome.
        page.WindowState = FormWindowState.Normal;
        page.FormBorderStyle = FormBorderStyle.None;
        page.ControlBox = false;

        mainForm.RegisterMdiPage(page);
    }
}

// TEMPORARY PAGES FOR SCREENS NOT YET INTEGRATED
internal sealed class TemporaryNavigationForm : Form
{
    public TemporaryNavigationForm(
        string title,
        string description)
    {
        Text = title;
        BackColor = Color.FromArgb(247, 249, 248);
        Padding = new Padding(44, 38, 44, 38);
        StartPosition = FormStartPosition.Manual;

        Label eyebrow = new()
        {
            AutoSize = true,
            ForeColor = Color.FromArgb(65, 126, 104),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Text = "RECALLFRAME WORKSPACE"
        };

        Label heading = new()
        {
            AutoSize = true,
            ForeColor = Color.FromArgb(30, 42, 37),
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            Text = title,
            Margin = new Padding(0, 12, 0, 12)
        };

        Label body = new()
        {
            AutoSize = true,
            MaximumSize = new Size(680, 0),
            ForeColor = Color.FromArgb(96, 111, 104),
            Font = new Font("Segoe UI", 11F),
            Text = description + Environment.NewLine +
                   Environment.NewLine +
                   "This destination is pending integration with its student-owned screen."
        };

        FlowLayoutPanel content = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false
        };

        content.Controls.Add(eyebrow);
        content.Controls.Add(heading);
        content.Controls.Add(body);

        Controls.Add(content);
    }
}


