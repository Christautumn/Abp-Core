# AbpCore.Framework.Application.Contracts

应用层契约层：供 API 层、客户端代理和其他消费方共享。只依赖 `Domain.Shared`。

## 推荐子目录（按需创建）

```text
<Feature>/
  I<Feature>AppService.cs        # 应用服务接口
  <Feature>Dto.cs                # 输入/输出 DTO
Permissions/                     # 权限常量与 PermissionDefinitionProvider
```

## 约定

1. 一个用例一个专用输入 DTO；不要复用输入 DTO 作为输出 DTO，也不要复用已有输入 DTO 充当另一个用例的输入。
2. DTO 只包含用例真正需要的属性；不要暴露实体或领域对象。
3. 输入 DTO 只做格式校验（DataAnnotations / `IValidatableObject`），不在 DTO 中写领域规则校验。
4. 权限常量集中定义在 `Permissions/`，权限显示名使用本地化资源。
5. 应用服务接口的方法命名遵循 ABP 自动 API 控制器约定：`GetAsync` / `GetListAsync` / `CreateAsync` / `UpdateAsync` / `DeleteAsync` 等。
6. 本层禁止依赖 `Application`、`Domain`、`EntityFrameworkCore`、`HttpApi` 或任何 UI 包。
