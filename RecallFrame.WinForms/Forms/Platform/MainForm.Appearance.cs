using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using RecallFrame.WinForms.Controls;
using static RecallFrame.WinForms.Controls.RecallPalette;

namespace RecallFrame.WinForms.Forms.Platform;

// Light/Dark infrastructure lives in a separate partial class. Do not edit Designer files.
// The original colors of each control are remembered so Light can be restored safely.
public partial class MainForm
{
    private bool _isDarkAppearance;
    private bool _applyingAppearance;
    private readonly ConditionalWeakTable<Control, ControlAppearance> _originalControls = new();
    private readonly ConditionalWeakTable<DataGridView, GridAppearance> _originalGrids = new();
    private readonly ConditionalWeakTable<Form, FormSeen> _seenForms = new();
    private readonly ConditionalWeakTable<ToolStripItem, ItemAppearance> _originalItems = new();
    private readonly ConditionalWeakTable<CheckBox, Label> _consentTextOverlays = new();
    // The AI Tools picker recolors cards after selection/search. Keep those
    // dynamically updated cards consistent with the active theme.
    private readonly ConditionalWeakTable<FlowLayoutPanel, AiPickerHook> _aiPickerGalleryHooks = new();
    private readonly ConditionalWeakTable<Panel, AiPickerHook> _aiPickerCardHooks = new();

    private static readonly Color NightConsent = Color.FromArgb(33, 48, 67);
    private static readonly Color NightSuccessBadge = Color.FromArgb(29, 67, 53);
    private static readonly Color NightSuccessText = Color.FromArgb(155, 233, 185);

    private bool IsDarkAppearance => _isDarkAppearance;

    private sealed class FormSeen { public bool Hooked; }
    private sealed class AiPickerHook
    {
        public bool Hooked;
        public bool Updating;
    }

    private sealed class ControlAppearance
    {
        public ControlAppearance(Control control)
        {
            BackColor = control.BackColor;
            ForeColor = control.ForeColor;
            if (control is ButtonBase baseButton)
                UseVisualStyleBackColor = baseButton.UseVisualStyleBackColor;
            if (control is Button button)
            {
                FlatStyle = button.FlatStyle;
                BorderSize = button.FlatAppearance.BorderSize;
                BorderColor = button.FlatAppearance.BorderColor;
                MouseOverBackColor = button.FlatAppearance.MouseOverBackColor;
                MouseDownBackColor = button.FlatAppearance.MouseDownBackColor;
            }
        }
        public Color BackColor { get; }
        public Color ForeColor { get; }
        public bool? UseVisualStyleBackColor { get; }
        public FlatStyle? FlatStyle { get; }
        public int? BorderSize { get; }
        public Color BorderColor { get; }
        public Color MouseOverBackColor { get; }
        public Color MouseDownBackColor { get; }
        public bool Hooked { get; set; }
    }

    private sealed class ItemAppearance
    {
        public ItemAppearance(ToolStripItem item)
        {
            BackColor = item.BackColor;
            ForeColor = item.ForeColor;
        }
        public Color BackColor { get; }
        public Color ForeColor { get; }
    }

    private sealed class GridAppearance
    {
        public GridAppearance(DataGridView grid)
        {
            Background = grid.BackgroundColor;
            GridColor = grid.GridColor;
            HeaderVisuals = grid.EnableHeadersVisualStyles;
            DefaultCell = (DataGridViewCellStyle)grid.DefaultCellStyle.Clone();
            AlternateCell = (DataGridViewCellStyle)grid.AlternatingRowsDefaultCellStyle.Clone();
            ColumnHeader = (DataGridViewCellStyle)grid.ColumnHeadersDefaultCellStyle.Clone();
            RowHeader = (DataGridViewCellStyle)grid.RowHeadersDefaultCellStyle.Clone();
        }
        public Color Background { get; }
        public Color GridColor { get; }
        public bool HeaderVisuals { get; }
        public DataGridViewCellStyle DefaultCell { get; }
        public DataGridViewCellStyle AlternateCell { get; }
        public DataGridViewCellStyle ColumnHeader { get; }
        public DataGridViewCellStyle RowHeader { get; }
    }

    private static string AppearanceFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RecallFrame", "appearance.txt");

    private void InitializeRecallFrameAppearance()
    {
        try
        {
            _isDarkAppearance = string.Equals(
                File.Exists(AppearanceFilePath) ? File.ReadAllText(AppearanceFilePath).Trim() : "Light",
                "Dark", StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception error)
        {
            _isDarkAppearance = false;
            Debug.WriteLine("[RecallFrame appearance read] " + error.Message);
        }

        // First run occurs after MainForm_Load opens Home.
        Shown += (_, _) => ApplyAppearance();
        MdiChildActivate += (_, _) => ApplyAppearanceToMdiPages();

        // Dialogs, including the AI screenshot picker, are normal WinForms forms.
        // Theme them once when they appear (not on every idle loop).
        Application.Idle += OnAppearanceIdle;
        FormClosed += (_, _) => Application.Idle -= OnAppearanceIdle;
    }

    // Always remember every control's Light styling BEFORE changing its parent.
    // Otherwise inherited BackColor values are captured *after* the parent turns dark.
    private void RememberAppearanceTree(Control control)
    {
        if (control.IsDisposed)
            return;

        _originalControls.GetValue(control, c => new ControlAppearance(c));
        if (control is DataGridView grid)
            _originalGrids.GetValue(grid, g => new GridAppearance(g));
        if (control is ToolStrip strip)
            RememberMenuItems(strip.Items);

        foreach (Control child in control.Controls.Cast<Control>().ToArray())
            RememberAppearanceTree(child);
    }

    private void RememberMenuItems(ToolStripItemCollection items)
    {
        foreach (ToolStripItem item in items)
        {
            _originalItems.GetValue(item, x => new ItemAppearance(x));
            if (item is ToolStripMenuItem menu)
                RememberMenuItems(menu.DropDownItems);
        }
    }

    private void OnAppearanceIdle(object? sender, EventArgs e)
    {
        if (IsDisposed)
            return;

        foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
        {
            if (form.IsDisposed || ReferenceEquals(form, this))
                continue;
            FormSeen seen = _seenForms.GetValue(form, _ => new FormSeen());
            if (seen.Hooked)
                continue;
            seen.Hooked = true;
            RememberAppearanceTree(form);
            ApplyAppearanceTree(form);
            FinishAppearanceForForm(form);
            TryApplyNativeTitleBar(form, _isDarkAppearance);
        }
    }

    private void SetDarkAppearance(bool dark, bool saveSelection)
    {
        _isDarkAppearance = dark;
        if (saveSelection)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(AppearanceFilePath)!);
                File.WriteAllText(AppearanceFilePath, dark ? "Dark" : "Light");
            }
            catch (Exception error)
            {
                Debug.WriteLine("[RecallFrame appearance save] " + error.Message);
                MessageBox.Show(this,
                    "Appearance applied, but could not be saved for the next launch.\n" + error.Message,
                    "RecallFrame Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        ApplyAppearance();
    }

    private void ApplyAppearance()
    {
        if (_applyingAppearance || IsDisposed || Disposing)
            return;
        _applyingAppearance = true;
        try
        {
            // Snapshot all Light controls before ANY parent is recolored.
            RememberAppearanceTree(this);
            foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
                if (!form.IsDisposed && !ReferenceEquals(form, this))
                    RememberAppearanceTree(form);

            // This value is used by the existing 2px dividers (menu + splitter + branding).
            WorkspaceDividerColor = _isDarkAppearance ? NightLine : Line;
            sidebarSplitter.BackColor = WorkspaceDividerColor;
            brandingPanel.Invalidate();

            BackColor = _isDarkAppearance ? NightCanvas : Canvas;
            mainMenuStrip.BackColor = _isDarkAppearance ? NightSidebar : Sidebar;
            mainMenuStrip.ForeColor = _isDarkAppearance ? NightText : Ink;
            mainMenuStrip.Renderer = _isDarkAppearance
                ? new NightMenuRenderer() : new CleanLightMenuRenderer();

            ApplyAppearanceTree(sidebarPanel);
            sidebarPanel.BackColor = _isDarkAppearance ? NightSidebar : Sidebar;
            sidebarLayout.BackColor = sidebarPanel.BackColor;
            brandingPanel.BackColor = sidebarPanel.BackColor;
            navigationPanel.BackColor = sidebarPanel.BackColor;
            sidebarFooterPanel.BackColor = sidebarPanel.BackColor;
            librarySectionLabel.BackColor = Color.Transparent;
            libraryStatusLabel.BackColor = Color.Transparent;
            statusLabel.BackColor = Color.Transparent;
            if (mdiSurface is not null)
                mdiSurface.BackColor = _isDarkAppearance ? NightCanvas : Canvas;

            ApplyMenuItemAppearance(mainMenuStrip.Items);
            ApplyAppearanceToMdiPagesCore();
            foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
            {
                if (ReferenceEquals(form, this) || form.IsDisposed)
                    continue;
                ApplyAppearanceTree(form);
                FinishAppearanceForForm(form);
                _seenForms.GetValue(form, _ => new FormSeen()).Hooked = true;
                TryApplyNativeTitleBar(form, _isDarkAppearance);
            }
            TryApplyNativeTitleBar(this, _isDarkAppearance);

            // Restore correct sidebar selected color after re-theming.
            Button active = new[] { homeButton, searchButton, processingButton,
                collectionsButton, favoritesButton, statisticsButton }
                .FirstOrDefault(button => button.Font.Bold) ?? homeButton;
            SetActiveButton(active);
            mainMenuStrip.Invalidate();
            sidebarPanel.Invalidate(true);
        }
        finally
        {
            _applyingAppearance = false;
        }
    }

    private void ApplyAppearanceToMdiPages()
    {
        if (_applyingAppearance || IsDisposed)
            return;
        _applyingAppearance = true;
        try { ApplyAppearanceToMdiPagesCore(); }
        finally { _applyingAppearance = false; }
    }

    private void ApplyAppearanceToMdiPagesCore()
    {
        foreach (Form page in MdiChildren)
            if (!page.IsDisposed)
            {
                RememberAppearanceTree(page);
                ApplyAppearanceTree(page);
                FinishAppearanceForForm(page);
            }
    }

    private void ApplyAppearanceToDialog(Form dialog)
    {
        _seenForms.GetValue(dialog, _ => new FormSeen()).Hooked = true;
        RememberAppearanceTree(dialog);
        ApplyAppearanceTree(dialog);
        FinishAppearanceForForm(dialog);
        TryApplyNativeTitleBar(dialog, _isDarkAppearance);
    }

    private void ApplyAppearanceTree(Control control)
    {
        if (control.IsDisposed)
            return;

        ControlAppearance initial = _originalControls.GetValue(
            control, c => new ControlAppearance(c));
        if (!initial.Hooked)
        {
            initial.Hooked = true;
            control.ControlAdded += (_, args) =>
            {
                if (!IsDisposed && args.Control is { IsDisposed: false } added)
                {
                    RememberAppearanceTree(added);
                    ApplyAppearanceTree(added);
                }
            };
            // OCR badges are updated asynchronously by ScreenshotDetailsForm.
            // Keep their foreground and background in the same appearance mode.
            if (control is Label status && status.Name == "lblOcrStatus")
            {
                status.BackColorChanged += (_, _) =>
                {
                    if (_isDarkAppearance && !_applyingAppearance && !status.IsDisposed)
                        ApplyOcrStatusAppearance(status);
                };
            }

            // AI consent text can also be set after the form is first shown.
            if (control is CheckBox consent && consent.Name == "chkConsent")
            {
                // WinForms ignores custom ForeColor on *disabled* checkboxes.
                // Keep consent disabled while Gemini is unavailable, and render
                // a separately enabled text label over the native disabled text.
                consent.EnabledChanged += (_, _) => UpdateConsentTextOverlay(consent);
                consent.SizeChanged += (_, _) => UpdateConsentTextOverlay(consent);
            }

            // WinForms can create/recreate auto-scroll HWNDs after a theme change.
            if (control is ScrollableControl scrollHost && scrollHost.AutoScroll)
                scrollHost.HandleCreated += (_, _) => ApplyNativeScrollTheme(scrollHost);
        }

        // MDI controls are styled separately to preserve the shell's layout.
        if (control is not MdiClient)
        {
            if (_isDarkAppearance)
                ApplyNightControl(control, initial);
            else
            {
                control.BackColor = initial.BackColor;
                control.ForeColor = initial.ForeColor;
                if (control is Button button)
                {
                    if (initial.FlatStyle.HasValue)
                        button.FlatStyle = initial.FlatStyle.Value;
                    if (initial.UseVisualStyleBackColor.HasValue)
                        button.UseVisualStyleBackColor = initial.UseVisualStyleBackColor.Value;
                    if (initial.BorderSize.HasValue)
                        button.FlatAppearance.BorderSize = initial.BorderSize.Value;
                    if (initial.BorderColor != Color.Empty)
                        button.FlatAppearance.BorderColor = initial.BorderColor;
                    button.FlatAppearance.MouseOverBackColor = initial.MouseOverBackColor;
                    button.FlatAppearance.MouseDownBackColor = initial.MouseDownBackColor;
                }
                if (control is CheckBox check && initial.UseVisualStyleBackColor.HasValue)
                    check.UseVisualStyleBackColor = initial.UseVisualStyleBackColor.Value;
                ApplyDayControl(control, initial);
            }
        }

        if (control is LinkLabel link)
        {
            link.LinkColor = _isDarkAppearance ? NightAccentText : AccentText;
            link.ActiveLinkColor = _isDarkAppearance ? NightText : AccentPressed;
            link.VisitedLinkColor = link.LinkColor;
        }
        if (control is Label ocrLabel && ocrLabel.Name == "lblOcrStatus")
            ApplyOcrStatusAppearance(ocrLabel);
        if (control is Button action && (action.FindForm() is not HomeForm ||
            !action.Text.StartsWith("View processing", StringComparison.OrdinalIgnoreCase)))
            RecallButtonTheme.Apply(action, _isDarkAppearance, initial.BackColor, sidebarPanel.Contains(action));
        if (control is ScrollableControl scrollable && scrollable.AutoScroll)
            ApplyNativeScrollTheme(scrollable);

        if (control is DataGridView grid)
            ApplyGridAppearance(grid);
        if (control is ToolStrip strip)
            ApplyMenuItemAppearance(strip.Items);

        foreach (Control child in control.Controls.Cast<Control>().ToArray())
            ApplyAppearanceTree(child);
    }

    private void FinishAppearanceForForm(Form form)
    {
        if (form.IsDisposed)
            return;

        // Match Screenshot Details: the preview (left) uses the lighter slate,
        // while the details/editor panel (right) uses the darker slate.
        // Only Dark is customized here; Light restores Designer colors.
        if (_isDarkAppearance && form.GetType().Name == "AiDescriptionForm")
        {
            foreach (Control child in Descendants(form))
            {
                if (child.Name == "pnlPreview")
                    child.BackColor = NightInput;   // left: RGB(37, 51, 70)
                else if (child.Name == "layoutPanel")
                    child.BackColor = NightSurface; // right: RGB(30, 42, 59)
                else if (child.Name is "pnlPreviewCard" or "pnlPanelCard")
                    child.BackColor = NightLine;
            }
        }

        if (form.Text == "AI Tools | Choose a screenshot")
            FinishAiPickerAppearance(form);

        // "View processing" is a text link, not a boxed button.  The HomeForm
        // still owns its Click handler and its responsive position. Restore the
        // original Figma-like appearance after both Light and Dark passes.
        if (form is HomeForm)
        {
            foreach (Button button in Descendants(form).OfType<Button>())
            {
                if (!button.Text.StartsWith("View processing", StringComparison.OrdinalIgnoreCase))
                    continue;

                button.Text = "View processing  ›";
                if ((button.Font.Style & FontStyle.Underline) == 0 || button.Font.Bold)
                    button.Font = new Font("Segoe UI", 9F, FontStyle.Underline);

                Color linkBackground = _isDarkAppearance
                    ? NightCanvas : Color.FromArgb(233, 247, 240);
                button.FlatStyle = FlatStyle.Flat;
                button.UseVisualStyleBackColor = false;
                button.BackColor = linkBackground;
                button.ForeColor = _isDarkAppearance
                    ? NightSuccessText : Color.FromArgb(36, 111, 77);
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = linkBackground;
                button.FlatAppearance.MouseDownBackColor = linkBackground;
                button.Cursor = Cursors.Hand;
                button.TextAlign = ContentAlignment.MiddleRight;
                button.BringToFront();
            }
        }

        // The disabled native Gemini checkbox paints its caption using a dark
        // system color regardless of ForeColor. Keep the checkbox's Enabled
        // state intact while showing readable text on the same dark background.
        foreach (CheckBox consent in Descendants(form).OfType<CheckBox>())
            if (consent.Name == "chkConsent")
                UpdateConsentTextOverlay(consent);

        // Right-to-left Settings action row: margin on the first (right-hand)
        // Apply button creates a real gap between Apply and Cancel.
        if (form.Text == "RecallFrame Settings")
        {
            foreach (FlowLayoutPanel row in Descendants(form).OfType<FlowLayoutPanel>())
            {
                Button? apply = row.Controls.OfType<Button>()
                    .FirstOrDefault(b => b.Text == "Apply");
                Button? cancel = row.Controls.OfType<Button>()
                    .FirstOrDefault(b => b.Text == "Cancel");
                if (apply is null || cancel is null)
                    continue;
                apply.Margin = new Padding(ScalePx(10), ScalePx(4), 0, 0);
                cancel.Margin = new Padding(0, ScalePx(4), 0, 0);

                // Keep Apply and Cancel outlines identical in both themes.
                // Do not change their backgrounds, text, size or placement.
                Color outline = _isDarkAppearance
                    ? Color.FromArgb(203, 213, 225)
                    : Color.FromArgb(176, 191, 210);
                foreach (Button action in new[] { apply, cancel })
                {
                    action.FlatStyle = FlatStyle.Flat;
                    action.FlatAppearance.BorderSize = 1;
                    action.FlatAppearance.BorderColor = outline;
                }
                break;
            }
        }
    }

    private void FinishAiPickerAppearance(Form picker)
    {
        // Do not restyle arbitrary screenshot galleries or the source images.
        foreach (FlowLayoutPanel gallery in Descendants(picker).OfType<FlowLayoutPanel>())
        {
            if (!gallery.AutoScroll || !gallery.WrapContents)
                continue;

            AiPickerHook galleryHook = _aiPickerGalleryHooks.GetValue(
                gallery, _ => new AiPickerHook());
            if (!galleryHook.Hooked)
            {
                galleryHook.Hooked = true;
                // Search rebuilds cards while the dialog is open. The new
                // cards must be themed too, not just the initial three.
                gallery.ControlAdded += (_, e) =>
                {
                    if (e.Control is Panel newCard && !newCard.IsDisposed)
                    {
                        RememberAppearanceTree(newCard);
                        ApplyAppearanceTree(newCard);
                        StyleAiPickerCard(newCard);
                    }
                };
            }

            foreach (Panel card in gallery.Controls.OfType<Panel>())
                StyleAiPickerCard(card);
        }
    }

    private void StyleAiPickerCard(Panel card)
    {
        if (card.IsDisposed)
            return;

        // Only cards created by the AI Tools picker, identified by its named
        // title field. This does NOT recolor the screenshot thumbnails.
        Label? title = card.Controls.OfType<Label>()
            .FirstOrDefault(label => label.Name == "AiGalleryTitle");
        if (title is null)
            return;

        Label? filename = card.Controls.OfType<Label>()
            .FirstOrDefault(label => label.Name == "AiGalleryFileName");
        PictureBox? preview = card.Controls.OfType<PictureBox>().FirstOrDefault();
        Label? badge = preview?.Controls.OfType<Label>()
            .FirstOrDefault(label => label.Text == "SELECTED");
        if (badge is null)
            return;

        AiPickerHook hook = _aiPickerCardHooks.GetValue(card, _ => new AiPickerHook());
        if (!hook.Hooked)
        {
            hook.Hooked = true;
            // The picker sets card.BackColor directly to Color.White on click.
            // Intercept both that assignment and the badge visibility change.
            card.BackColorChanged += (_, _) => RefreshAiPickerCard(card, title, filename, badge);
            badge.VisibleChanged += (_, _) => RefreshAiPickerCard(card, title, filename, badge);
        }
        RefreshAiPickerCard(card, title, filename, badge);
    }

    private void RefreshAiPickerCard(Panel card, Label title, Label? filename, Label badge)
    {
        if (card.IsDisposed || title.IsDisposed || badge.IsDisposed)
            return;
        AiPickerHook hook = _aiPickerCardHooks.GetValue(card, _ => new AiPickerHook());
        if (hook.Updating)
            return;
        hook.Updating = true;
        try
        {
            bool selected = badge.Visible;
            Color desired = _isDarkAppearance
                ? selected ? Color.FromArgb(48, 76, 111) : NightSurface
                : selected ? Selection : Surface;
            if (card.BackColor != desired)
                card.BackColor = desired;

            title.BackColor = Color.Transparent;
            title.ForeColor = _isDarkAppearance ? NightText : Color.FromArgb(40, 55, 78);
            if (filename is not null && !filename.IsDisposed)
            {
                filename.BackColor = Color.Transparent;
                filename.ForeColor = _isDarkAppearance ? NightMuted : Color.FromArgb(112, 127, 150);
            }
            // The global theme made Label backgrounds transparent. Restore a
            // clearly legible SELECTED ribbon on top of the actual thumbnail.
            badge.BackColor = _isDarkAppearance ? Color.FromArgb(58, 112, 190)
                : Color.FromArgb(45, 103, 176);
            badge.ForeColor = Color.White;
            if (selected)
                badge.BringToFront();
            card.Invalidate();
        }
        finally
        {
            hook.Updating = false;
        }
    }

    private static IEnumerable<Control> Descendants(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (Control nested in Descendants(child))
                yield return nested;
        }
    }

    private void UpdateConsentTextOverlay(CheckBox consent)
    {
        if (consent.IsDisposed)
            return;

        if (!_isDarkAppearance)
        {
            if (_consentTextOverlays.TryGetValue(consent, out Label? previous))
                previous.Visible = false;
            return;
        }

        // Enabled checkboxes can draw their own white caption normally.
        if (consent.Enabled)
        {
            consent.ForeColor = NightText;
            if (_consentTextOverlays.TryGetValue(consent, out Label? previous))
                previous.Visible = false;
            return;
        }

        Control? host = consent.Parent?.Parent;
        if (host is null || host.IsDisposed)
            return;
        if (!_consentTextOverlays.TryGetValue(consent, out Label? overlay))
        {
            overlay = new Label
            {
                Name = "recallFrameDarkConsentCaption",
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = NightConsent,
                ForeColor = NightText,
                Font = consent.Font,
                Enabled = true,
                TabStop = false
            };
            _consentTextOverlays.Add(consent, overlay);
            host.Controls.Add(overlay);
            host.SizeChanged += (_, _) => UpdateConsentTextOverlay(consent);
        }
        // Convert position to the overlaid panel's coordinate system, without
        // touching the checkbox square or modifying actual consent behavior.
        Point position = consent.Location;
        for (Control? parent = consent.Parent;
             parent is not null && !ReferenceEquals(parent, host);
             parent = parent.Parent)
            position.Offset(parent.Left, parent.Top);

        overlay.Text = consent.Text;
        overlay.Font = consent.Font;
        overlay.BackColor = NightConsent;
        overlay.ForeColor = NightText;
        overlay.SetBounds(position.X + 22, position.Y,
            Math.Max(24, consent.Width - 22), Math.Max(22, consent.Height));
        overlay.Visible = true;
        overlay.BringToFront();
    }

    private static bool IsBlueAccent(Color c) => c.B > c.R * 1.28 && c.B > c.G * 1.08;
    private static bool IsGreenTint(Color c) => c.G > c.R * 1.08 && c.G > c.B * 1.02;
    private static bool IsRedTint(Color c) => c.R > c.G * 1.2 && c.R > c.B * 1.12;
    private static float Brightness(Color c) => (0.2126f * c.R + 0.7152f * c.G + 0.0722f * c.B) / 255f;

    private static bool IsSemanticColor(Color color) => IsGreenTint(color) || IsRedTint(color) ||
        (color.R > color.B * 1.12f && color.G > color.B * 1.04f);

    private void ApplyDayControl(Control control, ControlAppearance initial)
    {
        if (SystemInformation.HighContrast)
            return;

        Color background = initial.BackColor;
        Color foreground = initial.ForeColor;
        if (control is Form form && form.IsMdiChild)
            control.BackColor = Canvas;
        else if (control is TextBoxBase or ComboBox or ListBox or NumericUpDown)
            control.BackColor = Input;
        else if (control is Label && control.Parent is Control parent &&
            _originalControls.TryGetValue(parent, out var parentAppearance) &&
            background == parentAppearance.BackColor && !IsSemanticColor(background))
            control.BackColor = Color.Transparent;
        else if (control is Panel or Form or UserControl or GroupBox or TabPage or SplitContainer or Label or PictureBox &&
            background.A == 255 && Brightness(background) >= .84f && !IsSemanticColor(background))
        {
            control.BackColor = Brightness(background) > .985f ? Surface
                : background.B - background.R >= 16 ? Selection : Canvas;
        }

        if (foreground.A == 255 && Brightness(foreground) < .75f && !IsSemanticColor(foreground))
        {
            control.ForeColor = control is Label label && label.Font.Bold ? Ink
                : IsBlueAccent(foreground) ? AccentText
                : Brightness(foreground) < .36f ? Ink : Muted;
        }
    }

    private void ApplyNightControl(Control control, ControlAppearance initial)
    {
        Color oldBack = initial.BackColor;
        Color oldFore = initial.ForeColor;
        if (control is TextBoxBase or ComboBox or ListBox or NumericUpDown)
        {
            control.BackColor = NightInput;
            control.ForeColor = NightText;
            return;
        }
        if (control is DataGridView)
        {
            control.BackColor = NightSurface;
            control.ForeColor = NightText;
            return;
        }
        if (control is Button button)
        {
            bool primary = IsBlueAccent(oldBack) && Brightness(oldBack) < .8f;
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.BackColor = primary ? NightAccent : NightSurface;
            button.ForeColor = NightText;
            // Prevent the Windows light hover/pressed style from hiding Back arrows.
            button.FlatAppearance.MouseOverBackColor = primary
                ? NightAccentHover : NightInput;
            button.FlatAppearance.MouseDownBackColor = NightAccentPressed;
            return;
        }
        if (control is CheckBox checkBox)
        {
            bool isAiConsent = checkBox.Text.Contains("approve sending", StringComparison.OrdinalIgnoreCase);
            // The Gemini checkbox was inheriting black text from its light design.
            // Treat it as a native checkbox, not as an ordinary Label.
            checkBox.ForeColor = NightText;
            checkBox.UseVisualStyleBackColor = false;
            checkBox.BackColor = isAiConsent ? NightConsent : NightSurface;
            if (isAiConsent && checkBox.Parent is not null)
                checkBox.Parent.BackColor = NightConsent;
            return;
        }
        if (control is PictureBox)
        {
            control.BackColor = oldBack == Color.Transparent ? Color.Transparent : NightInput;
            return; // Never modify displayed screenshot images.
        }
        if (control is Label)
        {
            // Text should sit on its parent background. No blue/gray rectangles
            // behind Home, RecallFrame, subtitles, labels, or section headings.
            control.BackColor = Color.Transparent;
            control.ForeColor = IsGreenTint(oldFore) && Brightness(oldFore) < .65f
                ? Color.FromArgb(130, 218, 169)
                : IsRedTint(oldFore) && Brightness(oldFore) < .68f
                ? Color.FromArgb(255, 159, 166)
                : Brightness(oldFore) < .7f ? NightText : NightMuted;
            return;
        }
        if (control is Panel or Form or UserControl or GroupBox or TabPage or SplitContainer)
        {
            control.BackColor = oldBack == Color.Transparent
                ? Color.Transparent
                : IsGreenTint(oldBack) ? Color.FromArgb(27, 57, 47)
                : IsRedTint(oldBack) ? Color.FromArgb(70, 37, 46)
                : IsBlueAccent(oldBack) ? NightInput
                : Brightness(oldBack) >= .978f ? NightSurface : NightCanvas;
            control.ForeColor = NightText;
            return;
        }
        if (oldBack != Color.Transparent && Brightness(oldBack) >= .7f)
            control.BackColor = NightSurface;
        if (Brightness(oldFore) < .7f)
            control.ForeColor = NightText;
    }

    private void ApplyOcrStatusAppearance(Label label)
    {
        if (label.IsDisposed)
            return;

        string status = label.Text.Trim();
        Color background;
        Color text;
        if (_isDarkAppearance)
        {
            background = status switch
            {
                "Completed" => NightSuccessBadge,
                "Failed" => Color.FromArgb(77, 38, 48),
                "Processing" => Color.FromArgb(37, 61, 94),
                _ => Color.FromArgb(71, 59, 35)
            };
            text = status switch
            {
                "Completed" => NightSuccessText,
                "Failed" => Color.FromArgb(255, 180, 185),
                "Processing" => Color.FromArgb(177, 211, 251),
                _ => Color.FromArgb(255, 222, 159)
            };
        }
        else
        {
            // Match ScreenshotDetailsForm.ShowOcrStatus exactly in Light mode.
            background = status switch
            {
                "Completed" => Color.FromArgb(236, 247, 240),
                "Failed" => Color.FromArgb(251, 241, 240),
                "Processing" => Color.FromArgb(232, 241, 251),
                _ => Color.FromArgb(252, 247, 226)
            };
            text = _originalControls.GetValue(label, c => new ControlAppearance(c)).ForeColor;
        }

        if (label.BackColor != background)
            label.BackColor = background;
        if (label.ForeColor != text)
            label.ForeColor = text;
    }

    // Best-effort Windows native dark scrollbars for scrollable containers.
    // The operating system may choose to keep its own scrollbar colors.
    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(
        IntPtr hwnd, string? subAppName, string? subIdList);

    private void ApplyNativeScrollTheme(ScrollableControl control)
    {
        if (!OperatingSystem.IsWindows() || control.IsDisposed || !control.IsHandleCreated)
            return;
        try
        {
            SetWindowTheme(control.Handle,
                _isDarkAppearance ? "DarkMode_Explorer" : null, null);
        }
        catch (Exception error) when (error is DllNotFoundException or EntryPointNotFoundException)
        {
            Debug.WriteLine("[RecallFrame scroll theme] " + error.Message);
        }
    }

    private void ApplyGridAppearance(DataGridView grid)
    {
        GridAppearance prior = _originalGrids.GetValue(grid, g => new GridAppearance(g));
        if (!_isDarkAppearance)
        {
            grid.BackgroundColor = prior.Background;
            grid.GridColor = prior.GridColor;
            grid.EnableHeadersVisualStyles = prior.HeaderVisuals;
            grid.DefaultCellStyle = (DataGridViewCellStyle)prior.DefaultCell.Clone();
            grid.AlternatingRowsDefaultCellStyle = (DataGridViewCellStyle)prior.AlternateCell.Clone();
            grid.ColumnHeadersDefaultCellStyle = (DataGridViewCellStyle)prior.ColumnHeader.Clone();
            grid.RowHeadersDefaultCellStyle = (DataGridViewCellStyle)prior.RowHeader.Clone();
            if (!SystemInformation.HighContrast)
            {
                grid.EnableHeadersVisualStyles = false;
                grid.BackgroundColor = Canvas;
                grid.GridColor = Line;
                grid.DefaultCellStyle.BackColor = Surface;
                grid.DefaultCellStyle.ForeColor = Body;
                grid.DefaultCellStyle.SelectionBackColor = Selection;
                grid.DefaultCellStyle.SelectionForeColor = Ink;
                grid.AlternatingRowsDefaultCellStyle.BackColor = Input;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Sidebar;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
                grid.RowHeadersDefaultCellStyle.BackColor = Sidebar;
                grid.RowHeadersDefaultCellStyle.ForeColor = Ink;
            }
            return;
        }
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = NightCanvas;
        grid.GridColor = NightLine;
        grid.DefaultCellStyle.BackColor = NightSurface;
        grid.DefaultCellStyle.ForeColor = NightText;
        grid.DefaultCellStyle.SelectionBackColor = NightSelection;
        grid.DefaultCellStyle.SelectionForeColor = NightText;
        grid.AlternatingRowsDefaultCellStyle.BackColor = NightInput;
        grid.AlternatingRowsDefaultCellStyle.ForeColor = NightText;
        grid.ColumnHeadersDefaultCellStyle.BackColor = NightSidebar;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = NightText;
        grid.RowHeadersDefaultCellStyle.BackColor = NightSidebar;
        grid.RowHeadersDefaultCellStyle.ForeColor = NightText;
    }

    private void ApplyMenuItemAppearance(ToolStripItemCollection items)
    {
        foreach (ToolStripItem item in items)
        {
            ItemAppearance prior = _originalItems.GetValue(item, x => new ItemAppearance(x));
            item.ForeColor = _isDarkAppearance ? NightText : SystemInformation.HighContrast ? prior.ForeColor : Ink;
            item.BackColor = _isDarkAppearance ? NightSurface : SystemInformation.HighContrast ? prior.BackColor : Surface;
            if (item is ToolStripMenuItem menu)
            {
                menu.DropDown.BackColor = _isDarkAppearance ? NightSurface : Surface;
                ApplyMenuItemAppearance(menu.DropDownItems);
            }
        }
    }

    // Use the same light menu bar appearance, but draw dropdown separators
    // ourselves.  The Windows default renderer draws a white 3-D highlight.
    private sealed class CleanLightMenuRenderer : ToolStripProfessionalRenderer
    {
        private static readonly Color BarColor = Sidebar;
        private static readonly Color HoverColor = Selection;
        private static readonly Color DropdownLine = Line;

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Owner is MenuStrip)
            {
                using var brush = new SolidBrush(e.Item.Selected ? HoverColor : BarColor);
                e.Graphics.FillRectangle(brush, new Rectangle(Point.Empty, e.Item.Size));
                return;
            }
            base.OnRenderMenuItemBackground(e);
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is MenuStrip)
            {
                using var brush = new SolidBrush(BarColor);
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
                return;
            }
            base.OnRenderToolStripBackground(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            var bounds = new Rectangle(Point.Empty, e.Item.Size);
            Color background = e.Item.Owner?.BackColor ?? SystemColors.Menu;
            using var fill = new SolidBrush(background);
            e.Graphics.FillRectangle(fill, bounds);
            int startX = 35;
            int endX = Math.Max(startX + 1, bounds.Width - 12);
            using var pen = new Pen(DropdownLine, 1f);
            e.Graphics.DrawLine(pen, startX, bounds.Height / 2,
                endX, bounds.Height / 2);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is not MenuStrip)
            {
                base.OnRenderToolStripBorder(e);
                return;
            }

            int w = e.ToolStrip.ClientSize.Width;
            int h = e.ToolStrip.ClientSize.Height;
            if (w > 0 && h >= 3)
            {
                using var brush = new SolidBrush(WorkspaceDividerColor);
                e.Graphics.FillRectangle(brush, 0, 0, w, 2);
                e.Graphics.FillRectangle(brush, 0, h - 2, w, 2);
            }
        }
    }

    private sealed class NightMenuRenderer : ToolStripProfessionalRenderer
    {
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using var brush = new SolidBrush(e.ToolStrip is MenuStrip ? NightSidebar : NightSurface);
            e.Graphics.FillRectangle(brush, e.AffectedBounds);
        }
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            using var brush = new SolidBrush(e.Item.Selected
                ? NightSelection
                : e.Item.Owner is MenuStrip ? NightSidebar : NightSurface);
            e.Graphics.FillRectangle(brush, new Rectangle(Point.Empty, e.Item.Size));
        }
        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            // Do not draw the built-in white 3D highlight in Dark Mode.
            // Leave the icon column clear and use one quiet separator line.
            Rectangle area = new Rectangle(Point.Empty, e.Item.Size);
            using var background = new SolidBrush(NightSurface);
            e.Graphics.FillRectangle(background, area);
            int left = 36;
            int right = Math.Max(left + 1, area.Width - 12);
            using var line = new Pen(NightLine, 1f);
            e.Graphics.DrawLine(line, left, area.Height / 2, right, area.Height / 2);
        }
        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is not MenuStrip)
            {
                base.OnRenderToolStripBorder(e);
                return;
            }
            int width = e.ToolStrip.ClientSize.Width;
            int height = e.ToolStrip.ClientSize.Height;
            if (width > 0 && height >= 3)
            {
                using var brush = new SolidBrush(NightLine);
                e.Graphics.FillRectangle(brush, 0, 0, width, 2);
                e.Graphics.FillRectangle(brush, 0, height - 2, width, 2);
            }
        }
    }

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(
        IntPtr hwnd, int attribute, ref int value, int valueSize);

    private static void TryApplyNativeTitleBar(Form form, bool dark)
    {
        if (form.IsDisposed || !form.IsHandleCreated || !OperatingSystem.IsWindows())
            return;
        try
        {
            int enabled = dark ? 1 : 0;
            DwmSetWindowAttribute(form.Handle, 20, ref enabled, sizeof(int));
        }
        catch (Exception error) when (error is DllNotFoundException or EntryPointNotFoundException)
        {
            Debug.WriteLine("[RecallFrame title bar appearance] " + error.Message);
        }
    }
}
