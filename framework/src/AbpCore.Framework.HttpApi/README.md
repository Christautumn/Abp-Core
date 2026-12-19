# AbpCore.Framework.HttpApi

HTTP API 层（纯 API，不含任何 UI）。只依赖 `Application.Contracts`，不依赖 `Application` 或 `EntityFrameworkCore`。

## 约定

1. 优先使用 ABP 自动 API 控制器（Auto API Controllers），在宿主模块中通过
   `AbpAspNetCoreMvcOptions.ConventionalControllers.Create(...)` 暴露应用服务。
2. 只有在需要自定义路由、HTTP 方法、状态码或非应用服务端点时，才编写显式 Controller，并继承 `FrameworkController`。
3. Controller 只做请求转发与 HTTP 细节配置，不写业务逻辑。
4. 禁止引入任何 UI 包（MVC UI、Blazor、主题、Razor Pages 等）。
