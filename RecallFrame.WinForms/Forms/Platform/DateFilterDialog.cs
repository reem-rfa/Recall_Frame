using System.Globalization;
using RecallFrame.WinForms.Controls;

namespace RecallFrame.WinForms.Forms.Platform;

// Small popup used by Home to choose a CapturedAt date range.
// Light/Dark colors and button styles are applied by MainForm's appearance system
// when the dialog opens (Apply = primary). × and Esc cancel; "Clear" is a text link.
public sealed class DateFilterDialog : Form
{
    private const string GregorianFormat = "yyyy-MM-dd";

    private readonly DateTimePicker fromPicker = MakeDatePicker("DateFilterFrom");
    private readonly DateTimePicker toPicker = MakeDatePicker("DateFilterTo");

    // The native picker follows the Windows calendar (e.g. Hijri on ar-SA).
    // These readouts show the chosen day in Gregorian, matching Home's cards.
    private readonly Label fromEcho = MakeLabel("Any date", 9F, false, Color.FromArgb(98, 112, 122));
    private readonly Label toEcho = MakeLabel("Any date", 9F, false, Color.FromArgb(98, 112, 122));

    private readonly Button applyButton = MakeButton("Apply", primary: true);

    // Subtle text action; × and Esc cancel the dialog.
    private readonly LinkLabel clearLink = new()
    {
        Text = "Clear",
        Name = "dateFilterClearLink",
        AutoSize = true,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
        LinkBehavior = LinkBehavior.HoverUnderline,
        BackColor = Color.Transparent,
        Anchor = AnchorStyles.Left,
        Margin = new Padding(0)
    };

    /// <summary>Selected lower bound (whole day), or null for no limit.</summary>
    public DateTime? DateFrom { get; private set; }

    /// <summary>Selected upper bound (whole day, inclusive), or null for no limit.</summary>
    public DateTime? DateTo { get; private set; }

    public DateFilterDialog(DateTime? currentFrom, DateTime? currentTo)
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Filter by Date";
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.White;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ShowIcon = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        DateFrom = currentFrom;
        DateTo = currentTo;

        Label title = MakeLabel("Filter by Date", 13F, true, Color.FromArgb(18, 26, 56));
        Label subtitle = MakeLabel("Show screenshots captured between these dates.",
            9F, false, Color.FromArgb(98, 112, 122));
        title.Margin = new Padding(0, 0, 0, 2);
        subtitle.Margin = new Padding(0, 0, 0, 14);

        // Picker width fits "yyyy-MM-dd" (or the Hijri equivalent) + checkbox + drop-down.
        int pickerWidth = TextRenderer.MeasureText("0000-00-00", fromPicker.Font).Width + 74;
        fromPicker.Width = toPicker.Width = pickerWidth;

        var grid = new TableLayoutPanel
        {
            AutoSize = true,
            ColumnCount = 3,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 18),
            BackColor = Color.Transparent
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,
            TextRenderer.MeasureText("= 0000-00-00", fromEcho.Font).Width + 12));
        AddRow(grid, 0, "From", fromPicker, fromEcho);
        AddRow(grid, 1, "To", toPicker, toEcho);

        // "Clear" link on the left, single primary Apply on the right.
        var buttons = new TableLayoutPanel
        {
            AutoSize = true,
            ColumnCount = 3,
            RowCount = 1,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            BackColor = Color.Transparent
        };
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        applyButton.Margin = new Padding(0);
        buttons.Controls.Add(clearLink, 0, 0);
        buttons.Controls.Add(applyButton, 2, 0);

        var root = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            Padding = new Padding(22, 18, 22, 18),
            BackColor = Color.Transparent
        };
        root.Controls.Add(title);
        root.Controls.Add(subtitle);
        root.Controls.Add(grid);
        root.Controls.Add(buttons);
        Controls.Add(root);

        AcceptButton = applyButton;
        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Escape) return;
            e.Handled = true;
            DialogResult = DialogResult.Cancel; // Esc = cancel, like ×
        };
        applyButton.Click += (_, _) => Apply();
        clearLink.LinkClicked += (_, _) => ClearAndClose();
        // Keep the link readable after the app's Light/Dark theme recolors the dialog.
        BackColorChanged += (_, _) => UpdateLinkColors();
        UpdateLinkColors();
        fromPicker.ValueChanged += (_, _) => UpdateEcho();
        toPicker.ValueChanged += (_, _) => UpdateEcho();

        // Start from the filter that is currently applied on Home.
        if (currentFrom.HasValue)
            fromPicker.Value = currentFrom.Value;
        if (currentTo.HasValue)
            toPicker.Value = currentTo.Value;
        fromPicker.Checked = currentFrom.HasValue;
        toPicker.Checked = currentTo.HasValue;
        UpdateEcho();

        ResumeLayout(true);
    }

    private static void AddRow(TableLayoutPanel grid, int row, string caption,
        DateTimePicker picker, Label echo)
    {
        Label label = MakeLabel(caption, 9.5F, true, Color.FromArgb(18, 26, 56));
        label.Anchor = AnchorStyles.Left;
        label.Margin = new Padding(0, 6, 14, 6);
        picker.Anchor = AnchorStyles.Left;
        picker.Margin = new Padding(0, 6, 10, 6);
        echo.Anchor = AnchorStyles.Left;
        echo.Margin = new Padding(0, 6, 0, 6);
        grid.Controls.Add(label, 0, row);
        grid.Controls.Add(picker, 1, row);
        grid.Controls.Add(echo, 2, row);
    }

    private void UpdateLinkColors()
    {
        bool dark = BackColor.GetBrightness() < .4f;
        Color link = dark ? RecallPalette.NightAccentText : RecallPalette.AccentText;
        clearLink.LinkColor = clearLink.ActiveLinkColor = clearLink.VisitedLinkColor = link;
    }

    private void UpdateEcho()
    {
        static string Echo(DateTimePicker picker) => picker.Checked
            ? "= " + picker.Value.ToString(GregorianFormat, CultureInfo.InvariantCulture)
            : "Any date";
        fromEcho.Text = Echo(fromPicker);
        toEcho.Text = Echo(toPicker);
    }

    private void Apply()
    {
        UpdateEcho();
        DateTime? from = fromPicker.Checked ? fromPicker.Value.Date : null;
        DateTime? to = toPicker.Checked ? toPicker.Value.Date : null;

        if (from is null && to is null)
        {
            MessageBox.Show(this,
                "Tick the box next to \"From\" and/or \"To\" to choose a date.",
                "Filter by Date", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (from > to)
        {
            MessageBox.Show(this,
                "\"From\" must be on or before \"To\".",
                "Filter by Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            fromPicker.Focus();
            return;
        }

        DateFrom = from;
        DateTo = to;
        DialogResult = DialogResult.OK;
    }

    private void ClearAndClose()
    {
        DateFrom = null;
        DateTo = null;
        DialogResult = DialogResult.OK;
    }

    private static DateTimePicker MakeDatePicker(string name) => new()
    {
        Name = name,
        ShowCheckBox = true,
        Checked = false, // unchecked = no limit on this side
        Format = DateTimePickerFormat.Custom,
        CustomFormat = GregorianFormat,
        Font = new Font("Segoe UI", 10F),
        Value = DateTime.Today
    };

    private static Label MakeLabel(string text, float size, bool bold, Color color) => new()
    {
        Text = text,
        AutoSize = true,
        ForeColor = color,
        BackColor = Color.Transparent,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular)
    };

    private static Button MakeButton(string text, bool primary)
    {
        var button = new Button
        {
            Text = text,
            Name = "dateFilter" + text + "Button",
            AutoSize = false,
            Size = new Size(96, 34),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            BackColor = primary ? Color.FromArgb(59, 80, 232) : Color.White,
            ForeColor = primary ? Color.White : Color.FromArgb(18, 26, 56),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = primary ? 0 : 1;
        button.FlatAppearance.BorderColor = Color.FromArgb(206, 216, 239);
        return button;
    }
}
