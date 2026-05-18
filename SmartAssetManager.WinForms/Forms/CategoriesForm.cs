using System.Data;
using SmartAssetManager.WinForms.Models;
using SmartAssetManager.WinForms.Services;
using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class CategoriesForm : ModuleFormBase
{
    private readonly TextBox _searchTextBox;
    private readonly TextBox _nameTextBox;
    private readonly TextBox _descriptionTextBox;
    private readonly DataGridView _grid;
    private int _selectedCategoryId;

    public CategoriesForm(ServiceRegistry services)
        : base(services, "Categories", "Create and maintain reusable asset classifications for the school inventory.")
    {
        var refreshButton = new Button { Text = "Refresh" };
        UiTheme.ApplySecondaryButton(refreshButton);
        refreshButton.Click += (_, _) => LoadCategories();
        HeaderActions.Controls.Add(refreshButton);

        var workspace = CreateWorkspace(360);
        BodyPanel.Controls.Add(workspace);

        var editorCard = CreateSectionCard(
            "Category Details",
            "Keep names clean and unique so reporting, filters, and asset assignment stay consistent.",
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

        _nameTextBox = new TextBox { PlaceholderText = "Laptop, Projector, Router..." };
        _descriptionTextBox = new TextBox
        {
            Multiline = true,
            Height = 110,
            ScrollBars = ScrollBars.Vertical,
            PlaceholderText = "Describe how this category is used in the school."
        };

        var helperLabel = UiTheme.CreateSmallLabel("Duplicate category names are blocked automatically.");
        helperLabel.Margin = new Padding(0, 0, 0, 12);

        var buttonRow = CreateActionRow();
        var addButton = new Button { Text = "Add" };
        var updateButton = new Button { Text = "Update" };
        var deleteButton = new Button { Text = "Delete" };
        var clearButton = new Button { Text = "Clear" };
        UiTheme.ApplyPrimaryButton(addButton);
        UiTheme.ApplySecondaryButton(updateButton);
        UiTheme.ApplyDangerButton(deleteButton);
        UiTheme.ApplySecondaryButton(clearButton);
        addButton.Click += (_, _) => SaveCategory(false);
        updateButton.Click += (_, _) => SaveCategory(true);
        deleteButton.Click += (_, _) => DeleteCategory();
        clearButton.Click += (_, _) => ClearForm();
        buttonRow.Controls.AddRange(new Control[] { addButton, updateButton, deleteButton, clearButton });

        editorLayout.Controls.Add(helperLabel, 0, 0);
        editorLayout.Controls.Add(UiTheme.CreateFieldPanel("Category Name", _nameTextBox), 0, 1);
        editorLayout.Controls.Add(UiTheme.CreateFieldPanel("Description", _descriptionTextBox, 150), 0, 2);
        editorLayout.Controls.Add(buttonRow, 0, 3);

        var gridCard = CreateSectionCard(
            "Category Register",
            "Search existing category names and descriptions.",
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

        _searchTextBox = new TextBox
        {
            Dock = DockStyle.Top,
            PlaceholderText = "Search categories..."
        };
        UiTheme.ApplyInputStyle(_searchTextBox);
        _searchTextBox.TextChanged += (_, _) => LoadCategories();

        _grid = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.ApplyGridTheme(_grid);
        _grid.SelectionChanged += (_, _) => LoadSelectedCategory();

        gridLayout.Controls.Add(_searchTextBox, 0, 0);
        gridLayout.Controls.Add(_grid, 0, 1);

        LoadCategories();
    }

    private void LoadCategories()
    {
        _grid.DataSource = Services.Categories.GetCategories(_searchTextBox.Text);
    }

    private void LoadSelectedCategory()
    {
        if (_grid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        _selectedCategoryId = Convert.ToInt32(rowView["CategoryId"]);
        _nameTextBox.Text = rowView["Name"].ToString();
        _descriptionTextBox.Text = rowView["Description"].ToString();
    }

    private void SaveCategory(bool isUpdate)
    {
        if (!ValidationHelper.HasValue(_nameTextBox.Text))
        {
            MessageBox.Show("Category name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (isUpdate && _selectedCategoryId == 0)
        {
            MessageBox.Show("Select a category to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var category = new CategoryRecord
            {
                CategoryId = _selectedCategoryId,
                Name = _nameTextBox.Text.Trim(),
                Description = _descriptionTextBox.Text.Trim()
            };

            if (isUpdate)
            {
                Services.Categories.UpdateCategory(category, SessionManager.CurrentUser!.UserId);
            }
            else
            {
                Services.Categories.AddCategory(category, SessionManager.CurrentUser!.UserId);
            }

            LoadCategories();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Category Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteCategory()
    {
        if (_selectedCategoryId == 0)
        {
            MessageBox.Show("Select a category to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Delete this category?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            Services.Categories.DeleteCategory(_selectedCategoryId, SessionManager.CurrentUser!.UserId);
            LoadCategories();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Category Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _selectedCategoryId = 0;
        _nameTextBox.Clear();
        _descriptionTextBox.Clear();
        _grid.ClearSelection();
    }
}
