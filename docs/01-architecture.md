# 01 - 总体架构

## 1. 目标与范围

`Abp-Core` 是一个**平台级、与具体项目无关**的开发框架，用于开发基于 ABP Framework 的**纯 API 项目**。

- 平台框架只提供通用分层结构、基础抽象与规范，不包含业务实体、业务接口或前端。
- 具体项目（宿主 Host、DbMigrator、业务模块）在以后按项目创建，不属于平台框架核心。
- 所有项目均不包含前端层：没有 MVC / Razor Pages / Blazor / Angular 工程，也不引用任何 UI 主题包。
  在 API 项目中，“表示层（Presentation Layer）”由 `HttpApi` 控制器与 `HttpApi.Host` 组成。

## 2. 四层架构与 ABP 项目映射

DDD 经典四层（PDF 第 7-8 页）与 ABP 分层项目的对应关系：

| DDD 层 | 职责 | ABP 项目（以模块 `{Prefix}.{Module}` 为例） |
| --- | --- | --- |
| 表示层 Presentation | 对外协议适配：HTTP 路由、认证入口、Swagger | `{Module}.HttpApi`、`{Module}.HttpApi.Host` |
| 应用层 Application | 编排用例、授权、事务、DTO 转换 | `{Module}.Application`、`{Module}.Application.Contracts` |
| 领域层 Domain | 实体/聚合根、值对象、领域服务、仓储接口、领域规则 | `{Module}.Domain`、`{Module}.Domain.Shared` |
| 基础设施层 Infrastructure | 持久化、消息、缓存、外部系统集成 | `{Module}.EntityFrameworkCore`、其他 `*.Integration` 项目 |

依赖方向遵循 Clean / Onion Architecture：**只能依赖内层**。

```text
        ┌─────────────────────────────────────────────┐
        │  表示层：HttpApi / HttpApi.Host              │
        └──────────────────────┬──────────────────────┘
                               │ 只通过 Application.Contracts 调用
        ┌──────────────────────▼──────────────────────┐
        │  应用层：Application / Application.Contracts │
        └──────────────────────┬──────────────────────┘
                               │ 使用领域对象与仓储接口
        ┌──────────────────────▼──────────────────────┐
        │  领域层：Domain / Domain.Shared              │
        └──────────────────────▲──────────────────────┘
                               │ 实现仓储接口（依赖倒置）
        ┌──────────────────────┴──────────────────────┐
        │  基础设施层：EntityFrameworkCore 等          │
        └─────────────────────────────────────────────┘
```

## 3. 各层职责与依赖规则

### 3.1 `*.Domain.Shared`

- 内容：常量、枚举、错误码、本地化资源、跨层共享的值类型/接口。
- 依赖：不依赖任何业务项目，只依赖 ABP 的 `Domain.Shared`、`Validation` 等基础包。
- 禁止：实体、聚合根、仓储接口、领域服务、应用服务、DTO、EF Core、ASP.NET Core。

### 3.2 `*.Domain`

- 内容：实体、聚合根、值对象、仓储接口、领域服务、规约、领域事件、领域异常。
- 依赖：`*.Domain.Shared`。**不依赖 EF Core / ASP.NET Core / 应用层 / 基础设施层。**
- 禁止：DTO、应用服务、依赖注入中的基础设施实现、直接使用 DbContext。

### 3.3 `*.Application.Contracts`

- 内容：应用服务接口、输入/输出 DTO、权限常量与定义。
- 依赖：`*.Domain.Shared`。
- 作用：作为契约包共享给 API 层、`HttpApi.Client` 以及其他服务。
- 禁止：应用服务实现、领域对象实现细节、EF Core。

### 3.4 `*.Application`

- 内容：应用服务实现、DTO 与领域对象映射（Mapperly）。
- 依赖：`*.Application.Contracts`、`*.Domain`。
- 禁止：直接返回实体/领域对象、依赖 EF Core 具体类型（除非通过仓储接口/领域服务）、写核心领域规则。

### 3.5 `*.EntityFrameworkCore`

- 内容：`DbContext`、实体映射配置、自定义仓储实现、EF Core 扩展映射。
- 依赖：`*.Domain`（以及 EF Core 相关包）。
- 禁止：依赖 `Application`、`HttpApi`、Controller；在仓储里写业务规则；向应用层泄漏 `IQueryable`/`DbSet`。
- 数据库提供程序（SQL Server / PostgreSQL / MySQL / SQLite）由宿主项目选择，模块本身不写死。
- 若需支持多个数据库，为每种数据库建立独立集成项目，保持领域层与具体数据库无关。

### 3.6 `*.HttpApi`

- 内容：显式 API Controller（优先使用自动 API 控制器）、HTTP 相关配置。
- 依赖：仅 `*.Application.Contracts` 与 ASP.NET Core/ABP MVC 包。
- 禁止：引用 `Application`、`Domain`、`EntityFrameworkCore`；在 Controller 中写业务逻辑；引入任何 UI 包。

### 3.7 `*.HttpApi.Client`（可选）

- 内容：ABP 动态 C# HTTP 客户端代理注册。
- 依赖：仅 `*.Application.Contracts`。
- 使用场景：微服务间调用、其他 .NET 应用消费本 API。不需要时可按 ABP 建议移除。

### 3.8 组合根：`*.HttpApi.Host` 与 `*.DbMigrator`

这两个项目**属于具体项目/部署单元，不放在平台框架核心里**：

- `*.HttpApi.Host`：纯 ASP.NET Core API 宿主。负责组合各模块、认证、Swagger、CORS、日志、中间件管道与配置。
- `*.DbMigrator`：控制台程序，负责创建数据库、应用迁移、初始化种子数据。

组合根允许引用多个实现项目（`HttpApi`、`Application`、`EntityFrameworkCore`），这是组合根的唯一职责。
除此之外的层不得出现“为了运行方便”的越层引用。

## 4. 仓库结构：平台、模块、项目

```text
Abp-Core（平台仓库）
├── framework/    平台框架核心：与业务无关的基础分层库（AbpCore.Framework.*）
├── modules/      可复用的平台模块（每个模块是一个独立的 ABP 分层模块）
├── projects/     以后的具体 API 项目（也可放在独立仓库中）
├── templates/    API Host 与模块的标准结构说明
├── docs/         架构与开发规范
└── etc/          共享基础设施配置示例（Docker 等）
```

### 4.1 三类代码的边界

| 类型 | 命名 | 说明 |
| --- | --- | --- |
| 平台框架核心 | `AbpCore.Framework.*` | 通用基础抽象、基类、共享约定；不包含业务 |
| 可复用模块 | `AbpCore.<ModuleName>.*` 或 `Company.<ModuleName>.*` | 可独立发布/复用的功能模块（如审计扩展、文件存储、消息中心） |
| 具体项目 | `Company.<ProjectName>.*` | 业务项目；引用框架核心与所需模块；包含 Host、DbMigrator |

### 4.2 参考依赖关系（PDF 第 18-21 页）

```text
Domain.Shared ◄── Domain ◄── EntityFrameworkCore
      ▲             ▲
      │             │
Application.Contracts ◄── Application
      ▲
      ├── HttpApi
      └── HttpApi.Client

HttpApi.Host 组合：HttpApi + Application + EntityFrameworkCore
DbMigrator   组合：EntityFrameworkCore + Application.Contracts
```

- 只有 `HttpApi.Host`（以及测试项目）可以把 `Application` / `EntityFrameworkCore` 一起组装起来。
- `HttpApi` 与 `Application` 之间没有直接引用，它们通过 `Application.Contracts` 解耦。
- 模块之间只能通过 `[DependsOn(typeof(OtherModuleClass))]` 引用对方需要的模块类，避免跨层直接引用实现项目。

## 5. 请求执行流程

典型 API 请求（PDF 第 22 页）：

```text
HTTP Request
  → HttpApi.Host 中间件（本地化、认证、多租户、UnitOfWork、授权、异常处理）
  → Controller（自动 API 控制器，由 Application Service 接口生成）
  → Application Service（授权、编排用例、调用领域对象/领域服务/仓储）
  → Domain Entity / Aggregate Root / Domain Service（业务规则）
  → Repository 接口 → EF Core Repository → DbContext → Database
  → 返回 DTO → JSON 响应
```

请求结束时 UnitOfWork 提交事务；领域异常由 ABP 异常处理系统转换为对应 HTTP 状态码与本地化错误信息。

## 6. 纯 API 宿主的架构约定

具体项目的 `*.HttpApi.Host` 应遵循以下职责划分（详细约定见 `03-api-conventions.md` 与 `templates/api-host/README.md`）：

- 只包含组合逻辑与基础设施配置，不写业务逻辑。
- 认证方式采用无前端依赖的 JWT Bearer（对接外部/独立认证服务）或其他 API 友好的方案；
  不在纯 API 宿主中内嵌登录页面/UI 主题。
- 默认启用：自动 API 控制器、Swagger、CORS、Serilog、UnitOfWork、审计日志、请求本地化、统一异常处理。
- 连接字符串、认证配置、CORS 白名单等通过 `appsettings.json` / 环境变量配置，敏感信息不入库。

## 7. 官方参考

- DDD 分层：<https://abp.io/docs/latest/framework/architecture/domain-driven-design>
- 分层解决方案结构：<https://abp.io/docs/latest/solution-templates/layered-web-application/solution-structure>
- 模块开发最佳实践：<https://abp.io/docs/latest/framework/architecture/best-practices/module-architecture>
- 模块化基础：<https://abp.io/docs/latest/framework/architecture/modularity/basics>
