using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;

namespace RecallFrame.WinForms.Controls;

// Keep native button behavior and use one renderer for the app's action buttons.
internal static class RecallButtonTheme
{
    private enum Role { Primary, Secondary, Destructive, Back, Navigation }

    private readonly record struct Palette(Color Fill, Color Border, Color Ink, Color Hover, Color Pressed);

    private sealed class ButtonState(Role role)
    {
        public Role Role { get; } = role;
        public bool Dark { get; set; }
        public bool Hover { get; set; }
        public bool Pressed { get; set; }
    }

    private static readonly ConditionalWeakTable<Button, ButtonState> States = new();

    public static void Apply(Button button, bool dark, Color originalBackground, bool navigation)
    {
        var state = States.GetValue(button, control => Attach(control, GetRole(control, originalBackground, navigation)));
        state.Dark = dark;
        button.FlatStyle = FlatStyle.Flat;
        button.UseVisualStyleBackColor = false;
        button.Invalidate();
    }

    private static Role GetRole(Button button, Color background, bool navigation)
    {
        if (navigation) return Role.Navigation;
        if (button.Name is "btnBack" or "backToHomeButton" || button.Text == "Back")
            return Role.Back;
        string caption = button.Text.TrimStart(' ', '+', '✦', '✓', '✕', '×', '&');
        if (caption.StartsWith("Delete", StringComparison.OrdinalIgnoreCase) ||
            caption.StartsWith("Remove", StringComparison.OrdinalIgnoreCase) ||
            button.Name.StartsWith("btnDelete", StringComparison.OrdinalIgnoreCase))
            return Role.Destructive;
        if (caption is "Apply" or "OK" or "Search" or "Open AI Description" ||
            caption.StartsWith("Save", StringComparison.OrdinalIgnoreCase) ||
            caption.StartsWith("Generate", StringComparison.OrdinalIgnoreCase) ||
            (background.GetBrightness() < .65f && background.B > background.R * 1.28 &&
                background.B > background.G * 1.08))
            return Role.Primary;
        return Role.Secondary;
    }

    private static ButtonState Attach(Button button, Role role)
    {
        var state = new ButtonState(role);
        button.Cursor = Cursors.Hand;
        button.AutoEllipsis = role != Role.Back;
        if (role == Role.Back)
        {
            button.AccessibleName ??= "Back";
            button.Text = string.Empty;
            var tooltip = new ToolTip();
            tooltip.SetToolTip(button, button.AccessibleName);
            button.Disposed += (_, _) => tooltip.Dispose();
        }

        void SetPressed(bool pressed)
        {
            state.Pressed = pressed;
            button.Invalidate();
        }

        button.Paint += (_, e) => Paint(button, state, e.Graphics);
        button.SizeChanged += (_, _) => button.Invalidate();
        button.MouseEnter += (_, _) => { state.Hover = true; button.Invalidate(); };
        button.MouseLeave += (_, _) => { state.Hover = false; SetPressed(false); };
        button.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) SetPressed(true); };
        button.MouseUp += (_, _) => SetPressed(false);
        button.MouseCaptureChanged += (_, _) => { if (!button.Capture) SetPressed(false); };
        button.KeyDown += (_, e) => { if (e.KeyCode == Keys.Space) SetPressed(true); };
        button.KeyUp += (_, e) => { if (e.KeyCode == Keys.Space) SetPressed(false); };
        button.GotFocus += (_, _) => button.Invalidate();
        button.LostFocus += (_, _) => SetPressed(false);
        button.EnabledChanged += (_, _) => SetPressed(false);
        return state;
    }

    private static Palette GetPalette(Button button, ButtonState state)
    {
        static Color C(int rgb) => Color.FromArgb(unchecked((int)0xFF000000) | rgb);
        if (SystemInformation.HighContrast)
            return new(SystemColors.Control, SystemColors.WindowText,
                button.Enabled ? SystemColors.ControlText : SystemColors.GrayText,
                SystemColors.ControlLight, SystemColors.ControlDark);

        if (!button.Enabled)
            return state.Dark
                ? new(C(0x253347), C(0x3B4D64), C(0xA2B1C5), Color.Empty, Color.Empty)
                : new(C(0xE9EEF4), C(0xD9E2ED), C(0x63748A), Color.Empty, Color.Empty);

        return (state.Dark, state.Role) switch
        {
            (_, Role.Navigation) => new(button.BackColor, Color.Empty, button.ForeColor,
                state.Dark ? RecallPalette.NightInput : RecallPalette.Canvas,
                state.Dark ? RecallPalette.NightSelection : RecallPalette.Selection),
            (true, Role.Primary) => new(RecallPalette.NightAccent, Color.Empty, Color.White,
                RecallPalette.NightAccentHover, RecallPalette.NightAccentPressed),
            (false, Role.Primary) => new(RecallPalette.Accent, Color.Empty, Color.White,
                RecallPalette.AccentHover, RecallPalette.AccentPressed),
            (true, Role.Destructive) => new(C(0x372936), C(0x734753), C(0xFFB8C1), C(0x4A303E), C(0x573745)),
            (false, Role.Destructive) => new(C(0xFFF4F4), C(0xECC5C8), C(0x982E3A), C(0xFFE8EA), C(0xFADADD)),
            (true, _) => new(RecallPalette.NightSurface, RecallPalette.NightLine, RecallPalette.NightText,
                RecallPalette.NightInput, RecallPalette.NightSelection),
            _ => new(RecallPalette.Surface, RecallPalette.Line, RecallPalette.Ink,
                RecallPalette.Canvas, RecallPalette.Selection)
        };
    }

    private static void Paint(Button button, ButtonState state, Graphics graphics)
    {
        Rectangle bounds = button.ClientRectangle;
        if (bounds.Width < 3 || bounds.Height < 3)
            return;

        Control? surface = button.Parent;
        while (surface is not null && surface.BackColor.A < 255)
            surface = surface.Parent;
        Color background = surface?.BackColor ?? SystemColors.Control;
        graphics.Clear(background);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        int Px(int value) => button.LogicalToDeviceUnits(value);
        bounds.Inflate(-1, -1);
        float diameter = Math.Min(Math.Min(bounds.Width, bounds.Height), Math.Max(2, Px(14)));
        using var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        Palette palette = GetPalette(button, state);
        Color fill = button.Enabled && state.Pressed ? palette.Pressed
            : button.Enabled && state.Hover ? palette.Hover : palette.Fill;
        using var brush = new SolidBrush(fill.A == 0 ? background : fill);
        graphics.FillPath(brush, path);
        Color border = button.Focused && button.Enabled ? palette.Ink : palette.Border;
        if (!border.IsEmpty)
        {
            using var outline = new Pen(border, button.Focused ? Math.Max(1, Px(1)) : 1);
            graphics.DrawPath(outline, path);
        }

        if (state.Role == Role.Back)
        {
            float cx = button.ClientSize.Width / 2f;
            float cy = button.ClientSize.Height / 2f;
            float unit = Math.Min(Px(5), Math.Min(bounds.Width, bounds.Height) / 4f);
            using var icon = new Pen(palette.Ink, Math.Max(1.5f, Px(2)))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            graphics.DrawLines(icon, new[]
            {
                new PointF(cx + unit / 2, cy - unit),
                new PointF(cx - unit / 2, cy),
                new PointF(cx + unit / 2, cy + unit)
            });
            return;
        }

        int inset = Math.Min(Px(8), bounds.Width / 8);
        var textBounds = Rectangle.FromLTRB(bounds.Left + Math.Max(inset, button.Padding.Left), bounds.Top,
            bounds.Right - Math.Max(inset, button.Padding.Right), bounds.Bottom);
        if (textBounds.Width <= 0)
            return;

        TextFormatFlags alignment = button.TextAlign switch
        {
            ContentAlignment.TopLeft or ContentAlignment.MiddleLeft or ContentAlignment.BottomLeft => TextFormatFlags.Left,
            ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight => TextFormatFlags.Right,
            _ => TextFormatFlags.HorizontalCenter
        };
        TextRenderer.DrawText(graphics, button.Text, button.Font, textBounds, palette.Ink,
            alignment | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.PreserveGraphicsClipping |
            (button.UseMnemonic ? TextFormatFlags.HidePrefix : TextFormatFlags.NoPrefix) |
            (button.RightToLeft == RightToLeft.Yes ? TextFormatFlags.RightToLeft : 0));
    }
}
