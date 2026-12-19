# AbpCore.Framework.Domain.Shared

平台级 `Domain.Shared` 层，所有其他层（直接或间接）都会引用本项目。

## 允许存放的内容

- 常量（如长度限制、默认值）
- 枚举
- 错误码（`AbpCoreFrameworkErrorCodes`）
- 本地化资源（`Localization/Framework/*.json`）
- 跨层共享的值类型/标记接口
- 不依赖具体业务的基础抽象

## 禁止存放的内容

- 实体、聚合根、仓储接口、领域服务
- 应用服务、DTO
- 任何对 EF Core / ASP.NET Core / 具体数据库的引用

## 依赖规则

- 不依赖解决方案中的任何其他项目
- 只依赖 ABP 的 `Domain.Shared` / `Validation` 等基础包
