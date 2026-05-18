using System.Drawing.Drawing2D;

namespace SmartAssetManager.WinForms.Utils;

internal enum InsightChartStyle
{
    Column,
    HorizontalBar,
    Doughnut,
    Line
}

internal sealed class InsightChartPoint
{
    public InsightChartPoint(string label, decimal value, Color? color = null)
    {
        Label = label;
        Value = value;
        Color = color;
    }

    public string Label { get; }
    public decimal Value { get; }
    public Color? Color { get; }
}

internal sealed class InsightChartControl : Control
{
    private static readonly Color[] DefaultPalette =
    {
        ColorPalette.Accent,
        ColorPalette.Success,
        ColorPalette.Warning,
        ColorPalette.Danger,
        Color.FromArgb(168, 85, 247),
        Color.FromArgb(14, 165, 233)
    };

    private readonly List<InsightChartPoint> _points;
    private readonly Font _labelFont;
    private readonly Font _valueFont;
    private readonly Font _centerFont;

    public InsightChartControl()
    {
        _points = new List<InsightChartPoint>();
        _labelFont = StyleHelpers.CreateFont(9f);
        _valueFont = StyleHelpers.CreateFont(9f, FontStyle.Bold, "Segoe UI Semibold");
        _centerFont = StyleHelpers.CreateFont(18f, FontStyle.Bold, "Segoe UI Semibold");

        BackColor = Color.White;
        ForeColor = ColorPalette.Text;
        DoubleBuffered = true;
        Padding = new Padding(6);
        MinimumSize = new Size(160, 140);
        EmptyMessage = "No data available.";
        ShowLegend = true;
        ShowValueLabels = true;
        ChartStyle = InsightChartStyle.Column;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
    }

    public InsightChartStyle ChartStyle { get; set; }
    public string EmptyMessage { get; set; }
    public bool ShowLegend { get; set; }
    public bool ShowValueLabels { get; set; }

    public void SetData(IEnumerable<InsightChartPoint> points)
    {
        _points.Clear();
        _points.AddRange(points.Where(point => point.Value >= 0).Take(8));
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
        {
            return;
        }

        var contentBounds = CreateRectangle(
            Padding.Left,
            Padding.Top,
            ClientSize.Width - Padding.Horizontal,
            ClientSize.Height - Padding.Vertical);

        using var backgroundBrush = new SolidBrush(BackColor);
        e.Graphics.FillRectangle(backgroundBrush, ClientRectangle);

        if (!HasUsableBounds(contentBounds, 72, 72))
        {
            DrawEmptyState(e.Graphics, contentBounds, "Chart area is too small.");
            return;
        }

        if (_points.Count == 0 || _points.All(point => point.Value <= 0))
        {
            DrawEmptyState(e.Graphics, contentBounds, EmptyMessage);
            return;
        }

        switch (ChartStyle)
        {
            case InsightChartStyle.HorizontalBar:
                DrawHorizontalBars(e.Graphics, contentBounds);
                break;
            case InsightChartStyle.Doughnut:
                DrawDoughnut(e.Graphics, contentBounds);
                break;
            case InsightChartStyle.Line:
                DrawLineChart(e.Graphics, contentBounds);
                break;
            default:
                DrawColumnChart(e.Graphics, contentBounds);
                break;
        }
    }

    private void DrawColumnChart(Graphics graphics, Rectangle bounds)
    {
        var plot = CreateRectangle(bounds.X + 10, bounds.Y + 14, bounds.Width - 20, bounds.Height - 60);
        if (!HasUsableBounds(plot, 72, 84))
        {
            DrawEmptyState(graphics, bounds, "Chart area is too small.");
            return;
        }

        DrawGridLines(graphics, plot, 4);

        var maxValue = Math.Max(1m, _points.Max(point => point.Value));
        var slotWidth = Math.Max(1, plot.Width / Math.Max(1, _points.Count));
        var gap = Math.Max(4, Math.Min(10, slotWidth / 5));
        var barWidth = Math.Max(12, slotWidth - gap);
        var usableHeight = Math.Max(8, plot.Height - 22);

        for (var index = 0; index < _points.Count; index++)
        {
            var point = _points[index];
            var barHeight = Math.Max(4, Convert.ToInt32((point.Value / maxValue) * usableHeight));
            var x = plot.Left + (index * slotWidth) + (gap / 2);
            var barBounds = CreateRectangle(x, plot.Bottom - barHeight, barWidth, barHeight);
            if (!HasUsableBounds(barBounds))
            {
                continue;
            }

            var color = ResolveColor(point, index);

            using (var barPath = DrawingHelper.CreateRoundedRectanglePath(barBounds, 8))
            using (var fillBrush = new SolidBrush(color))
            {
                graphics.FillPath(fillBrush, barPath);
            }

            if (ShowValueLabels)
            {
                var valueBounds = CreateRectangle(x - 6, barBounds.Top - 24, barWidth + 12, 20);
                TextRenderer.DrawText(graphics, point.Value.ToString("0"), _valueFont, valueBounds, ColorPalette.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            var labelBounds = CreateRectangle(x - 8, plot.Bottom + 10, barWidth + 16, 34);
            TextRenderer.DrawText(graphics, point.Label, _labelFont, labelBounds, ColorPalette.MutedText, TextFormatFlags.HorizontalCenter | TextFormatFlags.WordEllipsis | TextFormatFlags.EndEllipsis);
        }
    }

    private void DrawHorizontalBars(Graphics graphics, Rectangle bounds)
    {
        var plot = CreateRectangle(bounds.X + 6, bounds.Y + 4, bounds.Width - 12, bounds.Height - 8);
        if (!HasUsableBounds(plot, 120, 84))
        {
            DrawEmptyState(graphics, bounds, "Chart area is too small.");
            return;
        }

        var rowHeight = Math.Max(36, plot.Height / Math.Max(1, _points.Count));
        var maxValue = Math.Max(1m, _points.Max(point => point.Value));
        var labelWidth = Math.Min(110, Math.Max(56, plot.Width / 3));
        var barLeft = plot.Left + labelWidth + 12;
        var barWidth = Math.Max(0, plot.Right - barLeft - 12);
        if (barWidth < 24)
        {
            DrawEmptyState(graphics, bounds, "Chart area is too small.");
            return;
        }

        for (var index = 0; index < _points.Count; index++)
        {
            var point = _points[index];
            var color = ResolveColor(point, index);
            var top = plot.Top + (index * rowHeight) + 6;
            var labelBounds = CreateRectangle(plot.Left, top - 2, labelWidth, rowHeight - 8);
            var trackBounds = CreateRectangle(barLeft, top + 6, barWidth, 14);
            var fillWidth = Math.Min(barWidth, Math.Max(10, Convert.ToInt32((point.Value / maxValue) * barWidth)));
            var fillBounds = CreateRectangle(barLeft, top + 6, fillWidth, 14);

            TextRenderer.DrawText(graphics, point.Label, _labelFont, labelBounds, ColorPalette.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            if (HasUsableBounds(trackBounds))
            {
                using var trackBrush = new SolidBrush(ColorPalette.Background);
                using var trackPath = DrawingHelper.CreateRoundedRectanglePath(trackBounds, 7);
                graphics.FillPath(trackBrush, trackPath);
            }

            if (HasUsableBounds(fillBounds))
            {
                using var fillBrush = new SolidBrush(color);
                using var fillPath = DrawingHelper.CreateRoundedRectanglePath(fillBounds, 7);
                graphics.FillPath(fillBrush, fillPath);
            }

            var valueBounds = CreateRectangle(barLeft, top + 22, barWidth, 18);
            TextRenderer.DrawText(graphics, point.Value.ToString("0"), _valueFont, valueBounds, ColorPalette.MutedText, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }
    }

    private void DrawDoughnut(Graphics graphics, Rectangle bounds)
    {
        var total = _points.Sum(point => point.Value);
        if (total <= 0)
        {
            return;
        }

        if (!HasUsableBounds(bounds, 90, 90))
        {
            DrawEmptyState(graphics, bounds, "Chart area is too small.");
            return;
        }

        var legendWidth = ShowLegend ? Math.Min(158, Math.Max(0, bounds.Width / 2)) : 0;
        var chartWidth = ShowLegend ? Math.Max(0, bounds.Width - legendWidth - 18) : Math.Max(0, bounds.Width - 16);
        var chartHeight = ShowLegend ? Math.Max(0, bounds.Height - 12) : Math.Max(0, bounds.Height - 16);
        if (ShowLegend && chartWidth < 80)
        {
            legendWidth = 0;
            chartWidth = Math.Max(0, bounds.Width - 16);
            chartHeight = Math.Max(0, bounds.Height - 16);
        }

        var chartBounds = ShowLegend
            ? CreateRectangle(bounds.Left + 6, bounds.Top + 6, chartWidth, chartHeight)
            : CreateRectangle(bounds.Left + 8, bounds.Top + 8, chartWidth, chartHeight);
        chartBounds = Square(chartBounds);
        if (!HasUsableBounds(chartBounds, 60, 60))
        {
            DrawEmptyState(graphics, bounds, "Chart area is too small.");
            return;
        }

        var ringThickness = Math.Max(8f, Math.Min(20f, Math.Min(chartBounds.Width, chartBounds.Height) / 5f));
        using var ringPen = new Pen(ColorPalette.Border, ringThickness);
        graphics.DrawArc(ringPen, chartBounds, 0, 360);

        var startAngle = -90f;
        for (var index = 0; index < _points.Count; index++)
        {
            var point = _points[index];
            var color = ResolveColor(point, index);
            var sweepAngle = (float)(point.Value / total * 360m);
            using var segmentPen = new Pen(color, ringThickness)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            graphics.DrawArc(segmentPen, chartBounds, startAngle, sweepAngle);
            startAngle += sweepAngle;
        }

        var innerInset = Math.Min(44, Math.Min(chartBounds.Width, chartBounds.Height) / 4);
        var centerTextBounds = CreateRectangle(
            chartBounds.X + innerInset,
            chartBounds.Y + innerInset,
            chartBounds.Width - (innerInset * 2),
            chartBounds.Height - (innerInset * 2));
        if (HasUsableBounds(centerTextBounds))
        {
            TextRenderer.DrawText(
                graphics,
                total.ToString("0"),
                _centerFont,
                centerTextBounds,
                ColorPalette.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        if (!ShowLegend || legendWidth <= 0)
        {
            return;
        }

        var legendLeft = chartBounds.Right + 18;
        var legendRowHeight = Math.Max(28, (bounds.Height - 12) / Math.Max(1, _points.Count));

        for (var index = 0; index < _points.Count; index++)
        {
            var point = _points[index];
            var color = ResolveColor(point, index);
            var top = bounds.Top + 12 + (index * legendRowHeight);

            using var dotBrush = new SolidBrush(color);
            graphics.FillEllipse(dotBrush, legendLeft, top + 8, 12, 12);

            var labelBounds = CreateRectangle(legendLeft + 18, top + 2, legendWidth - 18, 18);
            var valueBounds = CreateRectangle(legendLeft + 18, top + 18, legendWidth - 18, 16);
            var percentage = total == 0 ? 0 : point.Value / total * 100m;

            TextRenderer.DrawText(graphics, point.Label, _labelFont, labelBounds, ColorPalette.Text, TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(graphics, $"{point.Value:0} ({percentage:0}%)", _valueFont, valueBounds, ColorPalette.MutedText, TextFormatFlags.EndEllipsis);
        }
    }

    private void DrawLineChart(Graphics graphics, Rectangle bounds)
    {
        var plot = CreateRectangle(bounds.X + 18, bounds.Y + 18, bounds.Width - 34, bounds.Height - 64);
        if (!HasUsableBounds(plot, 84, 84))
        {
            DrawEmptyState(graphics, bounds, "Chart area is too small.");
            return;
        }

        DrawGridLines(graphics, plot, 4);

        var maxValue = Math.Max(1m, _points.Max(point => point.Value));
        var xStep = _points.Count == 1 ? 0 : plot.Width / (_points.Count - 1f);
        var plotPoints = new PointF[_points.Count];

        for (var index = 0; index < _points.Count; index++)
        {
            var point = _points[index];
            var x = plot.Left + (xStep * index);
            var y = plot.Bottom - (float)(point.Value / maxValue * (plot.Height - 16));
            plotPoints[index] = new PointF(x, y);
        }

        using (var linePen = new Pen(ColorPalette.Accent, 3f))
        {
            if (plotPoints.Length > 1)
            {
                graphics.DrawLines(linePen, plotPoints);
            }
        }

        for (var index = 0; index < plotPoints.Length; index++)
        {
            var color = ResolveColor(_points[index], index);
            var pointLocation = plotPoints[index];
            using var pointBrush = new SolidBrush(color);
            graphics.FillEllipse(pointBrush, pointLocation.X - 5, pointLocation.Y - 5, 10, 10);

            if (ShowValueLabels)
            {
                var valueBounds = CreateRectangle((int)pointLocation.X - 24, (int)pointLocation.Y - 28, 48, 18);
                TextRenderer.DrawText(graphics, _points[index].Value.ToString("0"), _valueFont, valueBounds, ColorPalette.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            var labelBounds = CreateRectangle((int)pointLocation.X - 36, plot.Bottom + 8, 72, 24);
            TextRenderer.DrawText(graphics, _points[index].Label, _labelFont, labelBounds, ColorPalette.MutedText, TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    private static Rectangle Square(Rectangle bounds)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return Rectangle.Empty;
        }

        var size = Math.Min(bounds.Width, bounds.Height);
        var x = bounds.Left + ((bounds.Width - size) / 2);
        var y = bounds.Top + ((bounds.Height - size) / 2);
        return new Rectangle(x, y, size, size);
    }

    private static void DrawGridLines(Graphics graphics, Rectangle plotBounds, int lineCount)
    {
        using var gridPen = new Pen(Color.FromArgb(230, 235, 244), 1f);
        for (var index = 0; index <= lineCount; index++)
        {
            var y = plotBounds.Top + ((plotBounds.Height / (float)lineCount) * index);
            graphics.DrawLine(gridPen, plotBounds.Left, y, plotBounds.Right, y);
        }
    }

    private static Color ResolveColor(InsightChartPoint point, int index)
    {
        return point.Color ?? DefaultPalette[index % DefaultPalette.Length];
    }

    private void DrawEmptyState(Graphics graphics, Rectangle bounds, string message)
    {
        if (!HasUsableBounds(bounds))
        {
            return;
        }

        TextRenderer.DrawText(
            graphics,
            message,
            _labelFont,
            bounds,
            ColorPalette.MutedText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
    }

    private static Rectangle CreateRectangle(int x, int y, int width, int height)
    {
        return new Rectangle(x, y, Math.Max(0, width), Math.Max(0, height));
    }

    private static bool HasUsableBounds(Rectangle bounds, int minWidth = 1, int minHeight = 1)
    {
        return bounds.Width >= minWidth && bounds.Height >= minHeight;
    }
}
