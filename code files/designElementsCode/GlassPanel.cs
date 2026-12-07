using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SkiResort;

/// <summary>Semi-transparent dark rounded panel drawn over the background image.</summary>
[DesignerCategory("Code")]
public class GlassPanel : Panel
{
    public GlassPanel()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint, true);
        BackColor = Color.Transparent;
    }

    [Category("Appearance"), DefaultValue(18)]
    public int CornerRadius { get; set; } = 18;

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using GraphicsPath path = Theme.RoundedRect(new RectangleF(1, 1, Width - 3, Height - 3), CornerRadius);
        using var brush = new SolidBrush(Theme.PanelFill);
        using var pen = new Pen(Theme.PanelBorder, 1.5f);
        e.Graphics.FillPath(brush, path);
        e.Graphics.DrawPath(pen, path);
    }
}
