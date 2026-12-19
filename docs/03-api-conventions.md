# 03 - 纯 API 设计约定

本框架所有项目都是纯 API 项目（无前端）。本文档约定 HTTP API 层与宿主的通用做法。

## 1. API 分层

```text
*.HttpApi.Host（ASP.NET Core 宿主：中间件、认证、Swagger、CORS、日志、配置）
        │
        ▼
*.HttpApi（自动 API 控制器 / 少量显式 Controller）
        │  只依赖 Application.Contracts
        ▼
*.Application（用例编排、授权、DTO 映射）
```

- `HttpApi` 工程只放 Controller 与 HTTP 相关配置；业务逻辑、授权判断不在 Controller 中实现。
- Host 工程是组合根：引用 `HttpApi`、`Application`、`EntityFrameworkCore` 及所需模块，不写业务代码。

## 2. 优先使用自动 API 控制器

ABP 可以根据应用服务接口自动生成 API Controller，绝大多数情况无需手写 Controller。

在宿主模块中配置：

```csharp
Configure<AbpAspNetCoreMvcOptions>(options =>
{
    options.ConventionalControllers.Create(typeof(YourApplicationModule).Assembly, opts =>
    {
        opts.RootPath = "app"; // 默认值；可按项目/模块调整
    });
});
```

### 2.1 路由规则（官方约定）

默认路由：`/api/{RootPath}/{service-name-kebab}/{action}`

| 应用服务方法 | HTTP 方法 | 路由示例如 (`RootPath = app`) |
| --- | --- | --- |
| `GetAsync(Guid id)` | GET | `/api/app/book/{id}` |
| `GetListAsync()` | GET | `/api/app/book` |
| `CreateAsync(CreateBookDto input)` | POST | `/api/app/book` |
| `UpdateAsync(Guid id, UpdateBookDto input)` | PUT | `/api/app/book/{id}` |
| `DeleteAsync(Guid id)` | DELETE | `/api/app/book/{id}` |
| `GetEditorsAsync(Guid id)` | GET | `/api/app/book/{id}/editors` |
| `CreateEditorAsync(Guid id, CreateEditorDto input)` | POST | `/api/app/book/{id}/editor` |

规则要点：

- 服务名去掉 `AppService` / `ApplicationService` / `Service` 后缀并转 kebab-case。
- 方法名去除 `Async` 后缀与前缀（`Get`、`GetList`、`GetAll`、`Create`、`Add`、`Insert`、`Post`、`Update`、`Put`、`Delete`、`Remove`、`Patch`）后转 kebab-case 作为 action；空前缀不再追加 action。
- 带 `id` 参数时自动追加 `/{id}`；其他以 `Id` 结尾的参数作为末尾路由段（如 `/phoneId`）。
- HTTP 方法前缀映射：`Get*` → GET；`Create/Add/Insert/Post*` → POST；`Update/Put*` → PUT；`Delete/Remove*` → DELETE；`Patch*` → PATCH；其他默认 POST。
- 可用标准 `[HttpGet]`、`[HttpPost]`、`[Route]` 等特性覆盖个别方法。
- 可通过 `opts.RootPath`、`UrlControllerNameNormalizer`、`UrlActionNameNormalizer` 定制路由。

### 2.2 何时手写 Controller

仅在以下情况编写显式 Controller（继承模块/框架的 Controller 基类）：

- 端点不属于标准应用服务用例（如文件下载/上传流、Webhook 回调、OData 等）；
- 需要特殊 HTTP 语义（自定义状态码、Header、流式响应）；
- 需要代理/转发到外部服务。

手写 Controller 仍应保持“薄”，只做参数转交与 HTTP 协议适配。

## 3. 请求与响应模型

- 统一使用 DTO 作为输入与输出；不暴露实体。
- 输入校验：DataAnnotations / `IValidatableObject` 在 DTO 上声明，ABP 自动校验失败返回 HTTP 400（`AbpValidationException`）。
- 列表查询使用 ABP 的 `PagedAndSortedResultRequestDto`（或自定义继承）与 `PagedResultDto<T>`，返回 `items` 与 `totalCount`。
- 所有应用服务方法使用异步（`Async` 后缀）；支持 `CancellationToken` 的参数可以显式传递。
- JSON 序列化遵循 ABP/ASP.NET Core 默认 camelCase；时间统一使用 UTC（EF/ABP 审计字段默认 UTC）。

## 4. 错误处理与状态码

- 业务规则失败：在领域层抛出 `BusinessException` 子类（带错误码常量），ABP 自动转换为 HTTP 403；
  如需不同语义可使用 `AbpAuthorizationException`、`EntityNotFoundException`（404）或自定义异常映射。
- 参数校验失败：HTTP 400。
- 未认证：401；无权限：403；资源不存在：404（`EntityNotFoundException`）；未处理异常：500。
- 错误响应遵循 ABP 标准 `RemoteServiceErrorResponse` 结构，包含 `error.code`、`error.message`、`error.details`。
- 错误码常量集中于 `Domain.Shared` 的错误码类，本地化文本放入对应模块的 `Localization/*.json`，禁止硬编码面向用户的字符串。

## 5. 认证与授权

- 纯 API 宿主采用 JWT Bearer 认证（`Volo.Abp.AspNetCore.Authentication.JwtBearer`），
  通过配置对接外部/独立认证服务（`AuthServer:Authority`、`RequireHttpsMetadata`、`Audience`）。
- 不在纯 API 宿主中引入登录页面、Razor Pages、MVC UI 主题或 Blazor 组件。
- 授权声明放在**应用服务**（`[Authorize]` / `[Authorize(PermissionName)]`），而非领域层或仅靠 Controller。
- 权限常量与定义放在 `Application.Contracts/Permissions`，权限显示名使用本地化资源。
- Swagger UI 可配置 OAuth2/OIDC 授权（`AddAbpSwaggerGenWithOAuth`）以便调试受保护接口；
  若未配置认证服务，可使用 `AddAbpSwaggerGen` 的基础 Swagger 文档。

## 6. 纯 API 宿主标准配置

`*.HttpApi.Host` 应包含并仅包含以下职责（标准结构见 `templates/api-host/README.md`）：

1. **模块依赖声明**：`[DependsOn]` 声明 HttpApi、Application、EntityFrameworkCore、Autofac、Serilog、Swashbuckle、JwtBearer 等。
2. **自动 API 控制器配置**：为各 Application 程序集调用 `ConventionalControllers.Create(...)`。
3. **认证**：`AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddAbpJwtBearer(...)`；启用动态 Claims。
4. **Swagger**：`AddAbpSwaggerGen` / `AddAbpSwaggerGenWithOAuth` + `UseSwagger` / `UseAbpSwaggerUI`。
5. **CORS**：从配置读取 `App:CorsOrigins`，调用 `WithAbpExposedHeaders()`。
6. **日志**：Serilog（控制台 + 文件），`UseAbpSerilogEnrichers()`。
7. **本地化**：`UseAbpRequestLocalization()`。
8. **中间件管道顺序**（官方推荐）：
   ```csharp
   app.UseAbpRequestLocalization();
   app.UseCorrelationId();
   app.UseRouting();
   app.UseCors();
   app.UseAuthentication();
   // 多租户启用时：app.UseMultiTenancy();
   app.UseUnitOfWork();
   app.UseDynamicClaims();
   app.UseAuthorization();
   app.UseSwagger();
   app.UseAbpSwaggerUI(...);
   app.UseAuditing();
   app.UseAbpSerilogEnrichers();
   app.UseConfiguredEndpoints();
   ```
9. **配置**：`appsettings.json` 仅放非敏感配置；连接字符串与密钥通过环境变量、Secret Manager 或 `appsettings.secrets.json`（已 gitignore）提供。
10. **健康检查**：可添加 `/health` 端点用于容器/K8s 探针；不放入业务逻辑。

## 7. API 版本与根路径

- 平台默认使用 ABP 自动控制器根路径 `/api/app/`；当同一宿主暴露多个模块/客户端 API 时，可通过 `RootPath` 区分（如 `admin`、`public`、`v1`）。
- 如需正式 API 版本化，可在 Host 层引入 ASP.NET Core API Versioning 并在 Controller/自动控制器配置中统一约定版本；版本策略在具体项目文档中固定，不在平台框架中强制。

## 8. 禁止事项

- 禁止在纯 API 项目中添加 `*.Web`、Blazor、MVC UI、主题、Razor Pages 等项目或包。
- 禁止 Controller 直接注入 `DbContext` 或仓储（应通过应用服务）。
- 禁止在 Host 的 `Program.cs` / Host Module 中编写业务规则。
- 禁止将实体直接作为 API 返回值。
- 禁止忽略授权：新增应用服务方法时明确是否需要 `[Authorize]`。
