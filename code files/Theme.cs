using System.Drawing.Drawing2D;

namespace SkiResort;

public static class Theme
{
    public static readonly Color Background = Color.FromArgb(14, 20, 28);
    public static readonly Color PanelFill = Color.FromArgb(232, 19, 28, 38);
    public static readonly Color PanelBorder = Color.FromArgb(90, 120, 150, 180);
    public static readonly Color Field = Color.FromArgb(30, 42, 56);
    public static readonly Color Muted = Color.FromArgb(160, 176, 192);
    public static readonly Color Green = Color.FromArgb(40, 160, 90);
    public static readonly Color GreenHover = Color.FromArgb(54, 186, 110);
    public static readonly Color Red = Color.FromArgb(196, 56, 48);
    public static readonly Color RedHover = Color.FromArgb(222, 80, 68);
    public static readonly Color Neutral = Color.FromArgb(62, 78, 98);
    public static readonly Color NeutralHover = Color.FromArgb(82, 100, 124);
    public static readonly Color Disabled = Color.FromArgb(58, 63, 72);
    public static readonly Color DisabledText = Color.FromArgb(135, 142, 152);

    private static readonly Dictionary<string, Image> Cache = new();

    public static Image LoadImage(string file)
    {
        string name = Path.GetFileNameWithoutExtension(file);
        return Properties.Resources.ResourceManager.GetObject(name) as Image;
    }


    public static GraphicsPath RoundedRect(RectangleF r, float radius)
    {
        float d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
