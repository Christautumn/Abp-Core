# 02 - DDD 设计与编码规则

本文档提炼自《Implementing Domain-Driven Design》（ABP 官方指南 PDF）与 ABP 官方 DDD 文档，
是所有业务模块与项目必须遵守的通用规则。

## 1. 两类业务逻辑：Domain Logic 与 Application Logic

PDF 第 95-107 页指出，业务逻辑分为两类，放置位置不同：

| 类型 | 含义 | 放置位置 | 示例 |
| --- | --- | --- | --- |
| 领域逻辑（Domain Logic） | 核心业务规则、不变量、跨聚合的一致性规则 | 实体/聚合根方法、领域服务、规约 | “已关闭的问题不能再打开”“不能把问题分配给超过 3 个未解决问题的人”“标题不能重复” |
| 应用逻辑（Application Logic） | 特定用例的编排与技术性关切 | 应用服务 | 授权 `[Authorize]`、获取当前用户、记录日志、发邮件、调用支付、开启 UnitOfWork、转换为 DTO |

判断练习（PDF 第 99-107 页）：

- 正确放在领域层：重复性检查等核心业务规则。
- 正确放在应用层：授权、当前用户/会话、日志、发送邮件/通知、支付等用例级操作。
- 错误放在领域层：领域服务里做授权、依赖 `ICurrentUser`、发邮件。
- 错误放在应用层：把核心业务规则（如“标题不能重复”）写成应用服务里的 if 判断；或者因为“现在只有一个调用方”而跳过领域层。
- 应用服务可以只做 CRUD 委托，不要为了简单 CRUD 硬造领域服务；只有存在领域规则或需要跨聚合/外部依赖时才创建领域服务。
- 不要设计返回 DTO 的领域服务；领域服务只处理领域对象与基本类型。DTO 转换属于应用层。
- 领域服务不强制定义接口；只有需要替换实现/单元测试 mock 时才提取接口。

## 2. 领域层构建块

### 2.1 实体与聚合根（Entity & Aggregate Root）

- 实体由唯一标识（Id）区分；两个 Id 相同的实体视为同一实体。
- 聚合是一组由聚合根（Aggregate Root）绑定在一起的实体与值对象；聚合根是唯一对外入口。
- **通过聚合根访问与修改聚合**：外部不能直接修改子实体集合，必须调用聚合根方法。
- **聚合之间只通过 ID 引用**：不要在 `Issue` 上添加 `Repository` 导航属性；需要时显式查询（PDF 第 35-36 页）。
- **聚合保持小**：大集合（通常 > 100-150 项）应考虑拆成独立聚合；避免一次加载/保存大量无关数据（PDF 第 37-41 页）。
- **聚合作为事务边界**：一次用例通常只修改一个聚合；跨聚合的强一致规则放到领域服务并在同一事务中处理。
- **可序列化**：聚合（含子集合）应可序列化/传输；关系型数据库下 EF 导航属性可以存在，但领域规则仍需遵守。
- **构造函数**：
  - 必填参数通过构造函数传入并校验（`Check.NotNullOrWhiteSpace` 等），保证创建出的实体始终处于有效状态。
  - 初始化子集合，避免使用集合时出现空引用。
  - 标识生成（如 `IGuidGenerator`）在构造函数内完成或由领域服务传入；避免依赖外部调用方赋值。
  - ORM 需要的空构造函数设为 `private`（`protected`）以防误用。
- **属性与方法**：
  - 属性 setter 使用 `private`/`protected`/`internal`；禁止公开 setter 导致绕过规则。
  - 用表达业务语义的方法改变状态：`Close()`、`ReOpen()`、`AddComment()`、`AssignTo()`；使用 `Add`/`Remove` 等方法维护子集合。
  - 成对状态（如 `IsClosed` 与 `CloseReason`）应一起修改，不提供独立 setter。
- **领域异常**：
  - 继承 `BusinessException`（或自定义子类，如 `IssueStateException`），使用常量错误码（如 `AbpCoreFrameworkErrorCodes.SomeRuleViolation`）而不是硬编码字符串。
  - 错误码对应的提示文本放在本地化 JSON 资源中；ABP 默认将 `BusinessException` 映射为 HTTP 403，其他未处理异常为 500。
  - 领域层不依赖 `IStringLocalizer`；只抛出带错误码的异常。
- **实体不要注入服务**（如 `IUserService`、启动服务、仓储）；需要外部服务或多个聚合的规则放到领域服务，或把外部结果作为参数传入实体方法。

### 2.2 值对象（Value Object）

- 没有独立标识，由属性值定义相等性；通常不可变。
- 优先使用 `record` / `record struct` 或 ABP 的 `ValueObject` 基类；适合 Address、Money、Email、DateRange 等概念。
- 值对象不暴露 setter；需要变化时返回新实例。

### 2.3 仓储（Repository）

- 仓储是对聚合的集合式接口，用于读写聚合；**接口定义在 Domain，实现在 Infrastructure（EF Core）**。
- **只为聚合根定义仓储**；子实体通过聚合根访问。
- **仓储不包含业务逻辑**：
  - 不要把“活跃问题”“可分配”等业务判断写进仓储方法（如 `GetActiveIssuesAsync`）。
  - 业务查询条件使用规约（Specification）组合，或由应用服务/领域服务基于规约查询。
- 仓储接口尽量不暴露 ORM 类型（`IQueryable`、`DbSet`、`DbContext`）；保持数据库无关。
- 通用仓储使用 ABP 的 `IRepository<TEntity, TKey>`；自定义方法放在自定义接口中：
  ```csharp
  public interface IIssueRepository : IRepository<Issue, Guid>
  {
      Task<List<Issue>> GetListAsync(Specification<Issue> specification);
  }
  ```
- 使用异步方法（`Async` 后缀）；EF Core 下默认仓储支持 `IQueryable` 扩展，但领域/应用层优先通过接口和规约表达查询。
- 从仓储获取聚合时，应包含完成用例所需的子集合（EF Core 可通过 `includeDetails` 或显式 `Include` 配置）。

### 2.4 规约（Specification）

- 规约是一个命名的、可复用的、可组合的查询条件对象；封装隐式业务规则。
- 继承 `Specification<TEntity>`，实现 `ToExpression()`；提供 `IsSatisfiedBy(entity)`。
- 例：`InactiveIssueSpecification` 表达“未关闭、已分配给某人、30 天前创建且最近 30 天无评论”。
- 可组合：`spec1.And(spec2)`、`spec1.Or(spec2)`、`!spec`。
- 仓储接受规约，避免为每个查询条件增加一个方法。
- 使用时可在实体上暴露 `IsActive(IClock?)`? 不需要：调用方构造规约并调用 `IsSatisfiedBy(entity)`。

### 2.5 领域服务（Domain Service）

- 无状态服务；当业务规则涉及**多个聚合**、**需要外部服务**、或不便放在单个实体内时使用。
- 依赖仓储接口、其他领域服务或领域基础设施接口（不是应用服务）。
- 方法接收/返回领域对象与基本类型，不接收/返回 DTO。
- 命名建议使用 `Manager` 后缀（如 `IssueManager`）；不需要强制接口，除非确实需要替换实现。
- 当领域服务需要修改另一个聚合的状态且该属性不能被外部直接 set 时，可将其 setter 设为 `internal`（同程序集可见），由领域服务负责；
  这是 ABP 推荐的有意权衡（PDF 第 67-68 页）。
- 领域服务不负责数据库保存（除非职责要求）；保存由应用服务（UnitOfWork 结束时）完成，避免重复数据库往返。用于强制规则时可返回新对象且不保存，由应用服务保存（PDF 第 87-90 页）。
- 领域服务不做授权、不读当前用户、不发邮件、不记应用日志——这些属于应用层。

### 2.6 领域事件（Domain Event）

- 当某个领域事件发生后，需要以松耦合方式通知其他服务/模块时使用。
- 通过 ABP 的本地事件总线（进程内）或分布式事件总线（微服务）发布；事件类型命名使用过去式（如 `IssueAssignedEvent`）。
- 领域事件处理器不得改变触发事件的聚合的不变量；跨聚合后续处理放在事件处理器或应用层流程中。

## 3. 应用层构建块

### 3.1 应用服务（Application Service）

- 无状态；实现用例；是应用层对外的门面。
- 使用依赖注入获取仓储、领域服务、领域对象；不要直接 `new` 基础设施依赖。
- 典型步骤（PDF 第 69、72 页）：
  1. 从仓储获取领域对象；
  2. 调用领域对象/领域服务的业务方法完成操作；
  3. 更新/保存变更（EF Core 有变更跟踪时，保存不是必须的；显式调用 `UpdateAsync`/`InsertAsync` 更利于数据库无关）；
  4. 将结果映射为 DTO 返回。
- 返回 DTO，不返回实体或领域对象。
- 不验证参数基础格式以外的业务规则（领域规则由领域对象抛出领域异常）。
- 授权在应用层通过 `[Authorize(...)]` 或 `IAuthorizationService` 完成；不要在领域层授权。
- 应用服务通常由 UnitOfWork 自动包裹（ABP 默认对应用服务方法开启 UoW）；跨多个应用服务调用的操作应显式使用 UoW。
- 应用服务方法应可被自动 API 控制器识别并按约定暴露。
- 不要将 DTO 传给领域服务；在应用层解包为领域参数。
- 一个输入 DTO 尽量只服务一个用例（见下文 DTO 规则）。

### 3.2 DTO（Data Transfer Object）

- 纯数据对象，可序列化；默认有无参构造函数（record 或 `{ get; set; }` 属性）。
- 不包含业务逻辑；不继承实体/领域对象。
- **输入与输出 DTO 分离**：
  - 输入 DTO 只包含用例需要的属性；不要定义未被使用的属性（如 `Id`、`CreationTime`）。
  - 不要复用同一个 DTO 同时作为输入和输出；不要继承另一个输入 DTO 来“省事”（耦合大于复用）。
  - 输出 DTO 可按需包含更多展示字段（考虑安全与权限），但保持最小必要。
  - 查询列表/详情可复用同一个输出 DTO（例如 `GetAsync` 与 `GetListAsync` 返回同一 `UserDto`）；创建/更新也可返回该 DTO。
- 输入 DTO 只做**格式校验**：DataAnnotations（`[Required]`、`[StringLength]`、`[Range]`、`[EmailAddress]`）或 `IValidatableObject`；
  复杂校验规则可集成 FluentValidation。校验失败时 ABP 返回 HTTP 400。
- 不要把领域校验（如用户名唯一性）写进 DTO 校验。
- 命名：输入使用 `CreateXxxDto` / `UpdateXxxDto` / `XxxInput`；输出使用 `XxxDto`；列表使用 `PagedResultDto<XxxDto>`。

### 3.3 对象映射

- 使用 Mapperly（ABP 10 官方模板推荐）或手动映射，映射类放在 Application 层。
- **禁止使用自动对象映射将输入 DTO 直接映射为实体**：
  - 实体应通过构造函数与业务方法创建/修改，保证不变量；
  - 输入数据需要校验，映射器容易绕过构造函数与私有 setter；
  - 业务代码应显式、可读。
- 允许从实体映射到输出 DTO（只读方向）。

### 3.4 Unit of Work（UoW）

- 一个用例是一个原子工作单元；成功提交，失败回滚。
- 应用服务方法默认自动开启 UoW；通过仓储操作多个聚合时在同一事务内完成。
- 需要手动控制事务时使用 `IUnitOfWorkManager.Begin(...)`。
- 不要在一次业务操作中多次调用 `SaveChanges`/`UpdateAsync` 造成多次数据库往返或破坏原子性。

## 4. 业务规则快速决策表

| 场景 | 放哪里 |
| --- | --- |
| “已关闭的问题不能重新打开” | 实体方法（`Issue.ReOpen`） |
| “同一用户未解决问题不能超过 3 个” | 实体方法 + 外部查询参数，或领域服务 |
| “同一仓库中 Issue 标题不能重复” | 领域服务（`IssueManager.CreateAsync`），必要时将构造函数设为 internal |
| “只有管理员能关闭问题” | 应用服务 `[Authorize]` |
| “创建组织时记录操作人并发送邮件” | 应用服务（当前用户、日志、邮件、支付等） |
| “创建组织不支付” 的多种入口 | 支付属于应用逻辑；领域服务只负责“创建有效组织” |
| 简单 CRUD（无领域规则） | 应用服务直接调用仓储 |
| 跨多个聚合的规则 | 领域服务（同一 UoW 内） |

## 5. 多应用层（可选）

当同一领域需要服务多个客户端（如管理后台 API、公开 API、第三方开放 API、后台任务）且它们权限、校验、用例不同，可拆分应用层：

```text
IssueTracking.Domain
IssueTracking.Admin.Application / .Application.Contracts
IssueTracking.Public.Application / .Application.Contracts
IssueTracking.ThirdParty.Application / .Application.Contracts
```

- 复用同一个 Domain 层；
- 每个应用层有独立的 `HttpApi` 与宿主，或由宿主分别配置自动控制器根路径；
- 避免把不同客户端的所有逻辑混在同一个应用服务中导致 if/else 膨胀。

## 6. 参考章节（PDF）

- 构建块总览：第 9-14 页
- .NET 解决方案分层与依赖：第 15-27 页
- 聚合 / 聚合根规则：第 30-51 页
- 仓储：第 52-62 页
- 规约：第 57-62 页
- 领域服务：第 63-68 页
- 应用服务：第 69-70 页
- DTO：第 70-80 页
- 实体创建与更新用例：第 81-94 页
- 领域逻辑 vs 应用逻辑：第 95-107 页
