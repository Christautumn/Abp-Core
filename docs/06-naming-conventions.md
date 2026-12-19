# 06 - 命名与目录约定

遵循 ABP 官方命名规范，保持平台框架、模块与项目一致。标识符使用英文 PascalCase/camelCase；文档与注释可使用中文。

## 1. 解决方案与项目命名

| 对象 | 约定 | 示例 |
| --- | --- | --- |
| 平台框架项目 | `AbpCore.Framework.<Layer>` | `AbpCore.Framework.Domain` |
| 可复用模块 | `<Company>.<ModuleName>.<Layer>` | `AbpCore.Auditing.Domain` |
| 具体项目 | `<Company>.<ProjectName>.<Layer>` | `Acme.Ordering.Application` |
| 单模块项目的业务层 | `<Company>.<ProjectName>.<Layer>` | `Acme.Ordering.Domain` |
| 解决方案文件 | `<SolutionName>.slnx` | `AbpCore.Framework.slnx` |
| 宿主项目 | `<Prefix>.HttpApi.Host` | `Acme.Ordering.HttpApi.Host` |
| 迁移程序 | `<Prefix>.DbMigrator` | `Acme.Ordering.DbMigrator` |
| 客户端代理 | `<Prefix>.HttpApi.Client` | `Acme.Ordering.HttpApi.Client` |
| 测试项目 | `<Prefix>.<Layer>.Tests` / `<Prefix>.TestBase` | `Acme.Ordering.Domain.Tests` |

层后缀固定：`Domain.Shared`、`Domain`、`Application.Contracts`、`Application`、`EntityFrameworkCore`、`HttpApi`、`HttpApi.Client`。

## 2. 命名空间与模块类

- 每个包使用统一 RootNamespace（如 `AbpCore.Framework`、`Acme.Ordering`），不把层名放进命名空间。
- 模块类放在 RootNamespace 下，命名 `<ModuleName><Layer>Module`：
  - `AbpCoreFrameworkDomainSharedModule`
  - `AbpCoreFrameworkDomainModule`
  - `AbpCoreFrameworkApplicationContractsModule`
  - `AbpCoreFrameworkApplicationModule`
  - `AbpCoreFrameworkEntityFrameworkCoreModule`
  - `AbpCoreFrameworkHttpApiModule`
  - `AcmeOrderingHttpApiHostModule`
- 模块类必须标注 `[DependsOn(...)]` 声明直接依赖。

## 3. 类型命名

| 类型 | 约定 | 示例 |
| --- | --- | --- |
| 聚合根 / 实体 | 单数名词 | `Issue`, `Comment`, `Order` |
| 值对象 | 概念名，可用 `record` | `Address`, `Money`, `IssueLabel` |
| 仓储接口 | `I<Entity>Repository` | `IIssueRepository` |
| 默认仓储 | 不写实现，使用 ABP `IRepository<T, TKey>` | — |
| 仓储实现 | `EfCore<Entity>Repository` | `EfCoreIssueRepository` |
| 领域服务 | `<Concept>Manager` | `IssueManager` |
| 规约 | `<Rule>Specification` | `InactiveIssueSpecification` |
| 领域事件 | 过去式 `<Entity><PastTense>Event` | `IssueAssignedEvent` |
| 领域异常 | `<Rule/State>Exception : BusinessException` | `IssueStateException` |
| 应用服务接口 | `I<Feature>AppService` | `IIssueAppService` |
| 应用服务实现 | `<Feature>AppService` | `IssueAppService` |
| 基类 | `<Module>AppService` / `<Module>Controller` | `FrameworkAppService` |
| 应用服务基类 | 抽象类，无 `I` | `AbpCoreFrameworkAppService` / `FrameworkAppService` |
| DTO（输出） | `<Entity>Dto` | `IssueDto` |
| DTO（创建输入） | `Create<Entity>Dto` | `CreateIssueDto` |
| DTO（更新输入） | `Update<Entity>Dto` | `UpdateIssueDto` |
| 权限常量类 | `<Module>Permissions` | `IssueTrackingPermissions` |
| 权限提供者 | `<Module>PermissionDefinitionProvider` | — |
| 错误码类 | `<Module>ErrorCodes` | `IssueTrackingErrorCodes` |
| 常量类 | `<Entity>Consts` / `<Module>Consts` | `IssueConsts` |
| DB 属性类 | `<Module>DbProperties` | `IssueTrackingDbProperties` |
| 设置类 | `<Module>Settings` | `IssueTrackingSettings` |
| 本地化资源 | `<Module>Resource` | `IssueTrackingResource` |
| 上下文 | `<Module>DbContext` | `IssueTrackingDbContext` |
| 映射器 | `<Feature>ApplicationMappers` | `IssueApplicationMappers` |

## 4. 成员与文件命名

- 异步方法以 `Async` 结尾：`GetListAsync`、`CreateAsync`。
- 接口以 `I` 开头；抽象基类可用 `Base` 结尾（或直接语义名）。
- 私有字段 `_camelCase`；局部变量/参数 `camelCase`。
- 常量/静态只读字段 `PascalCase`。
- 文件名与主类型名一致（一个文件一个公共类型）。
- C# 使用文件作用域命名空间（`namespace X;`）。
- 布尔属性使用 `Is`/`Has`/`Can`/`Should` 前缀：`IsClosed`、`HasPermission`。

## 5. 本地化 Key 命名

- 权限：`Permission:<PermissionName>`
- 错误码/异常消息：`<ErrorCodeName>`（与错误码常量名对应，如 `IssueTracking:TitleAlreadyExists` 对应 key `IssueTracking:TitleAlreadyExists`）
- 设置显示名：`Setting:<SettingName>`
- 功能：`Feature:<FeatureName>`
- 资源文件位于 `Localization/<Module>/<culture>.json`，至少包含 `en.json` 与 `zh-Hans.json`。

## 6. 数据库命名

- 表名：`<DbTablePrefix><PluralEntityName>`，如 `IssueTrackingIssues`；通过 `DbProperties` 可覆盖前缀/Schema。
- 列名：EF Core 默认使用属性名；遵循 `ConfigureByConvention()`。
- 索引/约束名由 EF Core 约定生成；跨表统一使用模块前缀避免与宿主/其他模块冲突。
- 连接字符串名：模块使用 `<Module>`（`DbProperties.ConnectionStringName`）；平台框架核心使用 `Default`。

## 7. API 命名与路由

- 自动 API 控制器路由：`/api/{RootPath}/{service-name}/{action}`，默认 `RootPath = app`，如 `/api/app/issue/...`。
- 应用服务名去掉 `AppService` / `ApplicationService` / `Service` 后缀，转 kebab-case。
- 方法名前缀决定 HTTP 方法（见 `03-api-conventions.md`）。
- 显式 Controller：`<Feature>Controller`，放在 `*.HttpApi/Controllers/`。
- 如需多客户端/多版本 API，使用不同 `RootPath`（如 `admin`、`public`、`v1`）或独立 Application + HttpApi 项目。

## 8. 目录命名

各层内部统一使用复数/语义化目录：

```text
Domain/Entities, ValueObjects, Repositories, DomainServices, Specifications, Events, Settings
Application.Contracts/<Feature>/
Application/<Feature>/
EntityFrameworkCore/EntityFrameworkCore/   # ABP 官方模板约定，便于区分命名空间
HttpApi/Controllers/
TestBase/, <Layer>.Tests/
```

- 模块根目录：`modules/<ModuleName>/src/...` 与 `modules/<ModuleName>/test/...`
- 项目根目录：`projects/<ProjectName>/src/...` 与 `projects/<ProjectName>/test/...`
- 文档放 `docs/`，基础设施配置放 `etc/`，脚本放 `scripts/`。

## 9. 测试命名

- 测试类：`<TypeUnderTest>_Tests`（如 `Issue_Tests`、`IssueAppService_Tests`）。
- 测试方法：`Should_<ExpectedBehavior>_When_<Condition>` 或清晰的 `Method_Scenario_Expectation`。
- 测试基类：`<Module>TestBase`、`<Module><Layer>TestBase`。
- 测试模块：`<Module><Layer>TestModule`。

## 10. 禁止事项

- 禁止不同层使用不同前缀造成同名冲突（如项目层与模块层混用 `AbpCore`）。
- 禁止在标识符、错误码、权限名中使用魔法字符串。
- 禁止在纯 API 项目中出现 `Web`、`Mvc`、`Blazor`、`Razor`、`Theme` 等命名或包引用（除非明确引入纯后端认证库）。
