# AbpCore.Framework.Domain

平台级领域层，业务规则与领域模型的归属地。本层只依赖 `AbpCore.Framework.Domain.Shared`。

## 推荐子目录（按需创建）

```text
Entities/          # 实体与聚合根（优先直接继承 ABP 的 Entity/AggregateRoot/FullAuditedAggregateRoot）
ValueObjects/      # 值对象（优先使用 record / ValueObject 基类）
Repositories/      # 仓储接口（只针对聚合根）
DomainServices/    # 跨聚合或需要外部依赖的领域逻辑
Specifications/    # 可复用的查询规约
Events/            # 领域事件
Settings/          # SettingDefinition
```

## 必须遵守的规则（来自 DDD 指南与 ABP 最佳实践）

1. 聚合根负责维护自身及子实体的一致性；外部只能通过聚合根修改聚合内部状态。
2. 聚合之间只通过 ID 引用，不添加跨聚合导航属性。
3. 聚合保持小而内聚；一个聚合通常对应一个事务边界。
4. 实体构造函数校验并初始化必填参数；属性 setter 使用 `private`/`protected`/`internal`，
   通过表达业务语义的方法修改状态。
5. 业务规则违反时抛出继承自 `BusinessException` 的领域异常，使用 `AbpCoreFrameworkErrorCodes` 中的错误码并配套本地化文本。
6. 实体不要注入应用服务或仓储；需要外部依赖或跨聚合的业务规则放在 Domain Service。
7. 仓储接口定义在本层，实现放在基础设施层（如 `*.EntityFrameworkCore`）；仓储中不写业务规则。
8. 领域层不得引用 EF Core、ASP.NET Core 或任何应用层/表示层项目。
