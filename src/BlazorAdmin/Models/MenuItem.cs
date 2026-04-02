namespace BlazorAdmin.Models;

/// <summary>
/// 菜单项模型
/// </summary>
public class MenuItem
{
    public string Title { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public string? Href { get; set; }
    public List<MenuItem>? Children { get; set; }
    public bool IsExpanded { get; set; }
}
