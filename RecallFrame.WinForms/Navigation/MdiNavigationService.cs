using RecallFrame.Core.DTOs;
using RecallFrame.Core.Interfaces;
using RecallFrame.WinForms.Forms.Platform;

namespace RecallFrame.WinForms.Navigation;

public sealed class MdiNavigationService : INavigationService
{
    private readonly MainForm mainForm;
    private readonly Dictionary<string, Form> openPages = new(StringComparer.OrdinalIgnoreCase);

    public MdiNavigationService(MainForm mainForm) => this.mainForm = mainForm;

    public void OpenHome() => OpenPage("home", "Home", "Your screenshot workspace is ready.");
    public void OpenScreenshotSources() => OpenPage("sources", "Screenshot Sources", "Connect and manage the places where screenshots are collected.");
    public void OpenProcessingStatus() => OpenPage("processing", "Processing Status", "Monitor OCR and image processing jobs.");
    public void OpenScreenshotDetails(int screenshotId) => OpenPage($"details:{screenshotId}", "Screenshot Details", $"Details for screenshot #{screenshotId}.");
    public void OpenOcrReader(int screenshotId) => OpenPage($"ocr:{screenshotId}", "OCR Reader", $"OCR text for screenshot #{screenshotId}.");
    public void OpenAiDescription(int screenshotId) => OpenPage($"ai:{screenshotId}", "AI Description", $"AI-generated description for screenshot #{screenshotId}.");
    public void OpenSmartSearch() => OpenPage("smart-search", "Smart Search", "Search your screenshot library by text, tags, and meaning.");

    public void OpenSearchResults(SearchCriteria criteria)
    {
        string query = criteria?.Query ?? string.Empty;
        OpenPage($"results:{query}", "Search Results", $"Results for \"{query}\".");
    }

    public void OpenImagePreview(int screenshotId) => OpenPage($"preview:{screenshotId}", "Image Preview", $"Preview for screenshot #{screenshotId}.");
    public void OpenCollections() => OpenPage("collections", "Collections", "Organize screenshots into curated collections.");
    public void OpenFavorites() => OpenPage("favorites", "Favorites", "Your favorite screenshots appear here.");
    public void OpenStatistics() => OpenPage("statistics", "Statistics", "Insights into your screenshot library.");

    private void OpenPage(string key, string title, string description)
    {
        if (openPages.TryGetValue(key, out Form? existing) && !existing.IsDisposed)
        {
            mainForm.ActivateTabbedPage(existing);
            return;
        }

        TemporaryNavigationForm page = new(title, description)
        {
            MdiParent = mainForm,
            FormBorderStyle = FormBorderStyle.None,
            WindowState = FormWindowState.Normal,
            ShowInTaskbar = false,
            Tag = false
        };
        page.FormClosed += (_, _) => openPages.Remove(key);
        openPages[key] = page;
        page.Show();
        // Some WinForms MDI transitions can restore window chrome on Show().
        page.WindowState = FormWindowState.Normal;
        page.FormBorderStyle = FormBorderStyle.None;
        page.ControlBox = false;
        mainForm.RegisterMdiPage(page);
    }
}

internal sealed class TemporaryNavigationForm : Form
{
    public TemporaryNavigationForm(string title, string description)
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
            Text = description + Environment.NewLine + Environment.NewLine +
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
