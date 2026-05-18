using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class LoansForm : ModuleFormBase
{
    private readonly ComboBox _assetComboBox;
    private readonly ComboBox _borrowerComboBox;
    private readonly DateTimePicker _loanDatePicker;
    private readonly DateTimePicker _expectedReturnDatePicker;
    private readonly ComboBox _viewModeComboBox;
    private readonly DataGridView _grid;

    public LoansForm(ServiceRegistry services)
        : base(services, "Loans", "Issue available assets and review loan activity with clean operational visibility.")
    {
        var refreshButton = new Button { Text = "Refresh" };
        UiTheme.ApplySecondaryButton(refreshButton);
        refreshButton.Click += (_, _) => RefreshLookupsAndGrid();
        HeaderActions.Controls.Add(refreshButton);

        var workspace = CreateWorkspace(400);
        BodyPanel.Controls.Add(workspace);

        var issueCard = CreateSectionCard(
            "Issue Asset",
            "Only assets with status Available can be issued to a borrower.",
            out var issueBody);
        workspace.Controls.Add(issueCard, 0, 0);

        var issueLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        issueBody.Controls.Add(issueLayout);

        var issuedByLabel = UiTheme.CreateSmallLabel($"Issued by: {SessionManager.CurrentUser?.FullName}");
        issuedByLabel.Margin = new Padding(0, 0, 0, 12);

        _assetComboBox = new ComboBox();
        _borrowerComboBox = new ComboBox();
        _loanDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
        _expectedReturnDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(7) };

        issueLayout.Controls.Add(issuedByLabel, 0, 0);
        issueLayout.Controls.Add(UiTheme.CreateFieldPanel("Available Asset", _assetComboBox), 0, 1);
        issueLayout.Controls.Add(UiTheme.CreateFieldPanel("Borrower", _borrowerComboBox), 0, 2);
        issueLayout.Controls.Add(UiTheme.CreateFieldPanel("Loan Date", _loanDatePicker), 0, 3);
        issueLayout.Controls.Add(UiTheme.CreateFieldPanel("Expected Return Date", _expectedReturnDatePicker), 0, 4);

        var buttonRow = CreateActionRow();
        var issueButton = new Button { Text = "Issue Loan" };
        var clearButton = new Button { Text = "Clear" };
        var reloadButton = new Button { Text = "Reload Data" };
        UiTheme.ApplyPrimaryButton(issueButton);
        UiTheme.ApplySecondaryButton(clearButton);
        UiTheme.ApplySecondaryButton(reloadButton);
        issueButton.Click += (_, _) => IssueLoan();
        clearButton.Click += (_, _) => ClearForm();
        reloadButton.Click += (_, _) => RefreshLookupsAndGrid();
        buttonRow.Controls.AddRange(new Control[] { issueButton, clearButton, reloadButton });
        issueLayout.Controls.Add(buttonRow, 0, 5);

        var gridCard = CreateSectionCard(
            "Loan Activity",
            "Switch between active, returned, and full loan history views.",
            out var gridBody,
            scrollableBody: false);
        workspace.Controls.Add(gridCard, 1, 0);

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

        var filterRow = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            Height = 44,
            BackColor = Color.Transparent
        };
        filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72f));
        filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28f));

        var helperLabel = UiTheme.CreateMutedLabel("Highlighting is applied automatically to overdue active loans.");
        helperLabel.Dock = DockStyle.Fill;

        _viewModeComboBox = new ComboBox { Dock = DockStyle.Fill };
        _viewModeComboBox.Items.AddRange(new object[] { "Active", "Returned", "All" });
        _viewModeComboBox.SelectedIndex = 0;
        UiTheme.ApplyInputStyle(_viewModeComboBox);
        _viewModeComboBox.SelectedIndexChanged += (_, _) => LoadLoans();

        filterRow.Controls.Add(helperLabel, 0, 0);
        filterRow.Controls.Add(_viewModeComboBox, 1, 0);

        _grid = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.ApplyGridTheme(_grid);

        gridLayout.Controls.Add(filterRow, 0, 0);
        gridLayout.Controls.Add(_grid, 0, 1);

        RefreshLookupsAndGrid();
    }

    private void RefreshLookupsAndGrid()
    {
        _assetComboBox.DisplayMember = "Name";
        _assetComboBox.ValueMember = "Id";
        _assetComboBox.DataSource = Services.Assets.GetAssetLookup("Available");

        _borrowerComboBox.DisplayMember = "Name";
        _borrowerComboBox.ValueMember = "Id";
        _borrowerComboBox.DataSource = Services.Borrowers.GetBorrowerLookup();

        LoadLoans();
    }

    private void LoadLoans()
    {
        var viewMode = _viewModeComboBox.SelectedItem?.ToString() ?? "Active";
        _grid.DataSource = Services.Loans.GetLoans(viewMode);
        if (_grid.Columns.Contains("DaysOverdue"))
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (Convert.ToInt32(row.Cells["DaysOverdue"].Value ?? 0) > 0)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 247);
                }
            }
        }
    }

    private void IssueLoan()
    {
        var assetId = GetSelectedInt(_assetComboBox);
        if (assetId == 0)
        {
            MessageBox.Show("No available assets are ready to loan.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var borrowerId = GetSelectedInt(_borrowerComboBox);
        if (borrowerId == 0)
        {
            MessageBox.Show("Select a valid borrower before issuing a loan.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_expectedReturnDatePicker.Value.Date < _loanDatePicker.Value.Date)
        {
            MessageBox.Show("Expected return date cannot be before the loan date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var loan = new LoanRecord
            {
                AssetId = assetId,
                BorrowerId = borrowerId,
                IssuedByUserId = SessionManager.CurrentUser!.UserId,
                LoanDate = _loanDatePicker.Value.Date,
                ExpectedReturnDate = _expectedReturnDatePicker.Value.Date
            };

            Services.Loans.IssueLoan(loan, SessionManager.CurrentUser!.UserId);
            MessageBox.Show("Loan issued successfully.", "Loan Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshLookupsAndGrid();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Loan Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _loanDatePicker.Value = DateTime.Today;
        _expectedReturnDatePicker.Value = DateTime.Today.AddDays(7);
        if (_assetComboBox.Items.Count > 0)
        {
            _assetComboBox.SelectedIndex = 0;
        }

        if (_borrowerComboBox.Items.Count > 0)
        {
            _borrowerComboBox.SelectedIndex = 0;
        }
    }
}
