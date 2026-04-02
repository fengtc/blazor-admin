# Blazor Admin

基于 Blazor Server 的现代化管理后台系统，使用 MudBlazor UI 组件库构建。

## 功能特性

- ✅ **响应式布局** - 支持桌面、平板、移动端
- ✅ **暗色/亮色主题切换** - 一键切换界面主题
- ✅ **模拟认证系统** - 登录/注销功能
- ✅ **仪表盘首页** - 数据概览、快捷操作
- ✅ **用户管理示例** - 数据表格、分页、搜索
- ✅ **个人设置** - 用户信息、主题设置
- ✅ **路由守卫** - 未登录自动跳转

## 技术栈

| 技术 | 版本 |
|------|------|
| .NET | 10.0 |
| Blazor Server | .NET 10 |
| MudBlazor | 9.2.0 |
| ASP.NET Core | .NET 10 |

## 快速开始

### 前置要求

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- 操作系统：Windows / Linux / macOS

### 安装与运行

```bash
# 克隆仓库
git clone git@github.com:fengtc/blazor-admin.git
cd blazor-admin

# 还原依赖
dotnet restore

# 运行项目
dotnet run --project src/BlazorAdmin

# 或使用 watch 模式（支持热重载）
dotnet watch --project src/BlazorAdmin
```

### 访问应用

浏览器打开：`http://localhost:5000`

### 模拟登录

- **用户名**：任意（如 `admin`）
- **密码**：任意（如 `admin123`）

> 注：当前为模拟认证，任意用户名密码均可登录。

## 项目结构

```
blazor-admin/
├── src/
│   ├── BlazorAdmin.sln           # 解决方案文件
│   └── BlazorAdmin/              # 主项目
│       ├── Components/           # Blazor 组件
│       │   ├── Layout/           # 布局组件
│       │   └── Shared/           # 共享组件
│       ├── Pages/                # 页面
│       │   ├── Index.razor       # 仪表盘
│       │   ├── Login.razor       # 登录页
│       │   ├── Users/            # 用户管理
│       │   └── Settings/         # 设置
│       ├── Services/             # 服务层
│       ├── Models/               # 数据模型
│       └── wwwroot/              # 静态资源
├── .gitignore
└── README.md
```

## 页面列表

| 页面 | 路由 | 说明 |
|------|------|------|
| 登录页 | `/login` | 用户登录入口 |
| 仪表盘 | `/` | 首页数据概览 |
| 用户列表 | `/users` | 用户管理示例 |
| 个人设置 | `/settings/profile` | 用户设置 |
| 404页面 | `*` | 未找到页面 |

## 开发指南

### 编译项目

```bash
dotnet build
```

### 发布项目

```bash
dotnet publish -c Release -o ./publish
```

## 后续规划

### V1.1 - 数据层
- 集成 Entity Framework Core
- 添加真实数据库支持

### V1.2 - 认证增强
- 集成 ASP.NET Core Identity
- 角色权限管理

### V1.3 - 功能扩展
- 图表可视化
- 文件上传
- 导出功能

## 许可证

MIT License

## 联系方式

如有问题或建议，请提交 Issue。
