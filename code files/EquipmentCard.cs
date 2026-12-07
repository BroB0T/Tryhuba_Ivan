using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace SkiResort;

[DesignerCategory("Code")]
public class EquipmentCard : Control
{
    private static readonly Font NameFont = new Font("Segoe UI", 11.5F, FontStyle.Bold);
    private static readonly Font InfoFont = new Font("Segoe UI Semibold", 9.5F);
    private static readonly Font PillFont = new Font("Segoe UI", 9F, FontStyle.Bold);

    private static readonly StringFormat Trimmed = new StringFormat
    {
        Trimming = StringTrimming.EllipsisCharacter,
        FormatFlags = StringFormatFlags.NoWrap
    };

    private Equipment equipment;
    private bool selected;
    private bool hover;

    private Panel checkPanel;

    public EquipmentCard()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);

        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Size = new Size(300, 186);

        checkPanel = new Panel();

        checkPanel.Size = new Size(26, 26);
        checkPanel.BackgroundImage = Theme.LoadImage("checkInCircle.png");
        checkPanel.BackgroundImageLayout = ImageLayout.Stretch;
        checkPanel.BackColor = Color.Transparent;
        checkPanel.Visible = false;

        Controls.Add(checkPanel);
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Equipment Item
    {
        get { return equipment; }
        set
        {
            equipment = value;
            Invalidate();
        }
    }

    [Category("Appearance")]
    [DefaultValue(false)]
    public bool Selected
    {
        get { return selected; }
        set
        {
            selected = value;
            checkPanel.Visible = selected;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics graphics = e.Graphics;

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        RectangleF cardRectangle = new RectangleF(
            2,
            2,
            Width - 5,
            Height - 5);

        using GraphicsPath cardPath = Theme.RoundedRect(cardRectangle, 14);

        graphics.SetClip(cardPath);

        Image photo = null;

        if (equipment != null)
        {
            photo = Theme.LoadImage(equipment.ImageFile);
        }

        if (photo != null)
        {
            float imageScale = Math.Max(
                cardRectangle.Width / photo.Width,
                cardRectangle.Height / photo.Height);

            float imageWidth = photo.Width * imageScale;
            float imageHeight = photo.Height * imageScale;

            float imageX = cardRectangle.X + (cardRectangle.Width - imageWidth) / 2;
            float imageY = cardRectangle.Y + (cardRectangle.Height - imageHeight) / 2;

            graphics.DrawImage(photo, imageX, imageY, imageWidth, imageHeight);
        }
        else
        {
            using SolidBrush backgroundBrush = new SolidBrush(Theme.Field);

            graphics.FillRectangle(backgroundBrush, cardRectangle);
        }

        if (equipment != null)
        {
            RectangleF overlayRectangle = new RectangleF(
                cardRectangle.X,
                cardRectangle.Bottom - 96,
                cardRectangle.Width,
                96);

            RectangleF gradientRectangle = new RectangleF(
                overlayRectangle.X,
                overlayRectangle.Y - 1,
                overlayRectangle.Width,
                overlayRectangle.Height + 2);

            using LinearGradientBrush gradientBrush = new LinearGradientBrush(
                gradientRectangle,
                Color.FromArgb(0, 4, 8, 14),
                Color.FromArgb(235, 4, 8, 14),
                90f);

            graphics.FillRectangle(gradientBrush, overlayRectangle);

            string[] equipmentInformation = equipment.Describe().Split('\n');

            float bottomPadding = 10;
            float textLineHeight = 22;
            float textTopPadding = 26;

            float textHeight = equipmentInformation.Length * textLineHeight + textTopPadding;
            float textY = cardRectangle.Bottom - bottomPadding - textHeight;

            RectangleF nameRectangle = new RectangleF(
                cardRectangle.X + 12,
                textY,
                cardRectangle.Width - 24,
                textTopPadding);

            graphics.DrawString(
                equipment.Name,
                NameFont,
                Brushes.White,
                nameRectangle,
                Trimmed);

            textY = textY + textTopPadding;

            foreach (string informationLine in equipmentInformation)
            {
                RectangleF informationRectangle = new RectangleF(
                    cardRectangle.X + 12,
                    textY,
                    cardRectangle.Width - 24,
                    textLineHeight);

                graphics.DrawString(
                    informationLine,
                    InfoFont,
                    Brushes.Gainsboro,
                    informationRectangle,
                    Trimmed);

                textY = textY + textLineHeight;
            }

            DrawMatchPill(graphics, cardRectangle);
        }

        graphics.ResetClip();

        Color borderColor;

        if (selected)
        {
            borderColor = Theme.Green;
        }
        else if (hover)
        {
            borderColor = Color.FromArgb(170, 255, 255, 255);
        }
        else
        {
            borderColor = Color.FromArgb(70, 255, 255, 255);
        }

        float borderWidth = 1.5f;

        if (selected)
        {
            borderWidth = 3.5f;
        }
        else if (hover)
        {
            borderWidth = 2f;
        }

        using Pen borderPen = new Pen(borderColor, borderWidth);

        graphics.DrawPath(borderPen, cardPath);

        if (selected)
        {
            checkPanel.Location = new Point(Width - 38, 12);

            checkPanel.Visible = true;
        }
        else
        {
            checkPanel.Visible = false;
        }
    }

    private void DrawMatchPill(Graphics graphics, RectangleF cardRectangle)
    {
        double matchPercent = equipment.MatchPercent;
        Color matchColor;

        if (matchPercent >= 80)
        {
            matchColor = Theme.Green;
        }
        else if (matchPercent >= 50)
        {
            matchColor = Color.FromArgb(214, 150, 30);
        }
        else
        {
            matchColor = Theme.Red;
        }

        string matchText = matchPercent.ToString("0") + "% match";

        SizeF textSize = graphics.MeasureString(matchText, PillFont);

        RectangleF pillRectangle = new RectangleF(
            cardRectangle.X + 10,
            cardRectangle.Y + 10,
            textSize.Width + 14,
            24);

        using GraphicsPath pillPath = Theme.RoundedRect(pillRectangle, 12);

        using SolidBrush pillBrush = new SolidBrush(Color.FromArgb(235, matchColor));

        graphics.FillPath(pillBrush, pillPath);

        float textX = pillRectangle.X + 7;
        float textY = pillRectangle.Y + (pillRectangle.Height - textSize.Height) / 2;

        graphics.DrawString(matchText, PillFont, Brushes.White, textX, textY);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        hover = false;
        Invalidate();
        base.OnMouseLeave(e);
    }
}
