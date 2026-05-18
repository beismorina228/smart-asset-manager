using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class DashboardStatCard : CardPanel
{
    private readonly Color _accentColor;
    private readonly Label _valueLabel;

    public DashboardStatCard(string shortCode, string title, Color accentColor)
    {
        _accentColor = accentColor;
        UiTheme.ApplyDashboardCardStyle(this, accentColor);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var titleLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            Text = title,
            AutoEllipsis = true,
            Font = StyleHelpers.CreateFont(9.5f, FontStyle.Bold, "Segoe UI Semibold"),
            ForeColor = UiTheme.TextColor,
            Margin = new Padding(0),
            TextAlign = ContentAlignment.MiddleLeft
        };

        _valueLabel = new Label
        {
            Dock = DockStyle.Fill,
            Text = "0",
            Font = StyleHelpers.CreateFont(26f, FontStyle.Bold, "Segoe UI Semibold"),
            ForeColor = Color.FromArgb(15, 23, 42),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 4, 0, 0)
        };

        var badge = new Label
        {
            AutoSize = false,
            Size = new Size(36, 26),
            Text = shortCode,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = StyleHelpers.CreateFont(8.5f, FontStyle.Bold, "Segoe UI Semibold"),
            BackColor = Color.White,
            ForeColor = accentColor,
            Margin = new Padding(0)
        };
        badge.Resize += (_, _) => UiTheme.RoundControl(badge, 10);

        var accentLine = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 4,
            BackColor = _accentColor,
            Margin = new Padding(0)
        };
        accentLine.Resize += (_, _) => UiTheme.RoundControl(accentLine, 2);

        layout.Controls.Add(titleLabel, 0, 0);
        layout.Controls.Add(badge, 1, 0);
        layout.Controls.Add(_valueLabel, 0, 1);
        layout.SetColumnSpan(_valueLabel, 2);

        Controls.Add(accentLine);
        Controls.Add(layout);
    }

    public void SetValue(int value)
    {
        SetValue(value.ToString());
    }

    public void SetValue(string value)
    {
        _valueLabel.Text = value;
    }
}
