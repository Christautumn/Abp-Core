# 05 - 新 API 项目开发指南

本指南说明在已有平台框架的前提下，以后如何创建与开发一个纯 API 项目。
当前仓库**不包含任何具体项目**；本文档是以后创建项目时的标准流程与结构约定。

## 1. 三类代码与引用关系

```text
具体项目 Company.Project.*
    ├─ 引用 AbpCore.Framework.*（framework/ 平台核心）
    ├─ 引用 modules/ 中需要的可复用模块
    └─ 定义自己的业务模块分层、HttpApi.Host、DbMigrator、测试
```

- 平台框架与模块不得引用具体项目。
- 项目可以包含多个业务模块（每个模块独立分层，命名 `Company.Project.<Module>.*` 或直接 `Company.Project.*` 单模块结构）。
- 若项目未来可能拆分为微服务，请从开始就按模块划分 `Domain.Shared / Domain / Contracts / Application / EFCore / HttpApi`。

## 2. 标准项目目录（纯 API）

```text
<ProjectRoot>/
├── <ProjectName>.slnx
├── common.props
├── NuGet.Config                      # 如需要私有源
├── src/
│   ├── <ProjectName>.Domain.Shared/
│   ├── <ProjectName>.Domain/
│   ├── <ProjectName>.Application.Contracts/
│   ├── <ProjectName>.Application/
│   ├── <ProjectName>.EntityFrameworkCore/
│   ├── <ProjectName>.HttpApi/
│   ├── <ProjectName>.HttpApi.Client/         # 可选：需要 C# 客户端代理时
│   ├── <ProjectName>.HttpApi.Host/           # 纯 API 宿主（组合根）
│   └── <ProjectName>.DbMigrator/             # 数据库迁移与种子
├── test/
│   ├── <ProjectName>.TestBase/
│   ├── <ProjectName>.Domain.Tests/
│   ├── <ProjectName>.Application.Tests/
│   ├── <ProjectName>.EntityFrameworkCore.Tests/
│   └── <ProjectName>.HttpApi.Tests/          # 可选：HTTP 集成测试
├── etc/
│   ├── docker/
│   └── ...
└── docs/
```

> 纯 API 项目**不创建** `*.Web`、`*.AuthServer`（除非认证服务独立建设）、Angular/Blazor/MVC 项目。

## 3. 各项目职责与引用

| 项目 | 引用 |
| --- | --- |
| `*.Domain.Shared` | `AbpCore.Framework.Domain.Shared`（或直接引用所需 ABP Domain.Shared 包） |
| `*.Domain` | 本模块 `Domain.Shared`、`AbpCore.Framework.Domain` |
| `*.Application.Contracts` | 本模块 `Domain.Shared`、`AbpCore.Framework.Application.Contracts` |
| `*.Application` | 本模块 `Domain`、`Application.Contracts`、`AbpCore.Framework.Application` |
| `*.EntityFrameworkCore` | 本模块 `Domain`、`AbpCore.Framework.EntityFrameworkCore` + 所选数据库提供程序包 |
| `*.HttpApi` | 本模块 `Application.Contracts`、`AbpCore.Framework.HttpApi` |
| `*.HttpApi.Client` | 本模块 `Application.Contracts`、`AbpCore.Framework.HttpApi.Client` |
| `*.HttpApi.Host` | `HttpApi`、`Application`、`EntityFrameworkCore`、需要的模块项目、Host 基础设施包 |
| `*.DbMigrator` | `EntityFrameworkCore`、`Application.Contracts`（用于权限/种子定义）、需要的模块 EF 项目 |
| 测试项目 | 对应被测试层 + `TestBase`（同 ABP 官方分层测试结构） |

## 4. 新功能端到端开发步骤

以新增一个聚合 `Issue` 的“创建 Issue”和“关闭 Issue”用例为例：

1. **Domain.Shared**
   - 常量：`IssueConsts.MaxTitleLength`；
   - 错误码：`IssueTrackingErrorCodes.TitleAlreadyExists` / `IssueTrackingErrorCodes.CannotReopenClosedIssue`；
   - 本地化：在 `Localization/IssueTracking/*.json` 添加错误码对应文案。
2. **Domain**
   - 聚合根 `Issue : FullAuditedAggregateRoot<Guid>`：构造函数校验标题并初始化 `Comments` 集合；
   - `Close(CloseReason reason)` / `ReOpen()` 业务方法内部校验状态并抛出领域异常；
   - 仓储接口 `IIssueRepository : IRepository<Issue, Guid>`（可加规约查询方法）；
   - 需要“标题唯一”跨聚合规则时，新增 `IssueManager` 领域服务，把构造函数设为 `internal` 强制通过 `IssueManager.CreateAsync` 创建。
3. **Application.Contracts**
   - `IIssueAppService`、`CreateIssueDto`、`CloseIssueDto?`（按需）、`IssueDto`；
   - 权限定义 `IssueTrackingPermissions` 与 `PermissionDefinitionProvider`。
4. **Application**
   - `IssueAppService : IssueTrackingAppService` 实现用例：加载/调用领域对象/保存/返回 DTO；
   - 授权特性；Mapperly 映射 `Issue -> IssueDto`；
   - 输入 DTO 不直接映射为 `Issue`。
5. **EntityFrameworkCore**
   - 在 `DbContext` 添加 `DbSet<Issue>`；在 ModelCreating 中配置表名（`DbTablePrefix`）、长度、索引、值对象/子集合映射；
   - 如需复杂查询，实现 `IIssueRepository` 并注册；默认仓储无需实现。
6. **HttpApi**
   - 通常无需代码：由宿主配置 `ConventionalControllers.Create(typeof(IssueTrackingApplicationModule).Assembly)` 自动生成。
7. **HttpApi.Host**
   - `[DependsOn]` 添加 `IssueTrackingHttpApiModule`、`IssueTrackingApplicationModule`、`IssueTrackingEntityFrameworkCoreModule`；
   - 宿主 Module 类中配置自动控制器（若使用独立 Application 程序集，需要为每个程序集调用 `Create`）；
   - 在 `appsettings` 配置连接字符串、`AuthServer`、`App:CorsOrigins` 等。
8. **DbMigrator**
   - 配置 `DbContext` 设计时工厂、迁移；运行迁移并执行数据种子。
9. **测试**
   - Domain.Tests：聚合方法、不变量、领域异常；
   - Application.Tests：用例编排、授权（禁用授权后调用）、DTO 返回；
   - EntityFrameworkCore.Tests：使用 SQLite 内存库验证映射与自定义仓储。

## 5. 宿主（HttpApi.Host）配置要点

标准宿主结构与代码清单见 [`../templates/api-host/README.md`](../templates/api-host/README.md)，关键点：

- `Program.cs`：Serilog 初始化 → `WebApplication.CreateBuilder` → `AddAppSettingsSecretsJson()` + `UseAutofac()` + `UseSerilog()` → `AddApplicationAsync<YourHttpApiHostModule>()` → `InitializeApplicationAsync()` → `RunAsync()`。
- Host Module：
  - `[DependsOn]` 组合所有模块；
  - `ConfigureConventionalControllers()`：为所有 Application 程序集启用自动控制器；
  - `ConfigureAuthentication()`：JWT Bearer；
  - `ConfigureSwaggerServices()`、`ConfigureCors()`、`ConfigureVirtualFileSystem()`；
  - `OnApplicationInitialization`：按官方顺序注册中间件（见 `03-api-conventions.md`）。
- 无前端：不要引用 `Volo.Abp.AspNetCore.Mvc.UI.*`、主题包、Blazor 等。
- 配置分离：`appsettings.json` 非敏感配置；敏感信息用环境变量/`appsettings.secrets.json`/Secret Manager。

## 6. 数据库与迁移

- 默认数据库提供程序由项目决定（SQL Server / PostgreSQL / MySQL）。提供程序包只加在 `*.EntityFrameworkCore` 与 `*.HttpApi.Host`、`*.DbMigrator` 等需要运行时的项目。
- EF Core 设计时工厂 `I DesignTimeDbContextFactory<TDbContext>` 放在 `*.EntityFrameworkCore`，从 `*.DbMigrator/appsettings.json` 读取连接字符串。
- 新迁移使用 EF Core CLI（如 `dotnet ef migrations add <Name>`）；提交迁移文件；部署时运行 `*.DbMigrator`。
- 测试使用 SQLite 内存库，不依赖外部数据库服务。
- 本地基础设施可使用 `etc/docker/docker-compose.yml` 示例启动 SQL Server / Redis。

## 7. 可选能力引入原则

- **认证/身份**：纯 API 宿主使用 JWT Bearer 对接独立认证服务；如需内置 Identity/OpenIddict，根据项目需求显式引入对应 ABP 模块包，不要把 UI 登录页包引入纯 API Host。
- **多租户**：需要时引入 ABP MultiTenancy 模块与中间件；不需要时保持关闭，避免无用开销。
- **缓存/分布式锁/后台任务/事件总线**：按需引入，配置放 Host。
- **API 文档**：Swagger 默认启用；生产环境可通过配置决定是否对外暴露。
- **API 版本化 / 限流 / 健康检查**：在 Host 统一按项目需求添加，保持 Controller 与业务层干净。

## 8. 开发前检查清单

- [ ] 项目命名与目录符合 `06-naming-conventions.md`。
- [ ] 未创建任何 UI 项目或引入 UI 包。
- [ ] 依赖方向符合 `01-architecture.md`，组合根之外没有越层引用。
- [ ] 敏感配置未提交到仓库；`appsettings.secrets.json`、`*.pfx` 已被 `.gitignore` 忽略。
- [ ] 已预留测试项目并至少包含冒烟测试。
- [ ] 已确定数据库提供程序与迁移策略。
