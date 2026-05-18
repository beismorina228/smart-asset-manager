using System.Data;
using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal abstract class ModuleFormBase : Form
{
    protected ModuleFormBase(ServiceRegistry services, string title, string subtitle)
    {
        Services = services;
        TopLevel = false;
        FormBorderStyle = FormBorderStyle.None;
        Dock = DockStyle.Fill;
        Padding = new Padding(0);
        UiTheme.ApplyModernTheme(this);

        RootLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0),
            BackColor = UiTheme.BackgroundColor
        };
        RootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        RootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        Controls.Add(RootLayout);

        var headerCard = new CardPanel
        {
            Dock = DockStyle.Top,
            Height = 116,
            Margin = new Padding(0, 0, 0, 16),
            Padding = new Padding(24, 18, 24, 16),
            CornerRadius = 24
        };

        var headerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            BackColor = Color.Transparent
        };
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var titleLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        titleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        titleLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var titleLabel = UiTheme.CreatePageTitle(title);
        var subtitleLabel = UiTheme.CreateMutedLabel(subtitle);
        subtitleLabel.AutoSize = true;
        subtitleLabel.MaximumSize = new Size(860, 0);

        titleLayout.Controls.Add(titleLabel, 0, 0);
        titleLayout.Controls.Add(subtitleLabel, 0, 1);

        HeaderActions = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Dock = DockStyle.Right,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 14, 0, 0)
        };

        headerLayout.Controls.Add(titleLayout, 0, 0);
        headerLayout.Controls.Add(HeaderActions, 1, 0);
        headerCard.Controls.Add(headerLayout);

        BodyPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.BackgroundColor,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };

        RootLayout.Controls.Add(headerCard, 0, 0);
        RootLayout.Controls.Add(BodyPanel, 0, 1);
    }

    protected ServiceRegistry Services { get; }
    protected TableLayoutPanel RootLayout { get; }
    protected FlowLayoutPanel HeaderActions { get; }
    protected Panel BodyPanel { get; }

    protected TableLayoutPanel CreateWorkspace(int leftWidth)
    {
        return UiTheme.CreateWorkspaceLayout(leftWidth);
    }

    protected CardPanel CreateSectionCard(string title, string subtitle, out Panel contentHost, bool scrollableBody = true, Color? accentColor = null)
    {
        var card = UiTheme.CreateCardPanel(title, subtitle, accentColor);
        contentHost = UiTheme.GetCardBody(card);
        contentHost.AutoScroll = scrollableBody;
        contentHost.Padding = new Padding(0);
        contentHost.BackColor = Color.Transparent;
        return card;
    }

    protected TableLayoutPanel CreateFormGrid(int columns = 2)
    {
        return UiTheme.CreateFormGrid(columns);
    }

    protected FlowLayoutPanel CreateActionRow()
    {
        return UiTheme.CreateActionRow();
    }

    protected static int GetSelectedInt(ComboBox combo)
    {
        if (combo.SelectedValue is null or DBNull)
        {
            return 0;
        }

        if (combo.SelectedValue is DataRowView)
        {
            return 0;
        }

        return Convert.ToInt32(combo.SelectedValue);
    }
}
