using System.Drawing.Drawing2D;

namespace RecallFrame.WinForms.Controls;

// Borderless 32x32 icon button that draws a funnel with GDI+.
// It is a plain Control (not a Button) so the app's button renderer never paints over it.
// Colors follow the surface behind it, so it works in both Light and Dark appearance.
internal sealed class FilterIconButton : Control
{
    private readonly ToolTip toolTip = new();
    private bool hover;
    private bool pressed;
    private bool active;
    private string toolTipText = "Filter by date";

    public FilterIconButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint |
                 ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Size = new Size(32, 32);
        TabStop = true;
        AccessibleRole = AccessibleRole.PushButton;
        AccessibleName = "Filter by date";
        toolTip.SetToolTip(this, toolTipText);
    }

    /// <summary>True when a date filter is applied: accent icon + dot.</summary>
    public bool Active
    {
        get => active;
        set
        {
            if (active == value) return;
            active = value;
            Invalidate();
        }
    }

    public string ToolTipText
    {
        get => toolTipText;
        set
        {
            toolTipText = value;
            AccessibleDescription = value;
            toolTip.SetToolTip(this, value);
        }
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = pressed = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) { pressed = true; Focus(); Invalidate(); }
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Enter or Keys.Space)
        {
            e.Handled = true;
            OnClick(EventArgs.Empty);
        }
        base.OnKeyDown(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) toolTip.Dispose();
        base.Dispose(disposing);
    }

    private Color SurfaceColor()
    {
        Control? surface = Parent;
        while (surface is not null && surface.BackColor.A < 255)
            surface = surface.Parent;
        return surface?.BackColor ?? SystemColors.Control;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        Color surface = SurfaceColor();
        bool dark = surface.GetBrightness() < .4f;
        g.Clear(surface);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int Px(int value) => LogicalToDeviceUnits(value);
        Rectangle bounds = ClientRectangle;
        bounds.Inflate(-1, -1);

        // Hover / pressed / active background (rounded, no border).
        Color? fill = pressed ? (dark ? RecallPalette.NightSelection : RecallPalette.Selection)
            : hover ? (dark ? RecallPalette.NightInput : RecallPalette.Selection)
            : active ? (dark ? RecallPalette.NightInput : RecallPalette.Canvas)
            : null;
        if (fill is Color background && bounds.Width > 2 && bounds.Height > 2)
        {
            using GraphicsPath shape = RoundedRect(bounds, Math.Min(Px(8), bounds.Height / 2));
            using SolidBrush brush = new(background);
            g.FillPath(brush, shape);
        }

        if (Focused && ShowFocusCues)
        {
            using GraphicsPath ring = RoundedRect(bounds, Math.Min(Px(8), bounds.Height / 2));
            using Pen focus = new(dark ? RecallPalette.NightLine : RecallPalette.Line, 1f);
            g.DrawPath(focus, ring);
        }

        // Same stroke as Home's search magnifier: AccentText, 2px, round caps.
        Color ink = active
            ? (dark ? RecallPalette.NightAccentText : RecallPalette.Accent)
            : (dark ? RecallPalette.NightAccentText : RecallPalette.AccentText);

        float cx = ClientSize.Width / 2f;
        float cy = ClientSize.Height / 2f;
        float half = Px(8);           // half width of the funnel top
        float top = cy - Px(7);
        float neck = cy + Px(1);      // where the cone meets the stem
        float stemHalf = Px(2);
        float bottom = cy + Px(7);

        using GraphicsPath funnel = new();
        funnel.AddLines(new[]
        {
            new PointF(cx - half, top),
            new PointF(cx + half, top),
            new PointF(cx + stemHalf, neck),
            new PointF(cx + stemHalf, bottom - Px(1)),
            new PointF(cx - stemHalf, bottom),
            new PointF(cx - stemHalf, neck)
        });
        funnel.CloseFigure();

        if (active)
        {
            using SolidBrush body = new(Color.FromArgb(70, ink));
            g.FillPath(body, funnel);
        }
        using (Pen stroke = new(ink, Px(2)) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawPath(stroke, funnel);

        if (active)
        {
            float dot = Px(7);
            using SolidBrush badge = new(dark ? RecallPalette.NightAccentText : RecallPalette.Accent);
            using Pen ring = new(surface, Px(2));
            RectangleF circle = new(cx + half - dot / 2f, top - dot / 2f, dot, dot);
            g.FillEllipse(badge, circle);
            g.DrawEllipse(ring, circle);
        }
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
