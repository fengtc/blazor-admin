using BlazorAdmin.Models;

namespace BlazorAdmin.Services;

/// <summary>
/// 用户服务接口
/// </summary>
public interface IUserService
{
    Task<List<User>> GetUsersAsync(string? search = null, int page = 1, int pageSize = 10);
    Task<int> GetTotalCountAsync(string? search = null);
    Task<User?> GetUserByIdAsync(int id);
}

/// <summary>
/// 用户服务实现
/// </summary>
public class UserService : IUserService
{
    private readonly ILogger<UserService> _logger;

    // 模拟用户数据
    private static readonly List<User> _mockUsers = new()
    {
        new User { Id = 1, Username = "admin", Email = "admin@example.com", DisplayName = "管理员", Role = "Admin", Status = UserStatus.Active, CreatedAt = DateTime.Now.AddDays(-100), LastLoginAt = DateTime.Now.AddHours(-1) },
        new User { Id = 2, Username = "zhangsan", Email = "zhangsan@example.com", DisplayName = "张三", Role = "User", Status = UserStatus.Active, CreatedAt = DateTime.Now.AddDays(-50), LastLoginAt = DateTime.Now.AddHours(-5) },
        new User { Id = 3, Username = "lisi", Email = "lisi@example.com", DisplayName = "李四", Role = "User", Status = UserStatus.Active, CreatedAt = DateTime.Now.AddDays(-30), LastLoginAt = DateTime.Now.AddDays(-1) },
        new User { Id = 4, Username = "wangwu", Email = "wangwu@example.com", DisplayName = "王五", Role = "User", Status = UserStatus.Inactive, CreatedAt = DateTime.Now.AddDays(-20) },
        new User { Id = 5, Username = "zhaoliu", Email = "zhaoliu@example.com", DisplayName = "赵六", Role = "Manager", Status = UserStatus.Active, CreatedAt = DateTime.Now.AddDays(-15), LastLoginAt = DateTime.Now.AddHours(-12) },
        new User { Id = 6, Username = "sunqi", Email = "sunqi@example.com", DisplayName = "孙七", Role = "User", Status = UserStatus.Locked, CreatedAt = DateTime.Now.AddDays(-10) },
        new User { Id = 7, Username = "zhouba", Email = "zhouba@example.com", DisplayName = "周八", Role = "User", Status = UserStatus.Active, CreatedAt = DateTime.Now.AddDays(-5), LastLoginAt = DateTime.Now.AddHours(-2) },
        new User { Id = 8, Username = "wujiu", Email = "wujiu@example.com", DisplayName = "吴九", Role = "User", Status = UserStatus.Active, CreatedAt = DateTime.Now.AddDays(-3) },
        new User { Id = 9, Username = "zhengshi", Email = "zhengshi@example.com", DisplayName = "郑十", Role = "User", Status = UserStatus.Active, CreatedAt = DateTime.Now.AddDays(-2), LastLoginAt = DateTime.Now.AddMinutes(-30) },
        new User { Id = 10, Username = "test", Email = "test@example.com", DisplayName = "测试用户", Role = "User", Status = UserStatus.Active, CreatedAt = DateTime.Now.AddDays(-1) }
    };

    public UserService(ILogger<UserService> logger)
    {
        _logger = logger;
    }

    public Task<List<User>> GetUsersAsync(string? search = null, int page = 1, int pageSize = 10)
    {
        _logger.LogInformation("获取用户列表: 搜索={Search}, 页码={Page}, 每页={PageSize}", search, page, pageSize);

        var query = _mockUsers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(u => 
                u.Username.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (u.DisplayName != null && u.DisplayName.Contains(search, StringComparison.OrdinalIgnoreCase)));
        }

        var result = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<int> GetTotalCountAsync(string? search = null)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return Task.FromResult(_mockUsers.Count);
        }

        var count = _mockUsers.Count(u =>
            u.Username.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            u.Email.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            (u.DisplayName != null && u.DisplayName.Contains(search, StringComparison.OrdinalIgnoreCase)));

        return Task.FromResult(count);
    }

    public Task<User?> GetUserByIdAsync(int id)
    {
        var user = _mockUsers.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user);
    }
}
