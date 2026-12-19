# projects/ — 具体 API 项目（预留）

本目录预留给以后的具体业务 API 项目。项目也可以放在独立仓库中，通过 NuGet 包或项目引用方式
依赖本仓库的 `framework/` 与 `modules/`。

## 推荐结构

```text
projects/
└── <ProjectName>/
    ├── <Prefix>.slnx
    ├── src/
    │   ├── <Prefix>.Domain.Shared/
    │   ├── <Prefix>.Domain/
    │   ├── <Prefix>.Application.Contracts/
    │   ├── <Prefix>.Application/
    │   ├── <Prefix>.EntityFrameworkCore/
    │   ├── <Prefix>.HttpApi/
    │   ├── <Prefix>.HttpApi.Client/        # 可选
    │   ├── <Prefix>.HttpApi.Host/          # 纯 API 宿主（组合根）
    │   └── <Prefix>.DbMigrator/
    └── test/
        ├── <Prefix>.TestBase/
        ├── <Prefix>.Domain.Tests/
        ├── <Prefix>.Application.Tests/
        ├── <Prefix>.EntityFrameworkCore.Tests/
        └── <Prefix>.HttpApi.Tests/         # 可选
```

- 纯 API 项目，不创建任何前端/UI 项目。
- 标准宿主结构见 [`../templates/api-host/README.md`](../templates/api-host/README.md)。
- 完整开发流程见 [`../docs/05-project-development-guide.md`](../docs/05-project-development-guide.md)。

目前尚无具体项目，请勿在此提前放业务代码。
