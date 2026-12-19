# 04 - ABP 模块开发规范

本文档整理 ABP 官方模块化基础与模块架构最佳实践，并约定本平台中可复用模块的目录结构与依赖规则。

## 1. ABP 模块基础

- 每个程序集/包定义一个模块类，继承 `AbpModule`（在程序集根命名空间下）。
- 通过 `[DependsOn(typeof(OtherModule))]` 显式声明直接依赖的模块；依赖图由 ABP 在启动时自动排序初始化/关闭。
- 常用生命周期方法：
  - `PreConfigureServices` / `ConfigureServices` / `PostConfigureServices`（及 Async 版本）
  - `OnPreApplicationInitialization` / `OnApplicationInitialization` / `OnPostApplicationInitialization`（及 Async 版本）
  - `OnApplicationShutdown`
  - 同时重写同步与异步版本时，ABP 只执行异步版本。
- 依赖注入：ABP 按约定自动注册程序集中的服务（`ITransientDependency`、`IScopedDependency`、`ISingletonDependency`，或 `I*Service`/`*AppService`/`*Repository` 等命名约定）。无需逐一手动注册。
- 模块配置使用 `Configure<TOptions>(...)`（ABP Options 模式）；跨模块扩展点使用 Options 或事件。
- 需要异步初始化时重写 `OnApplicationInitializationAsync`，不要在同步版本里 `.Result`/`.Wait()`。
- 不要滥用 `AdditionalAssembly`；能为额外程序集定义独立模块类时优先独立模块 + `DependsOn`。

## 2. 模块的包/项目结构（官方最佳实践）

每个可复用模块应是一个独立的分层解决方案/模块目录，命名 `CompanyName.ModuleName.<Layer>`：

| 项目 | 职责 | 允许依赖 |
| --- | --- | --- |
| `CompanyName.ModuleName.Domain.Shared` | 常量、枚举、错误码、本地化资源、跨层共享类型 | 无业务项目依赖 |
| `CompanyName.ModuleName.Domain` | 实体/聚合根、值对象、仓储接口、领域服务 | `Domain.Shared` |
| `CompanyName.ModuleName.Application.Contracts` | 应用服务接口、DTO、权限定义 | `Domain.Shared` |
| `CompanyName.ModuleName.Application` | 应用服务实现、映射 | `Domain`、`Application.Contracts` |
| `CompanyName.ModuleName.EntityFrameworkCore` | DbContext、映射、仓储实现 | `Domain` |
| `CompanyName.ModuleName.HttpApi` | 自动/显式 Controller、HTTP 配置 | `Application.Contracts` |
| `CompanyName.ModuleName.HttpApi.Client` | 动态 C# 客户端代理（可选） | `Application.Contracts` |
| `CompanyName.ModuleName.Installer`（可选） | ABP Studio 安装器/元数据包 | 视需要 |

强制规则（官方模块架构最佳实践）：

1. 每个模块使用独立的解决方案；每个项目（包）都有自己的模块类并显式声明依赖。
2. ORM/数据库集成项目只依赖 Domain，不依赖应用层/表示层。
3. HttpApi 只依赖 Application.Contracts，不依赖 Application。
4. HttpApi.Client 只依赖 Application.Contracts。
5. 模块应保持数据库无关：领域层与应用层不出现 EF Core / MongoDB 等具体 ORM 类型。
6. 若模块需要支持多种数据库，每种数据库单独建立集成项目；不要在 `Domain` 中写 `UseSqlServer` 等配置。
7. **纯 API 平台不创建 `*.Web` / UI 项目**；模块不引用任何 UI 包或主题。
8. 模块的资源（表前缀、Schema、连接字符串名、权限、设置、本地化）应可被宿主配置/覆盖，避免硬编码。

## 3. 模块扩展性设计

可复用模块必须允许宿主定制：

- **Options**：通过 `Configure<MyModuleOptions>(...)` 配置行为。
- **DbProperties**：表前缀、Schema、连接字符串名使用静态属性，宿主启动时可覆盖。
  ```csharp
  public static class MyModuleDbProperties
  {
      public static string DbTablePrefix { get; set; } = "MyModule";
      public static string? DbSchema { get; set; } = null;
      public const string ConnectionStringName = "MyModule";
  }
  ```
- **多租户**：领域实体支持多租户时应继承 `IMultiTenantObject` / 相应审计基类，模块内不要假设全局单租户。
- **本地化**：模块自己的资源类（`[LocalizationResourceName("...")]`）+ `Localization/<Module>/*.json`；异常错误码映射到该资源。
- **权限/设置/功能**：通过 `PermissionDefinitionProvider`、`SettingDefinitionProvider`、`FeatureDefinitionProvider` 声明，宿主可授予/启用。
- **后台任务**：使用 ABP BackgroundJobs 抽象，不直接依赖具体调度实现。
- **集成事件**：进程内使用 `ILocalEventBus`，跨服务使用 `IDistributedEventBus`，事件定义放在 Domain 或 Contracts（视可见性）。

## 4. 本仓库中模块的放置与开发

在 `modules/` 下为每个可复用模块创建目录：

```text
modules/
└── <ModuleName>/
    ├── src/
    │   ├── AbpCore.<ModuleName>.Domain.Shared/
    │   ├── AbpCore.<ModuleName>.Domain/
    │   ├── AbpCore.<ModuleName>.Application.Contracts/
    │   ├── AbpCore.<ModuleName>.Application/
    │   ├── AbpCore.<ModuleName>.EntityFrameworkCore/
    │   ├── AbpCore.<ModuleName>.HttpApi/
    │   └── AbpCore.<ModuleName>.HttpApi.Client/   # 可选
    ├── test/
    │   ├── AbpCore.<ModuleName>.TestBase/
    │   ├── AbpCore.<ModuleName>.Domain.Tests/
    │   ├── AbpCore.<ModuleName>.Application.Tests/
    │   └── AbpCore.<ModuleName>.EntityFrameworkCore.Tests/
    ├── common.props
    └── AbpCore.<ModuleName>.slnx
```

模块内原则：

- 模块只能依赖 `framework/` 的平台核心（以及通过 `[DependsOn]` 引用其它模块的模块类），不反向依赖具体项目。
- 模块不包含独立的 `*.HttpApi.Host`（除非模块需要独立微服务部署；此时 Host 作为部署项目另建并在文档说明）。
- 模块的每个层项目根目录放置 README 或在模块 README 中写明职责与扩展点。
- 每个模块项目应有自己的测试项目，至少覆盖领域规则、应用服务与 EF Core 映射。

### 开发新模块的步骤（通用）

1. 在 `modules/<ModuleName>/src/` 下建立上述分层项目，设置 `RootNamespace`、引用 `common.props`、声明模块类与 `[DependsOn]`。
2. 实现领域模型与规则（Domain / Domain.Shared），补充本地化与错误码。
3. 在 Application.Contracts 定义用例接口、DTO、权限；在 Application 实现并添加映射。
4. 在 EntityFrameworkCore 建立 `DbContext`/映射/仓储实现；数据库提供程序由宿主选择。
5. 在 HttpApi 中通常无需写 Controller（依赖自动 API 控制器），仅在有特殊 HTTP 需求时添加显式 Controller。
6. 编写分层测试；在模块 README 记录配置项、权限、数据表、依赖模块与使用方式。
7. 在具体项目宿主中通过 `[DependsOn(typeof(...HttpApiModule))]`、`[DependsOn(typeof(...EntityFrameworkCoreModule))]` 引入模块，
   并在宿主中配置连接字符串、自动控制器程序集等。

> 现阶段仓库中尚无具体模块，不要提前创建业务模块；功能明确后再按以上结构落地。

## 5. 模块检查清单

- [ ] 各层依赖符合上表，无越层引用（尤其是 Domain 中无 EF Core/ASP.NET Core，HttpApi 中无 Application）。
- [ ] 每个项目有模块类，依赖通过 `[DependsOn]` 显式声明。
- [ ] 领域规则在 Domain；应用服务只编排用例并返回 DTO。
- [ ] 仓储接口在 Domain，实现在 EF Core；仓储无业务规则。
- [ ] 模块不含 UI 项目/包；不写死数据库提供程序。
- [ ] 表前缀、连接字符串名、权限、设置、本地化可配置/可覆盖。
- [ ] 有对应测试；本地化资源完整（至少 en / zh-Hans）。
