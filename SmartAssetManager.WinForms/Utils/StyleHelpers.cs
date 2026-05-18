using System.Drawing.Drawing2D;

namespace SmartAssetManager.WinForms.Utils;

internal static class StyleHelpers
{
    public static int ShellPadding => 16;
    public static int ContentPadding => 24;
    public static int CardPadding => 20;
    public static int SectionGap => 16;
    public static int RowGap => 12;

    public static Font CreateFont(float size, FontStyle style = FontStyle.Regular, string family = "Segoe UI")
    {
        return new Font(family, size, style, GraphicsUnit.Point);
    }

    public static void ApplyRoundedRegion(Control control, int radius)
    {
        if (control.Width <= 0 || control.Height <= 0)
        {
            return;
        }

        using var path = DrawingHelper.CreateRoundedRectanglePath(control.ClientRectangle, radius);
        control.Region = new Region(path);
    }

    public static void ApplyButtonBase(Button button, Color backColor, Color foreColor, Color borderColor, Color hoverColor)
    {
        button.AutoSize = false;
        button.Height = 42;
        button.MinimumSize = new Size(108, 42);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = borderColor;
        button.FlatAppearance.MouseOverBackColor = hoverColor;
        button.FlatAppearance.MouseDownBackColor = hoverColor;
        button.UseVisualStyleBackColor = false;
        button.Font = CreateFont(9.75f, FontStyle.Bold, "Segoe UI Semibold");
        button.BackColor = backColor;
        button.ForeColor = foreColor;
        button.Cursor = Cursors.Hand;
        button.Padding = new Padding(14, 0, 14, 0);
        button.Margin = new Padding(0, 0, 10, 0);
        button.Resize -= ButtonResizeHandler;
        button.Resize += ButtonResizeHandler;
        ApplyRoundedRegion(button, 12);
    }

    public static Label CreateChipLabel(string text, Color backColor, Color foreColor, int horizontalPadding = 16, int verticalPadding = 9)
    {
        var font = CreateFont(10f, FontStyle.Regular);
        var textSize = TextRenderer.MeasureText(text, font);

        var label = new Label
        {
            AutoSize = false,
            Height = textSize.Height + (verticalPadding * 2),
            Width = Math.Max(96, textSize.Width + (horizontalPadding * 2)),
            Text = text,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = font,
            BackColor = backColor,
            ForeColor = foreColor,
            Margin = new Padding(0, 0, 12, 12)
        };
        label.Resize += (_, _) => ApplyRoundedRegion(label, 14);
        return label;
    }

    public static Panel CreateDivider(int marginTop = 0, int marginBottom = 0)
    {
        return new Panel
        {
            Dock = DockStyle.Top,
            Height = 1,
            BackColor = ColorPalette.Border,
            Margin = new Padding(0, marginTop, 0, marginBottom)
        };
    }

    public static Color Blend(Color source, Color target, double amount)
    {
        var red = Convert.ToInt32(source.R + ((target.R - source.R) * amount));
        var green = Convert.ToInt32(source.G + ((target.G - source.G) * amount));
        var blue = Convert.ToInt32(source.B + ((target.B - source.B) * amount));
        return Color.FromArgb(red, green, blue);
    }

    private static void ButtonResizeHandler(object? sender, EventArgs e)
    {
        if (sender is Control control)
        {
            ApplyRoundedRegion(control, 12);
        }
    }
}
