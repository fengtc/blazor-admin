using BlazorAdmin.Models;

namespace BlazorAdmin.Services;

/// <summary>
/// 认证服务接口
/// </summary>
public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task LogoutAsync();
    Task<bool> IsAuthenticatedAsync();
    Task<User?> GetCurrentUserAsync();
}

/// <summary>
/// 认证服务实现（模拟认证）
/// </summary>
public class AuthService : IAuthService
{
    private readonly ILogger<AuthService> _logger;
    private User? _currentUser;

    // 模拟用户数据
    private static readonly List<User> _mockUsers = new()
    {
        new User { Id = 1, Username = "admin", Email = "admin@example.com", DisplayName = "管理员", Role = "Admin" },
        new User { Id = 2, Username = "user", Email = "user@example.com", DisplayName = "普通用户", Role = "User" }
    };

    public AuthService(ILogger<AuthService> logger)
    {
        _logger = logger;
    }

    public Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        _logger.LogInformation("用户登录尝试: {Username}", request.Username);

        // 模拟认证：任何非空用户名密码都可以登录
        // 实际项目中应使用 Identity 或其他认证方式
        var user = _mockUsers.FirstOrDefault(u => u.Username == request.Username);
        
        if (user == null)
        {
            // 创建临时用户
            user = new User
            {
                Id = new Random().Next(100, 1000),
                Username = request.Username,
                Email = $"{request.Username}@example.com",
                DisplayName = request.Username,
                Role = "User",
                CreatedAt = DateTime.Now
            };
        }

        user.LastLoginAt = DateTime.Now;
        _currentUser = user;

        _logger.LogInformation("用户登录成功: {Username}", request.Username);

        return Task.FromResult(new LoginResponse
        {
            Success = true,
            Message = "登录成功",
            User = user
        });
    }

    public Task LogoutAsync()
    {
        if (_currentUser != null)
        {
            _logger.LogInformation("用户登出: {Username}", _currentUser.Username);
        }
        _currentUser = null;
        return Task.CompletedTask;
    }

    public Task<bool> IsAuthenticatedAsync()
    {
        return Task.FromResult(_currentUser != null);
    }

    public Task<User?> GetCurrentUserAsync()
    {
        return Task.FromResult(_currentUser);
    }
}
