using System.Drawing.Drawing2D;

namespace SmartAssetManager.WinForms.Utils;

internal class CardPanel : Panel
{
    public CardPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = UiTheme.CardColor;
        BorderColor = UiTheme.BorderColor;
        Padding = new Padding(22);
        Margin = new Padding(0);
    }

    public int CornerRadius { get; set; } = 22;
    public Color BorderColor { get; set; }
    public Color AccentColor { get; set; } = Color.Empty;

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var shadowBounds = ClientRectangle;
        shadowBounds.Inflate(-1, -1);
        shadowBounds.Offset(0, 2);

        using (var shadowPath = DrawingHelper.CreateRoundedRectanglePath(shadowBounds, CornerRadius))
        using (var shadowBrush = new SolidBrush(Color.FromArgb(14, 15, 23, 42)))
        {
            e.Graphics.FillPath(shadowBrush, shadowPath);
        }

        var borderBounds = ClientRectangle;
        borderBounds.Inflate(-1, -1);

        using (var backgroundPath = DrawingHelper.CreateRoundedRectanglePath(borderBounds, CornerRadius))
        using (var backgroundBrush = new SolidBrush(BackColor))
        using (var borderPen = new Pen(BorderColor, 1f))
        {
            e.Graphics.FillPath(backgroundBrush, backgroundPath);
            e.Graphics.DrawPath(borderPen, backgroundPath);
        }

        if (AccentColor != Color.Empty)
        {
            using var accentBrush = new SolidBrush(AccentColor);
            e.Graphics.FillRectangle(accentBrush, 0, 20, 5, Math.Max(20, Height - 40));
        }
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);

        if (Width <= 0 || Height <= 0)
        {
            return;
        }

        using var path = DrawingHelper.CreateRoundedRectanglePath(ClientRectangle, CornerRadius);
        Region = new Region(path);
    }
}
