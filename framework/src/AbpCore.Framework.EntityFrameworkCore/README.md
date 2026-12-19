# AbpCore.Framework.EntityFrameworkCore

EF Core 基础设施层：DbContext、实体映射、仓储实现。只依赖 `Domain`，不依赖应用层/API 层。

## 约定

1. 本层只负责持久化与查询实现，不写业务规则。
2. 默认仓储由 `AddDefaultRepositories` 提供；只有需要自定义查询时才编写仓储实现并继承
   `EfCoreRepository<TDbContext, TEntity, TKey>`。
3. 数据库提供程序由宿主项目决定，框架库不写死 `UseSqlServer` / `UseMySql`。
4. 迁移（Migrations）建议放在具体项目/模块的 EF Core 项目或独立的 `*.EntityFrameworkCore.DbMigrations` 项目中维护。
5. 若模块需要支持多种数据库，请为每种数据库建立独立的集成项目（如 `*.EntityFrameworkCore.SqlServer`、`*.MongoDB`）。
