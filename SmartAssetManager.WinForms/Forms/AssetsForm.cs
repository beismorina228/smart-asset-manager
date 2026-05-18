using System.Data;
using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class AssetsForm : ModuleFormBase
{
    private readonly TextBox _searchTextBox;
    private readonly ComboBox _categoryFilterComboBox;
    private readonly ComboBox _statusFilterComboBox;
    private readonly DataGridView _grid;
    private readonly TextBox _assetNameTextBox;
    private readonly ComboBox _categoryComboBox;
    private readonly TextBox _serialNumberTextBox;
    private readonly TextBox _barcodeTextBox;
    private readonly TextBox _brandTextBox;
    private readonly TextBox _modelTextBox;
    private readonly DateTimePicker _purchaseDatePicker;
    private readonly NumericUpDown _purchasePriceNumeric;
    private readonly TextBox _locationTextBox;
    private readonly ComboBox _statusComboBox;
    private readonly TextBox _notesTextBox;
    private int _selectedAssetId;
    private bool _assetFiltersReady;

    public AssetsForm(ServiceRegistry services)
        : base(services, "Assets", "Track inventory details, asset status, and searchable school equipment records.")
    {
        var refreshButton = new Button { Text = "Refresh" };
        UiTheme.ApplySecondaryButton(refreshButton);
        refreshButton.Click += (_, _) => LoadAssets();
        HeaderActions.Controls.Add(refreshButton);

        var workspace = CreateWorkspace(440);
        BodyPanel.Controls.Add(workspace);

        var editorCard = CreateSectionCard(
            "Asset Details",
            "Capture complete purchasing, identification, and status information for every school asset.",
            out var editorBody);
        workspace.Controls.Add(editorCard, 0, 0);

        var editorScroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.Transparent
        };
        editorBody.Controls.Add(editorScroll);

        var editorLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        editorScroll.Controls.Add(editorLayout);

        var helperLabel = UiTheme.CreateSmallLabel("Asset name and serial number are required. Duplicate serial numbers and future purchase dates are blocked.");
        helperLabel.Margin = new Padding(0, 0, 0, 12);

        _assetNameTextBox = new TextBox { PlaceholderText = "Dell Latitude 5420" };
        _categoryComboBox = new ComboBox();
        _serialNumberTextBox = new TextBox { PlaceholderText = "SAM-LAP-001" };
        _barcodeTextBox = new TextBox { PlaceholderText = "Optional barcode or QR value" };
        _brandTextBox = new TextBox { PlaceholderText = "Brand" };
        _modelTextBox = new TextBox { PlaceholderText = "Model" };
        _purchaseDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, MaxDate = DateTime.Today };
        _purchasePriceNumeric = new NumericUpDown { DecimalPlaces = 2, Maximum = 500000, Minimum = 0, Increment = 50, ThousandsSeparator = true };
        _locationTextBox = new TextBox { PlaceholderText = "ICT Lab, Library, Office..." };
        _statusComboBox = new ComboBox();
        _statusComboBox.Items.AddRange(OptionLists.AssetStatuses.Cast<object>().ToArray());
        _statusComboBox.SelectedIndex = 0;
        _notesTextBox = new TextBox
        {
            Multiline = true,
            Height = 120,
            ScrollBars = ScrollBars.Vertical,
            PlaceholderText = "Operational notes, kit contents, or service remarks..."
        };

        var fieldsGrid = CreateFormGrid(2);
        AddFullWidthField(fieldsGrid, helperLabel, 0);
        AddFieldRow(fieldsGrid, 1,
            UiTheme.CreateFieldPanel("Asset Name", _assetNameTextBox),
            UiTheme.CreateFieldPanel("Category", _categoryComboBox));
        AddFieldRow(fieldsGrid, 2,
            UiTheme.CreateFieldPanel("Serial Number", _serialNumberTextBox),
            UiTheme.CreateFieldPanel("Barcode / QR Value", _barcodeTextBox));
        AddFieldRow(fieldsGrid, 3,
            UiTheme.CreateFieldPanel("Brand", _brandTextBox),
            UiTheme.CreateFieldPanel("Model", _modelTextBox));
        AddFieldRow(fieldsGrid, 4,
            UiTheme.CreateFieldPanel("Purchase Date", _purchaseDatePicker),
            UiTheme.CreateFieldPanel("Purchase Price", _purchasePriceNumeric));
        AddFieldRow(fieldsGrid, 5,
            UiTheme.CreateFieldPanel("Location", _locationTextBox),
            UiTheme.CreateFieldPanel("Status", _statusComboBox));
        AddFullWidthField(fieldsGrid, UiTheme.CreateFieldPanel("Notes", _notesTextBox, 166), 6);

        var buttonRow = CreateActionRow();
        var addButton = new Button { Text = "Add" };
        var updateButton = new Button { Text = "Update" };
        var deleteButton = new Button { Text = "Delete" };
        var clearButton = new Button { Text = "Clear" };
        UiTheme.ApplyPrimaryButton(addButton);
        UiTheme.ApplySecondaryButton(updateButton);
        UiTheme.ApplyDangerButton(deleteButton);
        UiTheme.ApplySecondaryButton(clearButton);
        addButton.Click += (_, _) => SaveAsset(false);
        updateButton.Click += (_, _) => SaveAsset(true);
        deleteButton.Click += (_, _) => DeleteAsset();
        clearButton.Click += (_, _) => ClearForm();
        buttonRow.Controls.AddRange(new Control[] { addButton, updateButton, deleteButton, clearButton });

        editorLayout.Controls.Add(fieldsGrid, 0, 0);
        editorLayout.Controls.Add(buttonRow, 0, 1);

        var gridCard = CreateSectionCard(
            "Asset Inventory",
            "Search by asset, serial number, location, category, or status.",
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
            ColumnCount = 3,
            Height = 44,
            BackColor = Color.Transparent
        };
        filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

        _searchTextBox = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Search by asset, serial, brand, model, or location..." };
        UiTheme.ApplyInputStyle(_searchTextBox);
        _searchTextBox.TextChanged += (_, _) => LoadAssets();

        _categoryFilterComboBox = new ComboBox { Dock = DockStyle.Fill };
        _statusFilterComboBox = new ComboBox { Dock = DockStyle.Fill };
        UiTheme.ApplyInputStyle(_categoryFilterComboBox);
        UiTheme.ApplyInputStyle(_statusFilterComboBox);
        _categoryFilterComboBox.SelectedIndexChanged += (_, _) => HandleAssetFiltersChanged();
        _statusFilterComboBox.SelectedIndexChanged += (_, _) => HandleAssetFiltersChanged();

        filterRow.Controls.Add(_searchTextBox, 0, 0);
        filterRow.Controls.Add(_categoryFilterComboBox, 1, 0);
        filterRow.Controls.Add(_statusFilterComboBox, 2, 0);

        _grid = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.ApplyGridTheme(_grid);
        _grid.SelectionChanged += (_, _) => LoadSelectedAsset();

        gridLayout.Controls.Add(filterRow, 0, 0);
        gridLayout.Controls.Add(_grid, 0, 1);

        LoadCategoryLookups();
        LoadAssets();
    }

    private void LoadCategoryLookups()
    {
        _assetFiltersReady = false;
        var categoryTable = Services.Categories.GetCategoryLookup();
        _categoryComboBox.DisplayMember = "Name";
        _categoryComboBox.ValueMember = "Id";
        _categoryComboBox.DataSource = categoryTable;

        var filterTable = categoryTable.Copy();
        var allRow = filterTable.NewRow();
        allRow["Id"] = 0;
        allRow["Name"] = "All Categories";
        filterTable.Rows.InsertAt(allRow, 0);
        _categoryFilterComboBox.DisplayMember = "Name";
        _categoryFilterComboBox.ValueMember = "Id";
        _categoryFilterComboBox.DataSource = filterTable;
        _categoryFilterComboBox.SelectedIndex = 0;

        _statusFilterComboBox.Items.Clear();
        _statusFilterComboBox.Items.Add("All Statuses");
        _statusFilterComboBox.Items.AddRange(OptionLists.AssetStatuses.Cast<object>().ToArray());
        _statusFilterComboBox.SelectedIndex = 0;
        _assetFiltersReady = true;
    }

    private void HandleAssetFiltersChanged()
    {
        if (!_assetFiltersReady)
        {
            return;
        }

        if (_categoryFilterComboBox.SelectedValue is DataRowView)
        {
            return;
        }

        LoadAssets();
    }

    private void LoadAssets()
    {
        var categoryId = GetSelectedInt(_categoryFilterComboBox);
        var status = _statusFilterComboBox.SelectedIndex <= 0 ? string.Empty : _statusFilterComboBox.SelectedItem?.ToString() ?? string.Empty;
        _grid.DataSource = Services.Assets.GetAssets(_searchTextBox.Text, categoryId == 0 ? null : categoryId, status);
        UiTheme.ApplyStatusColors(_grid, "Status");
    }

    private void LoadSelectedAsset()
    {
        if (_grid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        _selectedAssetId = Convert.ToInt32(rowView["AssetId"]);
        _assetNameTextBox.Text = rowView["AssetName"].ToString();
        _categoryComboBox.Text = rowView["Category"].ToString();
        _serialNumberTextBox.Text = rowView["SerialNumber"].ToString();
        _barcodeTextBox.Text = rowView["BarcodeValue"].ToString();
        _brandTextBox.Text = rowView["Brand"].ToString();
        _modelTextBox.Text = rowView["Model"].ToString();
        _purchaseDatePicker.Value = Convert.ToDateTime(rowView["PurchaseDate"]);
        _purchasePriceNumeric.Value = Convert.ToDecimal(rowView["PurchasePrice"]);
        _locationTextBox.Text = rowView["Location"].ToString();
        _statusComboBox.SelectedItem = rowView["Status"].ToString();
        _notesTextBox.Text = rowView["Notes"].ToString();
    }

    private void SaveAsset(bool isUpdate)
    {
        if (!ValidationHelper.HasValue(_assetNameTextBox.Text))
        {
            MessageBox.Show("Asset name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidationHelper.HasValue(_serialNumberTextBox.Text))
        {
            MessageBox.Show("Serial number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidationHelper.IsPositiveDecimal(_purchasePriceNumeric.Value))
        {
            MessageBox.Show("Purchase price must be positive.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_purchaseDatePicker.Value.Date > DateTime.Today)
        {
            MessageBox.Show("Purchase date cannot be in the future.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (isUpdate && _selectedAssetId == 0)
        {
            MessageBox.Show("Select an asset to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var categoryId = GetSelectedInt(_categoryComboBox);
            if (categoryId == 0)
            {
                MessageBox.Show("Select a valid category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var asset = new AssetRecord
            {
                AssetId = _selectedAssetId,
                AssetName = _assetNameTextBox.Text.Trim(),
                CategoryId = categoryId,
                SerialNumber = _serialNumberTextBox.Text.Trim(),
                BarcodeValue = string.IsNullOrWhiteSpace(_barcodeTextBox.Text) ? _serialNumberTextBox.Text.Trim() : _barcodeTextBox.Text.Trim(),
                Brand = _brandTextBox.Text.Trim(),
                Model = _modelTextBox.Text.Trim(),
                PurchaseDate = _purchaseDatePicker.Value.Date,
                PurchasePrice = _purchasePriceNumeric.Value,
                Location = _locationTextBox.Text.Trim(),
                Status = _statusComboBox.SelectedItem?.ToString() ?? "Available",
                Notes = _notesTextBox.Text.Trim()
            };

            if (isUpdate)
            {
                Services.Assets.UpdateAsset(asset, SessionManager.CurrentUser!.UserId);
            }
            else
            {
                Services.Assets.AddAsset(asset, SessionManager.CurrentUser!.UserId);
            }

            LoadAssets();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Asset Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteAsset()
    {
        if (_selectedAssetId == 0)
        {
            MessageBox.Show("Select an asset to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Delete this asset?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Services.Assets.DeleteAsset(_selectedAssetId, SessionManager.CurrentUser!.UserId);
            LoadAssets();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Asset Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _selectedAssetId = 0;
        _assetNameTextBox.Clear();
        _categoryComboBox.SelectedIndex = _categoryComboBox.Items.Count > 0 ? 0 : -1;
        _serialNumberTextBox.Clear();
        _barcodeTextBox.Clear();
        _brandTextBox.Clear();
        _modelTextBox.Clear();
        _purchaseDatePicker.Value = DateTime.Today;
        _purchasePriceNumeric.Value = 0;
        _locationTextBox.Clear();
        _statusComboBox.SelectedIndex = 0;
        _notesTextBox.Clear();
        _grid.ClearSelection();
    }

    private static void AddFieldRow(TableLayoutPanel grid, int row, Control first, Control second)
    {
        while (grid.RowCount <= row)
        {
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowCount++;
        }

        grid.Controls.Add(first, 0, row);
        grid.Controls.Add(second, 1, row);
    }

    private static void AddFullWidthField(TableLayoutPanel grid, Control control, int row)
    {
        while (grid.RowCount <= row)
        {
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.RowCount++;
        }

        grid.Controls.Add(control, 0, row);
        grid.SetColumnSpan(control, 2);
    }
}
