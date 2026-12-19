# modules/ — 可复用平台模块

本目录预留给**与具体业务项目无关、可在多个项目间复用**的模块。

## 命名与结构

- 目录：`modules/<ModuleName>/`
- 项目：`AbpCore.<ModuleName>.<Layer>`（若属于其他公司/团队，使用 `<Company>.<ModuleName>.<Layer>`）
- 每个模块完整分层：`Domain.Shared`、`Domain`、`Application.Contracts`、`Application`、
  `EntityFrameworkCore`、`HttpApi`、`HttpApi.Client`（可选）及 `test/`
- 标准模板与检查清单见 [`../templates/module/README.md`](../templates/module/README.md)
- 规范详见 [`../docs/04-module-guidelines.md`](../docs/04-module-guidelines.md)

## 规则

- 模块不得反向依赖任何具体项目。
- 模块不得包含 UI 项目或 UI 包（纯 API 平台）。
- 模块的领域层/应用层保持 ORM 与数据库无关；数据库提供程序由宿主选择。
- 当前没有具体模块；待有明确复用需求后再创建。
