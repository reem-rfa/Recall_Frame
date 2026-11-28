namespace RecallFrame.WinForms.Controls;

internal static class RecallPalette
{
    private static Color Rgb(int value) => Color.FromArgb(unchecked((int)0xFF000000) | value);

    public static readonly Color Ink = Rgb(0x121A38);
    public static readonly Color Body = Rgb(0x354462);
    public static readonly Color Muted = Rgb(0x5D6B87);
    public static readonly Color Accent = Rgb(0x3B50E8);
    public static readonly Color AccentText = Rgb(0x303FC2);
    public static readonly Color AccentHover = Rgb(0x3245D5);
    public static readonly Color AccentPressed = Rgb(0x293AB5);
    public static readonly Color Selection = Rgb(0xE4E9FF);
    public static readonly Color Canvas = Rgb(0xF5F7FF);
    public static readonly Color Sidebar = Rgb(0xEEF2FD);
    public static readonly Color Surface = Color.White;
    public static readonly Color Input = Rgb(0xF9FAFF);
    public static readonly Color Line = Rgb(0xCED8EF);

    public static readonly Color NightCanvas = Rgb(0x11182D);
    public static readonly Color NightSidebar = Rgb(0x151F39);
    public static readonly Color NightSurface = Rgb(0x1D2945);
    public static readonly Color NightInput = Rgb(0x253253);
    public static readonly Color NightLine = Rgb(0x46577D);
    public static readonly Color NightText = Rgb(0xEEF2FF);
    public static readonly Color NightMuted = Rgb(0xA9B6D3);
    public static readonly Color NightAccent = Rgb(0x4658DB);
    public static readonly Color NightAccentHover = Rgb(0x4B60E7);
    public static readonly Color NightAccentPressed = Rgb(0x3546BA);
    public static readonly Color NightAccentText = Rgb(0xBCC8FF);
    public static readonly Color NightSelection = Rgb(0x28396A);
}
