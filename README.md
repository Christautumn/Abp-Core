# Abp-Core 平台级 API 开发框架

基于 **ABP Framework 10.7.1**（`.NET 10 LTS`）与 **DDD（领域驱动设计）** 的平台级通用框架骨架，用于开发**纯 API 项目**（不涉及任何前端）。
本仓库本身不绑定具体业务或项目，只沉淀通用分层结构、基础抽象、开发规范与模板。

设计依据：

- 《Implementing Domain-Driven Design》（ABP 官方 DDD 实施指南，仓库根目录 PDF）
- ABP Framework 官方文档：<https://abp.io/docs/latest/>
  - 分层解决方案结构：<https://abp.io/docs/latest/solution-templates/layered-web-application/solution-structure>
  - 模块架构最佳实践：<https://abp.io/docs/latest/framework/architecture/best-practices/module-architecture>
  - 模块化基础：<https://abp.io/docs/latest/framework/architecture/modularity/basics>
  - 自动 API 控制器：<https://abp.io/docs/latest/framework/api-development/auto-controllers>

## 核心理念

1. **平台与项目分离**
   - `framework/`：平台框架核心（与业务无关，可被所有项目引用或打包为 NuGet）
   - `modules/`：可复用的平台模块（每个模块独立分层，如 `AbpCore.Auditing`）
   - `projects/`：以后开发的具体 API 项目（也可独立仓库，引用本框架）
   - `templates/`：纯 API 宿主与模块的标准结构说明
2. **严格 DDD 分层与依赖方向**：Domain.Shared ← Domain ← Application ←（通过契约）HttpApi；基础设施实现只依赖 Domain。
3. **纯 API**：只保留 `HttpApi` / `HttpApi.Host` 相关层，不引入 MVC UI、Blazor、Razor Pages、主题等前端包。
4. **组合根与业务分离**：Host、DbMigrator 属于项目级组合根，不放在平台框架核心里；框架只提供可复用库。
5. **约定优先**：遵循 ABP 官方命名、模块化、自动 API 控制器、仓储、UoW、授权与校验约定。

## 目录结构

```text
Abp-Core/
├── README.md                         # 本文件
├── docs/                             # 架构规范与开发指南（必读）
│   ├── 01-architecture.md            # 总体架构、分层与依赖规则
│   ├── 02-ddd-guidelines.md          # DDD 设计规则（来自 PDF + ABP）
│   ├── 03-api-conventions.md         # 纯 API 设计约定
│   ├── 04-module-guidelines.md       # ABP 模块开发规范
│   ├── 05-project-development-guide.md # 新 API 项目开发流程
│   └── 06-naming-conventions.md      # 命名与目录约定
├── framework/                        # 平台框架核心（可编译）
│   ├── AbpCore.Framework.slnx
│   ├── common.props                  # 版本与通用 MSBuild 属性（ABP 版本统一在此）
│   ├── src/                          # 平台核心各分层项目
│   │   ├── AbpCore.Framework.Domain.Shared/
│   │   ├── AbpCore.Framework.Domain/
│   │   ├── AbpCore.Framework.Application.Contracts/
│   │   ├── AbpCore.Framework.Application/
│   │   ├── AbpCore.Framework.EntityFrameworkCore/
│   │   ├── AbpCore.Framework.HttpApi/
│   │   └── AbpCore.Framework.HttpApi.Client/
│   └── test/                         # 分层测试骨架
├── modules/                          # 以后的可复用模块（当前为空，见 README）
├── projects/                         # 以后的具体 API 项目（当前为空，见 README）
├── templates/                        # API Host / 模块的标准结构说明
│   ├── api-host/README.md
│   └── module/README.md
├── etc/docker/docker-compose.yml     # 本地基础设施（SQL Server / Redis）示例
└── scripts/                          # 后续辅助脚本占位
```

## 快速验证框架

```bash
dotnet build framework/AbpCore.Framework.slnx
dotnet test framework/AbpCore.Framework.slnx
```

## 以后如何开发新项目

推荐阅读 [`docs/05-project-development-guide.md`](docs/05-project-development-guide.md)。核心步骤：

1. 创建项目分层结构（`Company.Project.*`），纯 API 项目只包含：
   `Domain.Shared`、`Domain`、`Application.Contracts`、`Application`、`EntityFrameworkCore`、`HttpApi`、
   `HttpApi.Client`（可选）、`HttpApi.Host`、`DbMigrator` 及对应测试项目。
2. 引用 `framework/` 或打包后的 `AbpCore.Framework.*`，以及 `modules/` 中需要的模块。
3. 按 DDD 规则在 Domain 中实现聚合与业务规则，在 Application 中编排用例，在 Host 中完成组合与基础设施配置。

## 重要规则速览

- 领域层不引用 EF Core / ASP.NET Core；应用层不返回实体；Controller 不写业务逻辑。
- 聚合之间只通过 ID 引用；聚合保持小；实体状态只能通过业务方法修改。
- 应用服务负责授权、当前用户、事务编排与 DTO 转换；核心业务规则放在实体或领域服务。
- 优先使用 ABP 自动 API 控制器，路由遵循 `/api/app/{service}/{action}` 约定。
- 输入/输出 DTO 分离，按用例定义；不要将输入 DTO 直接映射为实体。
- 所有项目均为纯 API，禁止添加任何 UI 相关包或项目。
