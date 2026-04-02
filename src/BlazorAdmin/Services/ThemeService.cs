namespace BlazorAdmin.Services;

/// <summary>
/// 主题服务
/// </summary>
public class ThemeService
{
    private bool _isDarkMode;

    public event Action? OnChange;

    public bool IsDarkMode
    {
        get => _isDarkMode;
        set
        {
            if (_isDarkMode != value)
            {
                _isDarkMode = value;
                OnChange?.Invoke();
            }
        }
    }

    public void ToggleTheme()
    {
        IsDarkMode = !IsDarkMode;
    }

    public void SetTheme(bool isDark)
    {
        IsDarkMode = isDark;
    }
}
