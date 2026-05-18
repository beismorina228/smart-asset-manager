using System.Data;
using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class ReportsForm : ModuleFormBase
{
    private readonly ComboBox _reportTypeComboBox;
    private readonly DataGridView _reportGrid;
    private readonly InsightChartControl _categoryChart;
    private readonly InsightChartControl _statusChart;
    private readonly InsightChartControl _priorityChart;
    private readonly Label _reportDescriptionLabel;
    private readonly Label _datasetStatusLabel;
    private readonly DashboardStatCard _rowsCard;
    private readonly DashboardStatCard _overdueCard;
    private readonly DashboardStatCard _openTicketsCard;
    private readonly DashboardStatCard _costCard;
    private DataTable? _currentReportTable;

    public ReportsForm(ServiceRegistry services)
        : base(services, "Reports", "Create clean report outputs, charts, and CSV evidence for demonstrations or grading.")
    {
        var loadButton = new Button { Text = "Load Report" };
        var exportButton = new Button { Text = "Export CSV" };
        UiTheme.ApplyPrimaryButton(loadButton);
        UiTheme.ApplySecondaryButton(exportButton);
        loadButton.Click += (_, _) => LoadReport();
        exportButton.Click += (_, _) => ExportReport();
        HeaderActions.Controls.Add(exportButton);
        HeaderActions.Controls.Add(loadButton);

        var workspace = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.BackgroundColor,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340f));
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        BodyPanel.Controls.Add(workspace);

        var leftColumn = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTheme.BackgroundColor,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 12, 0)
        };
        leftColumn.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        workspace.Controls.Add(leftColumn, 0, 0);

        var filterCard = CreateSectionCard(
            "Report Filters",
            "Choose a report, review the description, and use the export action for submission-ready evidence.",
            out var filterBody,
            scrollableBody: false);
        filterCard.Height = 274;
        leftColumn.Controls.Add(filterCard, 0, 0);

        var filterLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        filterBody.Controls.Add(filterLayout);

        _reportTypeComboBox = new ComboBox();
        _reportTypeComboBox.Items.AddRange(OptionLists.ReportTypes.Cast<object>().ToArray());
        _reportTypeComboBox.SelectedIndex = 0;

        _reportDescriptionLabel = UiTheme.CreateMutedLabel(string.Empty);
        _reportDescriptionLabel.MaximumSize = new Size(300, 0);
        _reportDescriptionLabel.Margin = new Padding(0, 6, 0, 16);

        var overviewChipFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 4, 0, 4)
        };
        overviewChipFlow.Controls.Add(UiTheme.CreateMetricChip("CSV Export", UiTheme.AccentColor));
        overviewChipFlow.Controls.Add(UiTheme.CreateMetricChip("Native Charts", UiTheme.SuccessColor));
        overviewChipFlow.Controls.Add(UiTheme.CreateMetricChip("Live Data", UiTheme.WarningColor));

        filterLayout.Controls.Add(UiTheme.CreateFieldPanel("Report Type", _reportTypeComboBox), 0, 0);
        filterLayout.Controls.Add(_reportDescriptionLabel, 0, 1);
        filterLayout.Controls.Add(overviewChipFlow, 0, 2);

        var notesCard = CreateSectionCard(
            "Presentation Notes",
            "Use this column to guide a clean classroom demonstration.",
            out var notesBody,
            scrollableBody: false);
        notesCard.Margin = new Padding(0, 16, 0, 0);
        leftColumn.Controls.Add(notesCard, 0, 1);

        var notesLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        notesBody.Controls.Add(notesLayout);
        notesLayout.Controls.Add(CreateWrappedNote("1. Load a report from the selector."), 0, 0);
        notesLayout.Controls.Add(CreateWrappedNote("2. Use the statistic cards to explain summary totals."), 0, 1);
        notesLayout.Controls.Add(CreateWrappedNote("3. Walk through the chart section for visual evidence."), 0, 2);
        notesLayout.Controls.Add(CreateWrappedNote("4. Export the current dataset to CSV."), 0, 3);

        var rightColumn = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTheme.BackgroundColor,
            Margin = new Padding(0),
            Padding = new Padding(12, 0, 0, 0)
        };
        rightColumn.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightColumn.RowStyles.Add(new RowStyle(SizeType.Absolute, 248f));
        rightColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        workspace.Controls.Add(rightColumn, 1, 0);

        var summaryFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 16),
            Padding = new Padding(0)
        };
        rightColumn.Controls.Add(summaryFlow, 0, 0);

        _rowsCard = CreateSummaryCard("RW", "Report Rows", UiTheme.AccentColor);
        _overdueCard = CreateSummaryCard("OD", "Overdue", Color.FromArgb(168, 85, 247));
        _openTicketsCard = CreateSummaryCard("MT", "Open Tickets", UiTheme.WarningColor);
        _costCard = CreateSummaryCard("RC", "Repair Cost", UiTheme.SuccessColor);
        summaryFlow.Controls.AddRange(new Control[] { _rowsCard, _overdueCard, _openTicketsCard, _costCard });

        var chartsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = UiTheme.BackgroundColor,
            Margin = new Padding(0, 0, 0, 16),
            Padding = new Padding(0)
        };
        chartsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
        chartsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
        chartsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
        chartsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        rightColumn.Controls.Add(chartsLayout, 0, 1);

        var categoryChartCard = UiTheme.CreateCardPanel("Assets by Category", "Live category distribution across school inventory.");
        var categoryChartBody = UiTheme.GetCardBody(categoryChartCard);
        _categoryChart = new InsightChartControl
        {
            Dock = DockStyle.Fill,
            MinimumSize = new Size(220, 180),
            ChartStyle = InsightChartStyle.HorizontalBar,
            ShowLegend = false,
            EmptyMessage = "No category data available."
        };
        categoryChartBody.Controls.Add(_categoryChart);

        var statusChartCard = UiTheme.CreateCardPanel("Assets by Status", "Current asset status mix.");
        var statusChartBody = UiTheme.GetCardBody(statusChartCard);
        _statusChart = new InsightChartControl
        {
            Dock = DockStyle.Fill,
            MinimumSize = new Size(160, 150),
            ChartStyle = InsightChartStyle.Doughnut,
            ShowLegend = false,
            EmptyMessage = "No status data available."
        };
        statusChartBody.Controls.Add(_statusChart);

        var priorityChartCard = UiTheme.CreateCardPanel("Maintenance Priority", "Ticket distribution by priority.");
        var priorityChartBody = UiTheme.GetCardBody(priorityChartCard);
        _priorityChart = new InsightChartControl
        {
            Dock = DockStyle.Fill,
            MinimumSize = new Size(160, 150),
            ChartStyle = InsightChartStyle.Doughnut,
            ShowLegend = false,
            EmptyMessage = "No maintenance data available."
        };
        priorityChartBody.Controls.Add(_priorityChart);

        var categoryWrapper = WrapCard(categoryChartCard, new Padding(0, 0, 8, 0));
        var statusWrapper = WrapCard(statusChartCard, new Padding(8, 0, 4, 0));
        var priorityWrapper = WrapCard(priorityChartCard, new Padding(4, 0, 0, 0));

        chartsLayout.Controls.Add(categoryWrapper, 0, 0);
        chartsLayout.Controls.Add(statusWrapper, 1, 0);
        chartsLayout.Controls.Add(priorityWrapper, 2, 0);

        var gridCard = CreateSectionCard(
            "Report Data",
            "Selected report dataset with fully exportable table output.",
            out var gridBody,
            scrollableBody: false);
        rightColumn.Controls.Add(gridCard, 0, 2);

        var gridLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        gridLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        gridBody.Controls.Add(gridLayout);

        _datasetStatusLabel = UiTheme.CreateMutedLabel("Choose a report type and load its data.");
        _datasetStatusLabel.Margin = new Padding(0, 0, 0, 10);
        _datasetStatusLabel.AutoSize = true;

        _reportGrid = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.ApplyGridTheme(_reportGrid);

        gridLayout.Controls.Add(_datasetStatusLabel, 0, 0);
        gridLayout.Controls.Add(_reportGrid, 0, 1);

        LoadReport();
    }

    private static DashboardStatCard CreateSummaryCard(string shortCode, string title, Color color)
    {
        return new DashboardStatCard(shortCode, title, color)
        {
            Size = new Size(186, 108),
            MinimumSize = new Size(180, 100),
            Margin = new Padding(0, 0, 12, 12)
        };
    }

    private static Label CreateWrappedNote(string text)
    {
        var label = UiTheme.CreateSmallLabel(text);
        label.MaximumSize = new Size(260, 0);
        label.Margin = new Padding(0, 0, 0, 8);
        return label;
    }

    private static Control WrapCard(Control control, Padding padding)
    {
        var wrapper = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.BackgroundColor,
            Padding = padding,
            Margin = new Padding(0)
        };
        control.Dock = DockStyle.Fill;
        wrapper.Controls.Add(control);
        return wrapper;
    }

    private void LoadReport()
    {
        try
        {
            var reportType = _reportTypeComboBox.SelectedItem?.ToString() ?? OptionLists.ReportTypes[0];
            _currentReportTable = Services.Reports.GetReport(reportType);
            _reportGrid.DataSource = _currentReportTable;
            UiTheme.ApplyStatusColors(_reportGrid, "Status");
            UiTheme.ApplyStatusColors(_reportGrid, "Priority");
            UiTheme.ApplyStatusColors(_reportGrid, "LoanStatus");
            _reportDescriptionLabel.Text = GetReportDescription(reportType);
            _datasetStatusLabel.Text = $"{reportType} loaded with {_currentReportTable.Rows.Count} row(s).";
            UpdateSummaryCards(_currentReportTable);
            LoadOverviewCharts();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateSummaryCards(DataTable table)
    {
        _rowsCard.SetValue(table.Rows.Count);

        var overdueCount = Services.Reports.GetReport("Overdue loans").Rows.Count;
        _overdueCard.SetValue(overdueCount);

        var maintenanceSummary = Services.Reports.GetReport("Maintenance cost summary");
        if (maintenanceSummary.Rows.Count > 0)
        {
            var summaryRow = maintenanceSummary.Rows[0];
            var openTickets = Convert.ToInt32(summaryRow["ActiveTickets"]);
            var totalRepairCost = Convert.ToDecimal(summaryRow["TotalRepairCost"]);
            _openTicketsCard.SetValue(openTickets);
            _costCard.SetValue(totalRepairCost <= 0 ? "$0" : $"${totalRepairCost:N0}");
        }
        else
        {
            _openTicketsCard.SetValue(0);
            _costCard.SetValue("$0");
        }
    }

    private static string GetReportDescription(string reportType)
    {
        return reportType switch
        {
            "Available assets" => "Shows inventory currently ready for assignment or classroom use.",
            "Borrowed assets" => "Shows assets on loan with borrower names and expected return dates.",
            "Damaged assets" => "Shows assets currently marked as damaged in the inventory register.",
            "Maintenance assets" => "Shows assets with open or in-progress maintenance tickets.",
            "Overdue loans" => "Highlights active loans whose expected return date has already passed.",
            "Assets by category" => "Groups the entire inventory into category counts for visual review.",
            "Maintenance cost summary" => "Summarizes total maintenance ticket volume and repair spend.",
            "Monthly maintenance report" => "Shows ticket activity and repair cost grouped by month.",
            _ => "Operational report output for Smart Asset Manager."
        };
    }

    private void LoadOverviewCharts()
    {
        var categoryTable = Services.Reports.GetReport("Assets by category");
        var categoryPoints = categoryTable.Rows
            .Cast<DataRow>()
            .Select((row, index) => new InsightChartPoint(
                row["Category"].ToString() ?? "Unknown",
                Convert.ToDecimal(row["AssetCount"]),
                index % 2 == 0 ? UiTheme.AccentColor : Color.FromArgb(14, 165, 233)))
            .ToArray();
        _categoryChart.SetData(categoryPoints);

        var statusTable = Services.Reports.GetAssetsByStatusSummary();
        var statusPoints = statusTable.Rows
            .Cast<DataRow>()
            .Select(row => new InsightChartPoint(
                row["Status"].ToString() ?? "Unknown",
                Convert.ToDecimal(row["AssetCount"]),
                UiTheme.GetStatusColor(row["Status"].ToString() ?? string.Empty)))
            .ToArray();
        _statusChart.SetData(statusPoints);

        var priorityTable = Services.Reports.GetMaintenancePrioritySummary();
        var priorityPoints = priorityTable.Rows
            .Cast<DataRow>()
            .Select(row => new InsightChartPoint(
                row["Priority"].ToString() ?? "Unknown",
                Convert.ToDecimal(row["TicketCount"]),
                UiTheme.GetStatusColor(row["Priority"].ToString() ?? string.Empty)))
            .ToArray();
        _priorityChart.SetData(priorityPoints);
    }

    private void ExportReport()
    {
        if (_currentReportTable is null)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = $"SmartAssetManager_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            CsvExporter.ExportDataTable(_currentReportTable, dialog.FileName);
            MessageBox.Show("Report exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
