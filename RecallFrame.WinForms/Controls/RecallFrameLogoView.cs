using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace RecallFrame.WinForms.Controls;

internal sealed class RecallFrameLogoView : Control
{
    // Visible art bounds within the transparent resource, plus a small margin.
    private static readonly Rectangle Artwork = new(159, 160, 1863, 385);
    private static readonly ColorMatrix DarkSidebarMatrix = new(new[]
    {
        new[] { .46f, 0f, 0f, 0f, 0f },
        new[] { 0f, .46f, 0f, 0f, 0f },
        new[] { 0f, 0f, .46f, 0f, 0f },
        new[] { 0f, 0f, 0f, 1f, 0f },
        new[] { .54f, .54f, .54f, 0f, 1f }
    });
    private readonly Bitmap? _image;

    public RecallFrameLogoView()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        TabStop = false;
        AccessibleName = "RecallFrame — Smart Screenshot Search";
        AccessibleRole = AccessibleRole.Graphic;
        using Stream? resource = typeof(RecallFrameLogoView).Assembly
            .GetManifestResourceStream("RecallFrame.WinForms.RecallFrameLogo.Transparent.png");
        if (resource is not null)
        {
            using var original = Image.FromStream(resource);
            _image = new Bitmap(original);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_image is null)
        {
            TextRenderer.DrawText(e.Graphics, "RecallFrame", Font, ClientRectangle, ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            return;
        }

        int inset = LogicalToDeviceUnits(2);
        int availableWidth = Width - 2 * inset;
        int availableHeight = Height - 2 * inset;
        if (availableWidth <= 0 || availableHeight <= 0)
            return;

        float scale = Math.Min(availableWidth / (float)Artwork.Width, availableHeight / (float)Artwork.Height);
        int artworkWidth = Math.Max(1, (int)Math.Round(Artwork.Width * scale));
        int artworkHeight = Math.Max(1, (int)Math.Round(Artwork.Height * scale));
        var target = new Rectangle(inset, (Height - artworkHeight) / 2, artworkWidth, artworkHeight);
        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        if (Parent?.BackColor.GetBrightness() < .35f)
        {
            using var contrast = new ImageAttributes();
            contrast.SetColorMatrix(DarkSidebarMatrix);
            e.Graphics.DrawImage(_image, target, Artwork.X, Artwork.Y,
                Artwork.Width, Artwork.Height, GraphicsUnit.Pixel, contrast);
        }
        else
            e.Graphics.DrawImage(_image, target, Artwork, GraphicsUnit.Pixel);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _image?.Dispose();
        base.Dispose(disposing);
    }
}
