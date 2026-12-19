# 文档索引

本目录是 `Abp-Core` 平台级纯 API 开发框架的架构规范与开发指南。所有新项目、新模块在开发前应先阅读相关文档。

| 文档 | 内容 |
| --- | --- |
| [01-architecture.md](01-architecture.md) | 总体架构、DDD 分层、依赖方向、仓库与组合根划分 |
| [02-ddd-guidelines.md](02-ddd-guidelines.md) | DDD 落地规则：聚合、实体、值对象、仓储、领域服务、应用服务、DTO |
| [03-api-conventions.md](03-api-conventions.md) | 纯 API 设计约定：自动 API 控制器、路由、校验、错误、授权、Swagger、Host |
| [04-module-guidelines.md](04-module-guidelines.md) | ABP 模块化规范、模块分层与依赖规则、如何开发可复用模块 |
| [05-project-development-guide.md](05-project-development-guide.md) | 新 API 项目的标准结构、开发流程与检查清单 |
| [06-naming-conventions.md](06-naming-conventions.md) | 项目/命名空间/类/文件/路由/数据表等命名约定 |

## 设计依据

1. 仓库根目录 `Implementing_Domain_Driven_Design.pdf`（ABP 官方 DDD 实施指南，Halil İbrahim Kalkan）。
2. ABP Framework 官方文档：<https://abp.io/docs/latest/>，重点是：
   - Layered Solution Structure
   - Domain Driven Design / Application Module best practices
   - Modularity basics
   - Auto API Controllers
3. 纯 API 约束：所有项目均不包含前端（Angular / MVC / Blazor / Razor Pages / 主题等）。

## 框架分层速查

```text
                    ┌──────────────────────────────┐
                    │   *.HttpApi.Host (组合根)     │
                    │  Swagger / Auth / CORS / UoW │
                    └──────────────┬───────────────┘
                                   │ 组合
          ┌────────────────────────┼────────────────────────┐
          ▼                        ▼                        ▼
   *.HttpApi (Controller)   *.Application              *.EntityFrameworkCore
          │                        │                        │
          ▼                        ▼                        ▼
*.Application.Contracts ──► *.Application ──────────────► *.Domain
          │                        ▲                        │
          │                        │                        ▼
          └────────────────────────┴──────────────► *.Domain.Shared
```

- `Domain.Shared` 不依赖任何业务项目。
- 除 EF Core 项目与 Host 组合根外，任何层都不引用 EF Core。
- `HttpApi` 只依赖 `Application.Contracts`，不依赖 `Application`。
- `Application.Contracts` 可共享给客户端/其他服务，`HttpApi.Client` 依赖它。
