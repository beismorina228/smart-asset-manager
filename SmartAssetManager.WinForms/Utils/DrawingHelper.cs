using System.Drawing.Drawing2D;

namespace SmartAssetManager.WinForms.Utils;

internal static class DrawingHelper
{
    public static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        var diameter = radius * 2;
        var adjustedBounds = new Rectangle(bounds.X, bounds.Y, Math.Max(1, bounds.Width - 1), Math.Max(1, bounds.Height - 1));
        var path = new GraphicsPath();

        path.AddArc(adjustedBounds.X, adjustedBounds.Y, diameter, diameter, 180, 90);
        path.AddArc(adjustedBounds.Right - diameter, adjustedBounds.Y, diameter, diameter, 270, 90);
        path.AddArc(adjustedBounds.Right - diameter, adjustedBounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(adjustedBounds.X, adjustedBounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
