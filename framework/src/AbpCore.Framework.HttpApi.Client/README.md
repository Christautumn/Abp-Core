# AbpCore.Framework.HttpApi.Client

HTTP API 客户端代理层：让其他 .NET 服务通过动态客户端代理调用本平台/模块的 HTTP API。只依赖 `Application.Contracts`。

## 使用场景

- 微服务拆分为服务后，服务之间通过 HTTP 调用。
- 其他 .NET 应用消费本 API，而不需要手写 HTTP 客户端。

## 约定

1. 使用 ABP 动态 C# 客户端代理：`context.Services.AddHttpClientProxies(...)`。
2. 远程服务名统一定义在 `*RemoteServiceConsts`。
3. 不依赖 `Application`、`Domain`、`EntityFrameworkCore` 或任何 UI 包。
4. 若平台/项目不需要 C# 客户端代理，可按 ABP 建议移除本项目及引用。
