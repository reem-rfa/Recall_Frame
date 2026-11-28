using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace RecallFrame.WinForms.Controls;

// Small floating confirmation card: green check + message, centered on the owner window.
// No buttons: it stays ~3 s, fades out, then closes and disposes itself.
// Colors are painted here (Light/Dark) so the app's theme pass cannot alter the card.
internal sealed class SuccessToast : Form
{
    private const int VisibleMs = 3000;
    private const int FadeMs = 350;

    private readonly string message;
    private readonly bool dark;
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 30 };
    private readonly Stopwatch clock = new();

    private SuccessToast(string message, bool dark)
    {
        this.message = message;
        this.dark = dark;

        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        BackColor = CardColor;
        Name = "SuccessToast";
        Text = message;
        AccessibleRole = AccessibleRole.Alert;
        AccessibleName = message;

        timer.Tick += (_, _) => Animate();
    }

    private Color CardColor => dark ? RecallPalette.NightSurface : Color.White;
    private Color BorderColor => dark ? RecallPalette.NightLine : RecallPalette.Line;
    private Color TextColor => dark ? RecallPalette.NightText : RecallPalette.Ink;

    /// <summary>Shows the toast centered over <paramref name="owner"/> without stealing focus.</summary>
    public static void ShowCentered(Form owner, string message, bool dark)
    {
        var toast = new SuccessToast(message, dark);
        int Px(int value) => owner.LogicalToDeviceUnits(value);

        int textWidth = TextRenderer.MeasureText(message, toast.Font).Width;
        Size size = new(Px(24) + Px(32) + Px(14) + textWidth + Px(28), Px(72));
        Rectangle area = owner.Bounds;
        toast.Bounds = new Rectangle(
            area.Left + (area.Width - size.Width) / 2,
            area.Top + (area.Height - size.Height) / 2,
            size.Width, size.Height);

        using (GraphicsPath shape = RoundedRect(new Rectangle(Point.Empty, size), Px(14)))
            toast.Region = new Region(shape);

        toast.Show(owner);
        toast.clock.Start();
        toast.timer.Start();
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            const int WS_EX_TOOLWINDOW = 0x00000080;
            const int WS_EX_NOACTIVATE = 0x08000000;
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
            return cp;
        }
    }

    private void Animate()
    {
        long elapsed = clock.ElapsedMilliseconds;
        if (elapsed < VisibleMs)
            return;

        double fade = (elapsed - VisibleMs) / (double)FadeMs;
        if (fade >= 1)
        {
            timer.Stop();
            Close(); // Dispose follows (shown modeless)
            return;
        }
        Opacity = 1 - fade;
    }

    protected override void OnPaintBackground(PaintEventArgs e) { /* painted in OnPaint */ }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int Px(int value) => LogicalToDeviceUnits(value);
        Rectangle card = ClientRectangle;

        using (SolidBrush fill = new(CardColor))
            g.FillRectangle(fill, card);
        using (GraphicsPath outline = RoundedRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), Px(14)))
        using (Pen border = new(BorderColor, 1f))
            g.DrawPath(border, outline);

        // Green circle with a white check mark.
        int iconSize = Px(32);
        Rectangle icon = new(Px(24), (card.Height - iconSize) / 2, iconSize, iconSize);
        using (SolidBrush green = new(Color.FromArgb(34, 163, 94)))
            g.FillEllipse(green, icon);
        using (Pen check = new(Color.White, Math.Max(2f, Px(3)))
               { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
        {
            g.DrawLines(check, new[]
            {
                new PointF(icon.Left + icon.Width * 0.28f, icon.Top + icon.Height * 0.53f),
                new PointF(icon.Left + icon.Width * 0.44f, icon.Top + icon.Height * 0.68f),
                new PointF(icon.Left + icon.Width * 0.73f, icon.Top + icon.Height * 0.36f)
            });
        }

        Rectangle text = Rectangle.FromLTRB(icon.Right + Px(14), 0, card.Width - Px(20), card.Height);
        TextRenderer.DrawText(g, message, Font, text, TextColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            timer.Stop();
            timer.Dispose();
            Region?.Dispose();
        }
        base.Dispose(disposing);
    }

    private static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        int d = Math.Max(1, radius * 2);
        var path = new GraphicsPath();
        path.AddArc(r.Left, r.Top, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
