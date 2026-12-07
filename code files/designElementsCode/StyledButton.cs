using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SkiResort;

public enum ButtonKind { Green, Red, Neutral }


[DesignerCategory("Code")]
public class StyledButton : Button
{
    private ButtonKind _kind = ButtonKind.Green;
    private bool _hover;
    private bool _pressed;

    public StyledButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Background;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        Cursor = Cursors.Hand;
        Size = new Size(150, 48);
    }

    [Category("Appearance"), DefaultValue(ButtonKind.Green)]
    public ButtonKind Kind
    {
        get => _kind;
        set { _kind = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color fill = !Enabled ? Theme.Disabled : _kind switch
        {
            ButtonKind.Red => _hover ? Theme.RedHover : Theme.Red,
            ButtonKind.Neutral => _hover ? Theme.NeutralHover : Theme.Neutral,
            _ => _hover ? Theme.GreenHover : Theme.Green,
        };
        if (Enabled && _pressed) fill = ControlPaint.Dark(fill, 0.1f);

        g.Clear(fill);

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, Enabled ? ForeColor : Theme.DisabledText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        using var path = Theme.RoundedRect(new RectangleF(0, 0, Width, Height), 10);
        Region = new Region(path);
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
}
