# AbpCore.Framework.Application

应用层实现：编排领域对象完成用例。依赖 `Domain` 与 `Application.Contracts`。

## 推荐子目录（按需创建）

```text
<Feature>/
  <Feature>AppService.cs         # 实现 I<Feature>AppService，继承 FrameworkAppService
  <Feature>ApplicationMappers.cs # 可选：按功能拆分的 Mapperly 映射
```

## 职责与边界

1. 应用服务方法通常三步：读取/加载领域对象 → 调用领域对象/领域服务完成业务操作 → 保存变更并返回 DTO。
2. 永远返回 DTO，不返回实体、领域对象或 `IQueryable`。
3. 授权、当前用户、日志、发送邮件/通知、调用外部服务等用例级逻辑放在应用层（使用 `[Authorize]` 等）。
4. 核心业务规则（聚合不变量、跨聚合同一性规则）不要写在应用层，放在实体方法或领域服务中。
5. 不要为简单 CRUD 强行创建领域服务；应用服务可直接使用仓储完成无领域规则的用例。
6. 输入 DTO 不要通过对象映射直接转换为实体；实体的创建与修改必须走构造函数和业务方法。
7. 不要用魔法字符串：错误码、权限名、设置名集中定义为常量。
