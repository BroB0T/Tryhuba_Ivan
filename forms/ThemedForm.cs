namespace SkiResort;

public class ThemedForm : Form
{
    private readonly string backgroundImageName;

    public ThemedForm()
    {
        SetBaseValues();
        backgroundImageName = "baseBackground";
    }


    public ThemedForm(string backgroundImageName)
    {
        SetBaseValues();
        this.backgroundImageName = backgroundImageName;
    }

    private void SetBaseValues()
    {
        FormBorderStyle = FormBorderStyle.None;
        ControlBox = false;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1200, 700);
        BackColor = Theme.Background;
        ForeColor = Color.White;
        Font = new Font("Segoe UI Semibold", 11F);
        DoubleBuffered = true;
        BackgroundImageLayout = ImageLayout.Stretch;
    }

    protected void LoadBackground()
    {
        if (!string.IsNullOrEmpty(backgroundImageName))
        {
            BackgroundImage = Theme.LoadImage(backgroundImageName);
        }
    }


    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.PanelBorder, 2);
        e.Graphics.DrawRectangle(pen, 1, 1, Width - 3, Height - 3);
    }

}
