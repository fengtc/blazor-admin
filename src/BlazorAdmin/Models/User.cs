using System.ComponentModel.DataAnnotations;

namespace BlazorAdmin.Models;

/// <summary>
/// 用户模型
/// </summary>
public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "用户名不能为空")]
    [StringLength(50, ErrorMessage = "用户名长度不能超过50个字符")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "邮箱不能为空")]
    [EmailAddress(ErrorMessage = "邮箱格式不正确")]
    public string Email { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "姓名长度不能超过100个字符")]
    public string? DisplayName { get; set; }

    public string? Avatar { get; set; }

    public UserStatus Status { get; set; } = UserStatus.Active;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? LastLoginAt { get; set; }

    public string? Role { get; set; } = "User";
}

/// <summary>
/// 用户状态
/// </summary>
public enum UserStatus
{
    Active = 1,
    Inactive = 0,
    Locked = -1
}
