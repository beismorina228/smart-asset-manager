using SmartAssetManager.WinForms.Utils;

namespace SmartAssetManager.WinForms.Forms;

internal sealed class SidebarNavItem : Button
{
    private readonly bool _isDestructive;
    private bool _isActive;

    public SidebarNavItem(string title, bool isDestructive = false)
    {
        Title = title;
        _isDestructive = isDestructive;
        Name = $"Nav{title.Replace(" ", string.Empty)}";
        AccessibleName = title;
        AccessibleRole = AccessibleRole.PushButton;

        AutoSize = false;
        Height = 41;
        Dock = DockStyle.Top;
        Margin = new Padding(0, 0, 0, 4);
        Padding = new Padding(18, 0, 12, 0);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 1;
        FlatAppearance.BorderColor = Color.FromArgb(30, 41, 59);
        FlatAppearance.MouseDownBackColor = UiTheme.SidebarHoverColor;
        FlatAppearance.MouseOverBackColor = UiTheme.SidebarHoverColor;
        UseVisualStyleBackColor = false;
        Cursor = Cursors.Hand;
        Text = title;
        TextAlign = ContentAlignment.MiddleLeft;
        Font = StyleHelpers.CreateFont(9.75f, FontStyle.Bold, "Segoe UI Semibold");
        ForeColor = Color.White;
        BackColor = Color.FromArgb(17, 30, 53);
        AutoEllipsis = true;

        MouseEnter += (_, _) => ApplyState(hovering: true);
        MouseLeave += (_, _) => ApplyState(hovering: false);
        Resize += (_, _) => UiTheme.RoundControl(this, 12);
        ApplyState(hovering: false);
    }

    public string Title { get; }

    public bool IsActive
    {
        get => _isActive;
        set
        {
            _isActive = value;
            ApplyState(hovering: false);
        }
    }

    private void ApplyState(bool hovering)
    {
        if (_isActive)
        {
            BackColor = UiTheme.SidebarActiveColor;
            FlatAppearance.BorderColor = UiTheme.SidebarActiveColor;
            ForeColor = Color.White;
            return;
        }

        if (_isDestructive)
        {
            BackColor = hovering ? Color.FromArgb(127, 29, 29) : Color.FromArgb(69, 10, 10);
            FlatAppearance.BorderColor = hovering ? Color.FromArgb(153, 27, 27) : Color.FromArgb(127, 29, 29);
            ForeColor = Color.FromArgb(254, 226, 226);
            return;
        }

        BackColor = hovering ? UiTheme.SidebarHoverColor : Color.FromArgb(17, 30, 53);
        FlatAppearance.BorderColor = hovering ? Color.FromArgb(51, 65, 85) : Color.FromArgb(30, 41, 59);
        ForeColor = Color.White;
    }
}
