# 可复用模块标准结构（`modules/<ModuleName>`）

后续需要沉淀可复用功能（与具体项目解耦）时，在 `modules/` 下创建模块。
详细规范见 [`docs/04-module-guidelines.md`](../../docs/04-module-guidelines.md)。

## 1. 目录结构

```text
modules/
└── <ModuleName>/
    ├── README.md                              # 模块说明、配置项、权限、数据表、依赖
    ├── common.props                           # 继承/复用框架版本属性
    ├── AbpCore.<ModuleName>.slnx
    ├── src/
    │   ├── AbpCore.<ModuleName>.Domain.Shared/
    │   │   ├── Localization/<ModuleName>/*.json
    │   │   ├── <ModuleName>Resource.cs
    │   │   ├── <ModuleName>ErrorCodes.cs
    │   │   ├── <ModuleName>Consts.cs
    │   │   └── AbpCore<ModuleName>DomainSharedModule.cs
    │   ├── AbpCore.<ModuleName>.Domain/
    │   │   ├── Entities/
    │   │   ├── ValueObjects/
    │   │   ├── Repositories/
    │   │   ├── DomainServices/
    │   │   ├── Specifications/
    │   │   ├── Settings/
    │   │   ├── <ModuleName>DbProperties.cs
    │   │   └── AbpCore<ModuleName>DomainModule.cs
    │   ├── AbpCore.<ModuleName>.Application.Contracts/
    │   │   ├── <Feature>/
    │   │   │   ├── I<Feature>AppService.cs
    │   │   │   └── <Feature>Dto.cs
    │   │   ├── Permissions/
    │   │   ├── <ModuleName>RemoteServiceConsts.cs
    │   │   └── AbpCore<ModuleName>ApplicationContractsModule.cs
    │   ├── AbpCore.<ModuleName>.Application/
    │   │   ├── <Feature>/
    │   │   │   ├── <Feature>AppService.cs
    │   │   │   └── <Feature>ApplicationMappers.cs
    │   │   ├── <ModuleName>AppService.cs
    │   │   └── AbpCore<ModuleName>ApplicationModule.cs
    │   ├── AbpCore.<ModuleName>.EntityFrameworkCore/
    │   │   └── EntityFrameworkCore/
    │   │       ├── <ModuleName>DbContext.cs
    │   │       ├── <ModuleName>DbContextModelCreatingExtensions.cs
    │   │       └── AbpCore<ModuleName>EntityFrameworkCoreModule.cs
    │   ├── AbpCore.<ModuleName>.HttpApi/
    │   │   ├── Controllers/<ModuleName>Controller.cs
    │   │   └── AbpCore<ModuleName>HttpApiModule.cs
    │   └── AbpCore.<ModuleName>.HttpApi.Client/        # 可选
    │       └── AbpCore<ModuleName>HttpApiClientModule.cs
    └── test/
        ├── AbpCore.<ModuleName>.TestBase/
        ├── AbpCore.<ModuleName>.Domain.Tests/
        ├── AbpCore.<ModuleName>.Application.Tests/
        └── AbpCore.<ModuleName>.EntityFrameworkCore.Tests/
```

## 2. 依赖规则

```text
Domain.Shared ← Domain ← EntityFrameworkCore
       ↑            ↑
Application.Contracts ← Application
       ↑
       ├── HttpApi
       └── HttpApi.Client
```

- 模块不引用具体项目，也不包含前端/UI 项目。
- 模块间通过 `[DependsOn(typeof(OtherModuleClass))]` 引用。
- 数据库提供程序由宿主配置；模块的 EF Core 项目只依赖 `Volo.Abp.EntityFrameworkCore`，不写死 `UseSqlServer()` 等。

## 3. 模块开发检查清单

- [ ] 模块类命名 `<Prefix><ModuleName><Layer>Module`，并声明 `[DependsOn]`。
- [ ] Domain.Shared 含常量、错误码、本地化资源（en + zh-Hans）。
- [ ] 领域规则在实体/领域服务；应用服务返回 DTO；输入 DTO 不直接映射为实体。
- [ ] 仓储接口在 Domain，实现在 EF Core，且不包含业务逻辑。
- [ ] `DbProperties` 允许宿主覆盖表前缀/Schema/连接字符串名。
- [ ] 表前缀统一，避免与宿主或其他模块冲突。
- [ ] HttpApi 只依赖 Application.Contracts；支持自动 API 控制器。
- [ ] 有对应分层测试；在模块 README 中记录配置项、权限、数据表与使用方式。

> 现阶段不要提前创建业务模块；有明确复用需求后按本模板落地。
