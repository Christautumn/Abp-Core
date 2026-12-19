# AbpCore.Framework

平台级、与具体业务无关的 ABP DDD 分层框架核心。目标是作为以后所有纯 API 项目的基础，
不包含任何具体业务实体、前端页面或应用宿主（Host）。

## 当前包含

| 项目 | 角色 | 依赖 |
| --- | --- | --- |
| `AbpCore.Framework.Domain.Shared` | 常量、枚举、错误码、本地化资源 | 无（仅 ABP 基础包） |
| `AbpCore.Framework.Domain` | 实体/聚合根、值对象、仓储接口、领域服务等 | Domain.Shared |
| `AbpCore.Framework.Application.Contracts` | 应用服务接口、DTO、权限定义 | Domain.Shared |
| `AbpCore.Framework.Application` | 应用服务实现、Mapperly 映射 | Domain, Application.Contracts |
| `AbpCore.Framework.EntityFrameworkCore` | DbContext、EF Core 映射、仓储实现 | Domain |
| `AbpCore.Framework.HttpApi` | 显式控制器基类（优先使用自动 API 控制器） | Application.Contracts |
| `AbpCore.Framework.HttpApi.Client` | 动态 C# HTTP 客户端代理 | Application.Contracts |

测试项目位于 `test/`，采用 ABP 官方推荐的分层测试结构：

- `AbpCore.Framework.TestBase`：共享测试基础设施
- `AbpCore.Framework.Domain.Tests`：领域层测试
- `AbpCore.Framework.Application.Tests`：应用层测试
- `AbpCore.Framework.EntityFrameworkCore.Tests`：EF Core 集成测试（SQLite 内存库）

## 技术基线

- .NET：`net10.0`（.NET 10 长期支持版本 LTS）
- ABP Framework：`10.7.1`（版本集中在 `common.props` 的 `AbpVersion`）
- 对象映射：Mapperly（ABP 10 官方模板推荐）
- 解决方案文件：`.slnx`
- 纯 API：不引用任何 MVC UI / Blazor / Razor Pages / 主题包

## 构建与测试

```bash
# 在仓库根目录执行
dotnet build framework/AbpCore.Framework.slnx
dotnet test framework/AbpCore.Framework.slnx
```

> 如还原时 NuGet 源不可用，请检查本机 `NuGet.Config` 是否配置了 nuget.org。

## 为什么这里没有 Host / DbMigrator？

`*.HttpApi.Host`、`*.DbMigrator` 属于**部署单元/项目组合根**，需要绑定具体项目名、数据库、
认证方式和部署配置，因此不属于平台框架核心：

- 标准宿主结构与职责见 [`../templates/api-host/README.md`](../templates/api-host/README.md)
- 新项目如何引用本框架见 [`../docs/05-project-development-guide.md`](../docs/05-project-development-guide.md)

## 如何扩展本框架

- 平台级通用基础能力（与任何业务无关、所有项目都会用到）：直接扩展 `AbpCore.Framework.*` 各层。
- 可复用业务/技术模块（如审计扩展、文件存储、消息中心等）：放到仓库根目录 `modules/`，每个模块独立分层，
  命名遵循 `AbpCore.<ModuleName>.*`，见 [`../docs/04-module-guidelines.md`](../docs/04-module-guidelines.md)。
- 具体项目：放到 `projects/` 或独立仓库，命名 `Company.ProjectName.*`，引用本框架与所需模块。

## 各层 README

每个项目根目录下的 `README.md` 说明了该层的存放内容、禁止事项和依赖规则，请先阅读再写代码。
