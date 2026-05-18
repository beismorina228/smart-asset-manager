using System.Data;

namespace SmartAssetManager.WinForms.Utils;

internal static class UiTheme
{
    public static Color SidebarColor => ColorPalette.Sidebar;
    public static Color PrimaryColor => ColorPalette.Primary;
    public static Color BackgroundColor => ColorPalette.Background;
    public static Color CardColor => ColorPalette.Card;
    public static Color AccentColor => ColorPalette.Accent;
    public static Color SuccessColor => ColorPalette.Success;
    public static Color WarningColor => ColorPalette.Warning;
    public static Color DangerColor => ColorPalette.Danger;
    public static Color TextColor => ColorPalette.Text;
    public static Color MutedTextColor => ColorPalette.MutedText;
    public static Color BorderColor => ColorPalette.Border;
    public static Color SidebarHoverColor => ColorPalette.SidebarHover;
    public static Color SidebarActiveColor => ColorPalette.SidebarActive;
    public static Color SecondaryButtonColor => Color.FromArgb(226, 232, 240);

    public static void ApplyModernTheme(Form form)
    {
        form.BackColor = BackgroundColor;
        form.ForeColor = TextColor;
        form.Font = StyleHelpers.CreateFont(10f);
        form.StartPosition = FormStartPosition.CenterScreen;
        form.AutoScaleMode = AutoScaleMode.Dpi;
    }

    public static void ApplyFormStyle(Form form)
    {
        ApplyModernTheme(form);
    }

    public static void ApplyGridTheme(DataGridView grid)
    {
        grid.BackgroundColor = CardColor;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = BorderColor;
        grid.RowHeadersVisible = false;
        grid.EnableHeadersVisualStyles = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AllowUserToOrderColumns = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        grid.ScrollBars = ScrollBars.Both;
        grid.RowTemplate.Height = 40;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 46;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = StyleHelpers.CreateFont(10f, FontStyle.Bold, "Segoe UI Semibold");
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = PrimaryColor;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        grid.DefaultCellStyle.BackColor = CardColor;
        grid.DefaultCellStyle.ForeColor = TextColor;
        grid.DefaultCellStyle.SelectionBackColor = Tint(AccentColor, 0.82);
        grid.DefaultCellStyle.SelectionForeColor = TextColor;
        grid.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
        grid.DefaultCellStyle.Font = StyleHelpers.CreateFont(10f);
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle.NullValue = string.Empty;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Tint(AccentColor, 0.82);
        grid.ReadOnly = true;
        grid.DataBindingComplete -= Grid_DataBindingComplete;
        grid.DataBindingComplete += Grid_DataBindingComplete;
        grid.Resize -= Grid_Resize;
        grid.Resize += Grid_Resize;
    }

    public static void ApplyGridStyle(DataGridView grid)
    {
        ApplyGridTheme(grid);
    }

    public static void ApplyPrimaryButton(Button button)
    {
        StyleHelpers.ApplyButtonBase(button, AccentColor, Color.White, AccentColor, PrimaryColor);
    }

    public static void ApplySecondaryButton(Button button)
    {
        StyleHelpers.ApplyButtonBase(button, SecondaryButtonColor, TextColor, BorderColor, Color.FromArgb(214, 223, 235));
    }

    public static void ApplySuccessButton(Button button)
    {
        StyleHelpers.ApplyButtonBase(button, SuccessColor, Color.White, SuccessColor, Color.FromArgb(22, 163, 74));
    }

    public static void ApplyDangerButton(Button button)
    {
        StyleHelpers.ApplyButtonBase(button, DangerColor, Color.White, DangerColor, Color.FromArgb(220, 38, 38));
    }

    public static void ApplySidebarButton(Button button)
    {
        StyleHelpers.ApplyButtonBase(button, SidebarColor, Color.White, SidebarColor, SidebarHoverColor);
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(18, 0, 18, 0);
    }

    public static void ApplyButtonStyle(Button button, Color? backgroundColor = null, bool secondary = false)
    {
        if (secondary)
        {
            ApplySecondaryButton(button);
            return;
        }

        if (backgroundColor == WarningColor)
        {
            StyleHelpers.ApplyButtonBase(button, WarningColor, Color.White, WarningColor, Color.FromArgb(217, 119, 6));
            return;
        }

        if (backgroundColor == DangerColor)
        {
            ApplyDangerButton(button);
            return;
        }

        if (backgroundColor == SuccessColor)
        {
            ApplySuccessButton(button);
            return;
        }

        if (backgroundColor.HasValue)
        {
            StyleHelpers.ApplyButtonBase(button, backgroundColor.Value, Color.White, backgroundColor.Value, Tint(backgroundColor.Value, 0.08));
            return;
        }

        ApplyPrimaryButton(button);
    }

    public static void ApplyCardStyle(Control control)
    {
        if (control is CardPanel cardPanel)
        {
            cardPanel.BackColor = CardColor;
            cardPanel.BorderColor = BorderColor;
            return;
        }

        control.BackColor = CardColor;
        control.Padding = new Padding(StyleHelpers.CardPadding);
    }

    public static void ApplyDashboardCardStyle(Control control, Color accentColor)
    {
        if (control is CardPanel cardPanel)
        {
            cardPanel.BackColor = Tint(accentColor, 0.9);
            cardPanel.BorderColor = Tint(accentColor, 0.7);
            cardPanel.CornerRadius = 22;
        }

        control.Padding = new Padding(18, 16, 18, 16);
        control.Margin = new Padding(0);
        control.MinimumSize = new Size(control.MinimumSize.Width, 118);
    }

    public static CardPanel CreateSurfacePanel(int padding = 22, Color? accentColor = null)
    {
        return new CardPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(padding),
            AccentColor = accentColor ?? Color.Empty
        };
    }

    public static CardPanel CreateCardPanel(string title = "", string subtitle = "", Color? accentColor = null)
    {
        var card = CreateSurfacePanel(accentColor: accentColor);

        if (string.IsNullOrWhiteSpace(title))
        {
            return card;
        }

        var contentLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        contentLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var header = CreateSectionHeader(title, subtitle);
        var body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0),
            Tag = "CardBody"
        };

        contentLayout.Controls.Add(header, 0, 0);
        contentLayout.Controls.Add(body, 0, 1);
        card.Controls.Add(contentLayout);
        return card;
    }

    public static Panel GetCardBody(CardPanel card)
    {
        if (card.Controls.Count > 0 &&
            card.Controls[0] is TableLayoutPanel layout &&
            layout.Controls.Count > 1 &&
            layout.Controls[1] is Panel body)
        {
            return body;
        }

        return card;
    }

    public static Panel CreateSectionHeader(string title, string subtitle = "")
    {
        var panel = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(0, 0, 0, 12),
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        var titleLabel = CreateSectionLabel(title);
        titleLabel.Margin = new Padding(0, 0, 0, string.IsNullOrWhiteSpace(subtitle) ? 0 : 4);
        layout.Controls.Add(titleLabel, 0, 0);

        if (!string.IsNullOrWhiteSpace(subtitle))
        {
            var subtitleLabel = CreateMutedLabel(subtitle);
            layout.Controls.Add(subtitleLabel, 0, 1);

            void UpdateWrap(object? _, EventArgs __)
            {
                var availableWidth = Math.Max(220, panel.ClientSize.Width - 6);
                subtitleLabel.MaximumSize = new Size(availableWidth, 0);
            }

            panel.SizeChanged += UpdateWrap;
            layout.SizeChanged += UpdateWrap;
            UpdateWrap(null, EventArgs.Empty);
        }

        panel.Controls.Add(layout);
        return panel;
    }

    public static TableLayoutPanel CreateWorkspaceLayout(int leftWidth)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = BackgroundColor,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, leftWidth));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        return layout;
    }

    public static TableLayoutPanel CreateFormGrid(int columns = 2)
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = columns,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        for (var index = 0; index < columns; index++)
        {
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
        }

        return grid;
    }

    public static void AddGridRow(TableLayoutPanel grid, params Control[] controls)
    {
        var rowIndex = grid.RowCount;
        grid.RowCount++;
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        for (var columnIndex = 0; columnIndex < controls.Length; columnIndex++)
        {
            grid.Controls.Add(controls[columnIndex], columnIndex, rowIndex);
        }
    }

    public static FlowLayoutPanel CreateActionRow()
    {
        return new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 8, 0, 0),
            Padding = new Padding(0),
            BackColor = Color.Transparent
        };
    }

    public static Label CreatePageTitle(string text)
    {
        return new Label
        {
            AutoSize = true,
            Text = text,
            UseMnemonic = false,
            Font = StyleHelpers.CreateFont(22f, FontStyle.Bold, "Segoe UI Semibold"),
            ForeColor = TextColor,
            Margin = new Padding(0)
        };
    }

    public static Label CreateSectionLabel(string text)
    {
        return new Label
        {
            AutoSize = true,
            Text = text,
            UseMnemonic = false,
            Font = StyleHelpers.CreateFont(15f, FontStyle.Bold, "Segoe UI Semibold"),
            ForeColor = TextColor,
            Margin = new Padding(0)
        };
    }

    public static Label CreateMutedLabel(string text)
    {
        return new Label
        {
            AutoSize = true,
            Text = text,
            UseMnemonic = false,
            Font = StyleHelpers.CreateFont(10.5f),
            ForeColor = MutedTextColor,
            Margin = new Padding(0)
        };
    }

    public static Label CreateSmallLabel(string text)
    {
        return new Label
        {
            AutoSize = true,
            Text = text,
            UseMnemonic = false,
            Font = StyleHelpers.CreateFont(9f),
            ForeColor = MutedTextColor,
            Margin = new Padding(0)
        };
    }

    public static Label CreateBadge(string text, Color backColor, Color? foreColor = null)
    {
        return StyleHelpers.CreateChipLabel(text, backColor, foreColor ?? Color.White, 14, 7);
    }

    public static Label CreateMetricChip(string text, Color accentColor)
    {
        return StyleHelpers.CreateChipLabel(text, Tint(accentColor, 0.88), TextColor, 14, 7);
    }

    public static Panel CreateFieldPanel(string labelText, Control input, int height = 86, string helperText = "")
    {
        ApplyInputStyle(input);

        var controlHeight = input switch
        {
            TextBox textBox when textBox.Multiline => Math.Max(88, height - 44),
            CheckBox => 28,
            _ => 40
        };

        input.Dock = DockStyle.Fill;
        input.Margin = new Padding(0);
        input.Height = controlHeight;

        var fieldPanel = new Panel
        {
            Height = height,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 14, 14),
            BackColor = Color.Transparent
        };

        var fieldLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = string.IsNullOrWhiteSpace(helperText) ? 2 : 3,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        fieldLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        fieldLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, controlHeight));

        var label = new Label
        {
            AutoSize = true,
            Text = labelText,
            Font = StyleHelpers.CreateFont(9f, FontStyle.Bold, "Segoe UI Semibold"),
            ForeColor = TextColor,
            Margin = new Padding(0, 0, 0, 6)
        };

        fieldLayout.Controls.Add(label, 0, 0);
        fieldLayout.Controls.Add(input, 0, 1);

        if (!string.IsNullOrWhiteSpace(helperText))
        {
            fieldLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var helperLabel = CreateSmallLabel(helperText);
            helperLabel.Margin = new Padding(0, 6, 0, 0);
            fieldLayout.Controls.Add(helperLabel, 0, 2);
        }

        fieldPanel.Controls.Add(fieldLayout);
        return fieldPanel;
    }

    public static void ApplyInputStyle(Control control)
    {
        control.Font = StyleHelpers.CreateFont(10f);
        control.Margin = new Padding(0);

        switch (control)
        {
            case TextBox textBox:
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.BackColor = CardColor;
                textBox.ForeColor = TextColor;
                break;
            case ComboBox comboBox:
                var selectedIndex = comboBox.SelectedIndex;
                var selectedItem = comboBox.SelectedItem;
                var selectedValue = comboBox.SelectedValue;
                var selectedText = comboBox.Text;
                comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox.FlatStyle = FlatStyle.Standard;
                comboBox.BackColor = CardColor;
                comboBox.ForeColor = TextColor;
                comboBox.FormattingEnabled = true;
                comboBox.IntegralHeight = false;
                comboBox.ItemHeight = 24;

                if (comboBox.DataSource is not null && selectedValue is not null && selectedValue is not DataRowView)
                {
                    comboBox.SelectedValue = selectedValue;
                }
                else if (selectedItem is not null && comboBox.Items.Contains(selectedItem))
                {
                    comboBox.SelectedItem = selectedItem;
                }
                else if (selectedIndex >= 0 && selectedIndex < comboBox.Items.Count)
                {
                    comboBox.SelectedIndex = selectedIndex;
                }
                else if (!string.IsNullOrWhiteSpace(selectedText))
                {
                    comboBox.Text = selectedText;
                }

                break;
            case DateTimePicker dateTimePicker:
                dateTimePicker.CalendarMonthBackground = CardColor;
                dateTimePicker.CalendarForeColor = TextColor;
                dateTimePicker.CalendarTitleBackColor = AccentColor;
                dateTimePicker.CalendarTitleForeColor = Color.White;
                break;
            case NumericUpDown numericUpDown:
                numericUpDown.BorderStyle = BorderStyle.FixedSingle;
                numericUpDown.BackColor = CardColor;
                numericUpDown.ForeColor = TextColor;
                break;
            case CheckBox checkBox:
                checkBox.AutoSize = false;
                checkBox.ForeColor = TextColor;
                checkBox.BackColor = Color.Transparent;
                break;
        }
    }

    public static void ApplyStatusColors(DataGridView grid, string statusColumnName)
    {
        if (!grid.Columns.Contains(statusColumnName))
        {
            return;
        }

        foreach (DataGridViewRow row in grid.Rows)
        {
            var status = row.Cells[statusColumnName].Value?.ToString() ?? string.Empty;
            var color = GetStatusColor(status);
            row.Cells[statusColumnName].Style.BackColor = Tint(color, 0.88);
            row.Cells[statusColumnName].Style.ForeColor = color;
            row.Cells[statusColumnName].Style.Font = StyleHelpers.CreateFont(9.5f, FontStyle.Bold, "Segoe UI Semibold");
        }
    }

    public static Color GetStatusColor(string status)
    {
        return status switch
        {
            "Available" => SuccessColor,
            "Borrowed" => WarningColor,
            "In Maintenance" => DangerColor,
            "Damaged" => DangerColor,
            "Open" => DangerColor,
            "In Progress" => WarningColor,
            "Resolved" => SuccessColor,
            "Cancelled" => MutedTextColor,
            "Overdue" => Color.FromArgb(168, 85, 247),
            "Due Today" => WarningColor,
            "Active" => AccentColor,
            "On Time" => AccentColor,
            "Good" => SuccessColor,
            "Needs Service" => DangerColor,
            "Critical" => DangerColor,
            "High" => WarningColor,
            "Medium" => AccentColor,
            "Low" => SuccessColor,
            "Admin" => AccentColor,
            "Staff" => WarningColor,
            "Viewer" => MutedTextColor,
            _ => TextColor
        };
    }

    public static Color Tint(Color source, double amountToWhite)
    {
        return StyleHelpers.Blend(source, Color.White, amountToWhite);
    }

    public static void RoundControl(Control control, int radius)
    {
        StyleHelpers.ApplyRoundedRegion(control, radius);
    }

    private static void Grid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (sender is DataGridView grid)
        {
            OptimizeGridColumns(grid);
        }
    }

    private static void Grid_Resize(object? sender, EventArgs e)
    {
        if (sender is DataGridView grid)
        {
            OptimizeGridColumns(grid);
        }
    }

    private static void OptimizeGridColumns(DataGridView grid)
    {
        if (grid.Columns.Count == 0)
        {
            return;
        }

        var totalWidth = 0;
        DataGridViewColumn? lastVisibleColumn = null;

        foreach (DataGridViewColumn column in grid.Columns)
        {
            if (!column.Visible)
            {
                continue;
            }

            column.MinimumWidth = 90;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            totalWidth += column.Width;
            lastVisibleColumn = column;
        }

        if (lastVisibleColumn is null)
        {
            return;
        }

        if (totalWidth < grid.ClientSize.Width - 24)
        {
            lastVisibleColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
    }
}
