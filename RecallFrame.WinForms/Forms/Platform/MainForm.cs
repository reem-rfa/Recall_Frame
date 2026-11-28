
using RecallFrame.WinForms.Navigation;
using RecallFrame.WinForms.Controls;

namespace RecallFrame.WinForms.Forms.Platform;

public partial class MainForm : Form
{
    private readonly MdiNavigationService navigationService;
    internal AutoDescriptionWorker AutoDescriptions { get; } = new();

    private MdiClient? mdiSurface;
    private bool arrangingWorkspace;
    private bool switchingPage;

    private float navigationFontSize = 9.5F;

    public MainForm()
    {
        InitializeComponent();

        // Do not display a fabricated screenshot count.
        libraryStatusLabel.Text = "Ready";

        mainMenuStrip.Dock = DockStyle.None;
        sidebarPanel.Resize += (_, _) => LayoutSidebarContents();

        navigationService = new MdiNavigationService(this);
        WireNavigationButtons();

        // Build the accessible File | Library | Tools | Help menu.
        ConfigureRecallFrameMenu();

        // Restore saved Light/Dark preference and apply the visual theme.
        InitializeRecallFrameAppearance();

        MdiChildActivate += (_, _) => SyncActiveMdiPage();
        Resize += (_, _) => LayoutWorkspaceArea();
        sidebarPanel.SizeChanged += (_, _) => LayoutWorkspaceArea();
        sidebarSplitter.SplitterMoved += (_, _) => LayoutWorkspaceArea();
    }

    private int ScalePx(int px) =>
        (int)Math.Round(px * DeviceDpi / 96f);

    private void LayoutSidebarContents()
    {
        if (sidebarPanel.ClientSize.Width <= 0 ||
            sidebarPanel.ClientSize.Height <= 0)
            return;

        int width = sidebarPanel.ClientSize.Width;
        int height = sidebarPanel.ClientSize.Height;
        int brandHeight = ScalePx(92);
        int footerHeight = ScalePx(112);

        brandingPanel.SetBounds(0, 0, width, brandHeight);

        navigationPanel.SetBounds(
            0,
            brandHeight,
            width,
            Math.Max(0, height - brandHeight - footerHeight));

        sidebarFooterPanel.SetBounds(
            0,
            Math.Max(brandHeight, height - footerHeight),
            width,
            footerHeight);

        brandLogo.SetBounds(
            ScalePx(14),
            ScalePx(14),
            Math.Max(0, width - ScalePx(28)),
            ScalePx(62));

        librarySectionLabel.SetBounds(
            ScalePx(19),
            ScalePx(7),
            Math.Max(0, width - ScalePx(32)),
            ScalePx(22));

        Button[] buttons =
        {
            homeButton,
            searchButton,
            processingButton,
            collectionsButton,
            favoritesButton,
            statisticsButton
        };

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].SetBounds(
                ScalePx(12),
                ScalePx(37 + i * 45),
                Math.Max(0, width - ScalePx(24)),
                ScalePx(40));
        }

        sidebarCollapseButton.SetBounds(
            ScalePx(12),
            ScalePx(5),
            Math.Max(0, width - ScalePx(24)),
            ScalePx(38));

        libraryStatusLabel.SetBounds(
            ScalePx(19),
            ScalePx(60),
            Math.Max(0, width - ScalePx(32)),
            ScalePx(19));

        statusLabel.SetBounds(
            ScalePx(19),
            ScalePx(81),
            Math.Max(0, width - ScalePx(32)),
            ScalePx(19));
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        mdiSurface =
            Controls.OfType<MdiClient>().FirstOrDefault();

        if (mdiSurface is not null)
        {
            mdiSurface.Dock = DockStyle.None;
            mdiSurface.BackColor = Color.White;
            mdiSurface.Resize += (_, _) => FitVisibleMdiPage();
        }

        sidebarPanel.Width = ScalePx(230);

        LayoutSidebarContents();
        LayoutWorkspaceArea();

        navigationService.OpenHome();
        SetActiveButton(homeButton);
    }

    internal void EnsureShellZOrder()
    {
        mdiSurface ??=
            Controls.OfType<MdiClient>().FirstOrDefault();

        mdiSurface?.SendToBack();
        sidebarPanel.BringToFront();
        sidebarSplitter.BringToFront();
        mainMenuStrip.BringToFront();
    }

    private void LayoutWorkspaceArea()
    {
        if (arrangingWorkspace || IsDisposed || Disposing)
            return;

        arrangingWorkspace = true;

        try
        {
            mdiSurface ??=
                Controls.OfType<MdiClient>().FirstOrDefault();

            int left = Math.Max(
                sidebarPanel.Right,
                sidebarSplitter.Right);

            int width = Math.Max(
                0,
                ClientSize.Width - left);

            int menuHeight = Math.Max(
                ScalePx(28),
                mainMenuStrip.PreferredSize.Height);

            var menuBounds = new Rectangle(
                left,
                0,
                width,
                menuHeight);

            if (mainMenuStrip.Bounds != menuBounds)
                mainMenuStrip.Bounds = menuBounds;

            if (mdiSurface is not null)
            {
                mdiSurface.Dock = DockStyle.None;

                var contentBounds = new Rectangle(
                    left,
                    menuHeight,
                    width,
                    Math.Max(
                        0,
                        ClientSize.Height - menuHeight));

                if (mdiSurface.Bounds != contentBounds)
                    mdiSurface.Bounds = contentBounds;
            }

            FitVisibleMdiPage();
            EnsureShellZOrder();
        }
        finally
        {
            arrangingWorkspace = false;
        }
    }

    private void WireNavigationButtons()
    {
        homeButton.Click += (_, _) =>
            NavigateFrom(
                homeButton,
                navigationService.OpenHome);

        searchButton.Click += (_, _) =>
            NavigateFrom(
                searchButton,
                navigationService.OpenSmartSearch);

        // Sidebar AI Tools opens AI Description for a selected screenshot.
        // Processing Status remains available through Home and the Window menu.
        processingButton.Click += (_, _) =>
            NavigateFrom(
                processingButton,
                navigationService.OpenAiTools);

        collectionsButton.Click += (_, _) =>
            NavigateFrom(
                collectionsButton,
                navigationService.OpenCollections);

        favoritesButton.Click += (_, _) =>
            NavigateFrom(
                favoritesButton,
                navigationService.OpenFavorites);

        statisticsButton.Click += (_, _) =>
            NavigateFrom(
                statisticsButton,
                navigationService.OpenStatistics);

        sidebarCollapseButton.Click += (_, _) =>
            ShowSettingsPendingMessage();
    }

    private void NavigateFrom(
        Button button,
        Action navigate)
    {
        SetActiveButton(button);
        navigate();
    }

    private void SetActiveButton(Button activeButton)
    {
        foreach (Button button in new[]
        {
            homeButton,
            searchButton,
            processingButton,
            collectionsButton,
            favoritesButton,
            statisticsButton
        })
        {
            button.BackColor = button == activeButton
                ? (IsDarkAppearance ? RecallPalette.NightSelection : RecallPalette.Selection)
                : Color.Transparent;

            button.ForeColor = button == activeButton
                ? (IsDarkAppearance ? RecallPalette.NightAccentText : RecallPalette.AccentText)
                : (IsDarkAppearance ? RecallPalette.NightText : RecallPalette.Body);

            button.Font = new Font(
                "Segoe UI",
                navigationFontSize,
                button == activeButton
                    ? FontStyle.Bold
                    : FontStyle.Regular);
        }
    }

    private void ShowSettingsPendingMessage()
    {
        Rectangle workArea = Screen.FromControl(this).WorkingArea;
        var clientSize = new Size(
            Math.Min(ScalePx(460), workArea.Width - ScalePx(24)),
            Math.Min(ScalePx(360), workArea.Height - ScalePx(48)));
        using Form settings = new()
        {
            Text = "RecallFrame Settings",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            AutoScaleMode = AutoScaleMode.None,
            Font = new Font("Segoe UI", 10F),
            ClientSize = clientSize
        };

        Panel viewport = new() { Dock = DockStyle.Fill, AutoScroll = true };
        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(ScalePx(24), ScalePx(18), ScalePx(24), ScalePx(16)),
            ColumnCount = 1,
            RowCount = 8
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int i = 0; i < layout.RowCount; i++)
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        Label title = new()
        {
            Text = "Appearance Settings",
            Dock = DockStyle.Fill,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, ScalePx(12)),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold)
        };
        Label fontLabel = new()
        {
            Text = "Navigation font size",
            Dock = DockStyle.Fill,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, ScalePx(4)),
            TextAlign = ContentAlignment.MiddleLeft
        };
        ComboBox fontSizeCombo = new()
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, 0, 0, ScalePx(12))
        };
        fontSizeCombo.Items.AddRange(new object[] { "Small", "Normal", "Large" });
        fontSizeCombo.SelectedIndex = navigationFontSize switch
        {
            <= 8.5F => 0,
            >= 11F => 2,
            _ => 1
        };

        Label themeLabel = new()
        {
            Text = "Appearance",
            Dock = DockStyle.Fill,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, ScalePx(4)),
            TextAlign = ContentAlignment.MiddleLeft
        };
        ComboBox themeCombo = new()
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, 0, 0, ScalePx(12))
        };
        themeCombo.Items.AddRange(new object[] { "Light", "Dark" });
        themeCombo.SelectedIndex = IsDarkAppearance ? 1 : 0;

        Label hint = new()
        {
            Text = "Theme is saved for future launches. Font size applies during this session.",
            Dock = DockStyle.Fill,
            AutoSize = true,
            MaximumSize = new Size(Math.Max(1, clientSize.Width - layout.Padding.Horizontal - ScalePx(18)), 0),
            Margin = new Padding(0, 0, 0, ScalePx(14)),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9F)
        };
        Button automaticDescriptions = new()
        {
            Text = "Automatic descriptions…",
            Dock = DockStyle.Fill,
            AutoSize = true,
            MinimumSize = new Size(0, ScalePx(36)),
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 0, 0, ScalePx(10))
        };
        automaticDescriptions.Click += async (_, _) =>
        {
            automaticDescriptions.Enabled = false;
            try
            {
                await ShowAutoDescriptionSettingsAsync(settings);
            }
            finally
            {
                if (!automaticDescriptions.IsDisposed)
                    automaticDescriptions.Enabled = true;
            }
        };
        FlowLayoutPanel actions = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Margin = Padding.Empty
        };
        Button apply = new()
        {
            Text = "Apply",
            AutoSize = true,
            MinimumSize = new Size(ScalePx(105), ScalePx(36)),
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(ScalePx(10), ScalePx(4), 0, 0),
            UseVisualStyleBackColor = false
        };
        Button cancel = new()
        {
            Text = "Cancel",
            AutoSize = true,
            MinimumSize = new Size(ScalePx(95), ScalePx(36)),
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, ScalePx(4), 0, 0),
            DialogResult = DialogResult.Cancel,
            UseVisualStyleBackColor = false
        };

        apply.Click += (_, _) =>
        {
            navigationFontSize = fontSizeCombo.SelectedIndex switch
            {
                0 => 8F,
                2 => 12F,
                _ => 9.5F
            };
            // Use the same selection logic after changing the theme.
            Button active = new[] { homeButton, searchButton, processingButton,
                collectionsButton, favoritesButton, statisticsButton }
                .FirstOrDefault(button => button.Font.Bold) ?? homeButton;
            SetDarkAppearance(themeCombo.SelectedIndex == 1, saveSelection: true);
            SetActiveButton(active);
            settings.DialogResult = DialogResult.OK;
            settings.Close();
        };

        actions.Controls.Add(apply);
        actions.Controls.Add(cancel);
        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(fontLabel, 0, 1);
        layout.Controls.Add(fontSizeCombo, 0, 2);
        layout.Controls.Add(themeLabel, 0, 3);
        layout.Controls.Add(themeCombo, 0, 4);
        layout.Controls.Add(hint, 0, 5);
        layout.Controls.Add(automaticDescriptions, 0, 6);
        layout.Controls.Add(actions, 0, 7);
        viewport.Controls.Add(layout);
        settings.Controls.Add(viewport);
        // Do not use AcceptButton here: Windows draws Apply as a default
        // button with a stronger outer frame than Cancel.
        settings.KeyPreview = true;
        settings.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter &&
                !fontSizeCombo.DroppedDown && !themeCombo.DroppedDown)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                apply.PerformClick();
            }
        };
        settings.CancelButton = cancel;
        ApplyAppearanceToDialog(settings);

        // Match the exact same border treatment AFTER dark/light styling.
        Color actionBorder = IsDarkAppearance
            ? Color.FromArgb(203, 213, 225)
            : Color.FromArgb(176, 191, 210);
        foreach (Button action in new[] { apply, cancel })
        {
            action.FlatStyle = FlatStyle.Flat;
            action.UseVisualStyleBackColor = false;
            action.FlatAppearance.BorderSize = 1;
            action.FlatAppearance.BorderColor = actionBorder;
        }
        settings.ShowDialog(this);
    }

    private void screenshotSourcesMenuItem_Click(
        object? sender,
        EventArgs e) =>
        navigationService.OpenScreenshotSources();

    private void processingStatusMenuItem_Click(
        object? sender,
        EventArgs e) =>
        navigationService.OpenProcessingStatus();

    private void closePageMenuItem_Click(
        object? sender,
        EventArgs e) =>
        ActiveMdiChild?.Close();

    private void cascadeWindowsMenuItem_Click(
        object? sender,
        EventArgs e)
    {
        ShowAllMdiPages();
        LayoutMdi(MdiLayout.Cascade);
    }

    private void tileWindowsMenuItem_Click(
        object? sender,
        EventArgs e)
    {
        ShowAllMdiPages();
        LayoutMdi(MdiLayout.TileHorizontal);
    }

    private void helpMenuItem_Click(
        object? sender,
        EventArgs e)
    {
        Rectangle workArea = Screen.FromControl(this).WorkingArea;
        using var about = new Form
        {
            Text = "About RecallFrame",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            AutoScaleMode = AutoScaleMode.None,
            Font = new Font("Segoe UI", 10F),
            ClientSize = new Size(
                Math.Min(ScalePx(460), workArea.Width - ScalePx(24)),
                Math.Min(ScalePx(220), workArea.Height - ScalePx(48)))
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(ScalePx(22), ScalePx(16), ScalePx(22), ScalePx(16)),
            ColumnCount = 1,
            RowCount = 3
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, ScalePx(72)));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var logo = new RecallFrameLogoView
        {
            Dock = DockStyle.Left,
            Width = Math.Min(ScalePx(306), about.ClientSize.Width - layout.Padding.Horizontal),
            Margin = Padding.Empty
        };
        var description = new Label
        {
            Text = "RecallFrame helps you organize, process, and rediscover screenshots.",
            TextAlign = ContentAlignment.MiddleLeft,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, ScalePx(8))
        };
        var close = new Button
        {
            Text = "OK",
            DialogResult = DialogResult.OK,
            AutoSize = true,
            MinimumSize = new Size(ScalePx(80), ScalePx(34)),
            Anchor = AnchorStyles.Right,
            Margin = Padding.Empty
        };
        layout.Controls.Add(logo, 0, 0);
        layout.Controls.Add(description, 0, 1);
        layout.Controls.Add(close, 0, 2);
        about.Controls.Add(layout);
        about.AcceptButton = close;
        about.CancelButton = close;
        ApplyAppearanceToDialog(about);
        about.ShowDialog(this);
    }

    // Correctly warns about unsaved changes.
    // It does NOT pretend to save data.
    private void MainForm_FormClosing(
        object? sender,
        FormClosingEventArgs e)
    {
        var unsavedPages = MdiChildren
            .Where(page =>
                !page.IsDisposed && page.Tag is true)
            .Select(page => page.Text)
            .ToArray();

        if (unsavedPages.Length == 0)
            return;

        DialogResult choice = MessageBox.Show(
            this,
            "These pages have unsaved changes:\n\n" +
            string.Join(
                Environment.NewLine,
                unsavedPages) +
            "\n\nClose without saving?",
            "Unsaved Changes",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (choice != DialogResult.Yes)
            e.Cancel = true;
    }

    internal void RegisterMdiPage(Form page) =>
        ActivateTabbedPage(page);

    internal void ActivateTabbedPage(Form page)
    {
        if (page.IsDisposed || switchingPage)
            return;

        switchingPage = true;

        try
        {
            foreach (Form other in MdiChildren)
            {
                if (other != page &&
                    !other.IsDisposed &&
                    other.Visible)
                {
                    other.Hide();
                }
            }

            if (page.WindowState != FormWindowState.Normal)
                page.WindowState = FormWindowState.Normal;

            page.FormBorderStyle = FormBorderStyle.None;
            page.ControlBox = false;
            page.ShowInTaskbar = false;

            if (!page.Visible)
                page.Show();

            LayoutWorkspaceArea();
            FitMdiPage(page);
            page.BringToFront();
            page.Activate();
            SyncSidebarFromPage(page.Text);
        }
        finally
        {
            switchingPage = false;
        }
    }

    private void SyncActiveMdiPage()
    {
        if (switchingPage)
            return;

        Form? active = ActiveMdiChild;

        if (active is not null && active.Visible)
        {
            FitMdiPage(active);
            SyncSidebarFromPage(active.Text);
        }

        EnsureShellZOrder();
    }

    private void SyncSidebarFromPage(string pageTitle)
    {
        Button? selected = pageTitle switch
        {
            "Home" => homeButton,
            "Smart Search" => searchButton,
            "AI Description" => processingButton,
            "Collections" => collectionsButton,
            "Favorites" => favoritesButton,
            "Statistics" => statisticsButton,
            _ => null
        };

        if (selected is not null)
            SetActiveButton(selected);
    }

    private void FitMdiPage(Form page)
    {
        if (page.IsDisposed ||
            !page.Visible ||
            page.WindowState != FormWindowState.Normal)
            return;

        mdiSurface ??=
            Controls.OfType<MdiClient>().FirstOrDefault();

        if (mdiSurface is null)
            return;

        Rectangle bounds = new(
            Point.Empty,
            mdiSurface.ClientSize);

        if (page.Bounds != bounds)
            page.Bounds = bounds;
    }

    private void FitVisibleMdiPage()
    {
        foreach (Form page in MdiChildren)
        {
            if (page.Visible)
                FitMdiPage(page);
        }
    }

    private void ShowAllMdiPages()
    {
        switchingPage = true;

        try
        {
            foreach (Form page in MdiChildren)
            {
                if (page.IsDisposed)
                    continue;

                page.FormBorderStyle = FormBorderStyle.Sizable;
                page.ControlBox = true;

                if (!page.Visible)
                    page.Show();
            }
        }
        finally
        {
            switchingPage = false;
        }
    }
}
