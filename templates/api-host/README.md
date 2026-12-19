# 纯 API 宿主标准结构（`*.HttpApi.Host`）

`*.HttpApi.Host` 是具体部署单元的**组合根**，只负责组装模块、配置基础设施与暴露 HTTP API，
不包含业务逻辑。它是项目级项目，不属于 `framework/` 平台核心。

## 1. 项目依赖

最小依赖（以 `acme-ordering` 项目为例）：

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <RootNamespace>Acme.Ordering</RootNamespace>
  </PropertyGroup>

  <ItemGroup>
    <!-- 宿主基础设施 -->
    <PackageReference Include="Serilog.AspNetCore" Version="9.0.0" />
    <PackageReference Include="Serilog.Sinks.Async" Version="2.1.0" />
    <PackageReference Include="Volo.Abp.Autofac" Version="10.7.1" />
    <PackageReference Include="Volo.Abp.AspNetCore.Serilog" Version="10.7.1" />
    <PackageReference Include="Volo.Abp.AspNetCore.Authentication.JwtBearer" Version="10.7.1" />
    <PackageReference Include="Volo.Abp.Swashbuckle" Version="10.7.1" />
  </ItemGroup>

  <ItemGroup>
    <!-- 项目实现层与模块 -->
    <ProjectReference Include="..\Acme.Ordering.HttpApi\Acme.Ordering.HttpApi.csproj" />
    <ProjectReference Include="..\Acme.Ordering.Application\Acme.Ordering.Application.csproj" />
    <ProjectReference Include="..\Acme.Ordering.EntityFrameworkCore\Acme.Ordering.EntityFrameworkCore.csproj" />
    <!-- 以及所需的模块 HttpApi / Application / EntityFrameworkCore 项目 -->
  </ItemGroup>
</Project>
```

禁止引用任何 MVC UI / Blazor / 主题 / Razor Pages 包（例如 `Volo.Abp.AspNetCore.Mvc.UI.*`、`Volo.Abp.Account.Web.OpenIddict` 的页面包、LeptonX 等）。

## 2. 目录结构

```text
Acme.Ordering.HttpApi.Host/
├── Program.cs
├── AcmeOrderingHttpApiHostModule.cs
├── Controllers/
│   └── HomeController.cs          # 可选：/ 重定向到 /swagger
├── appsettings.json
├── appsettings.Development.json
├── appsettings.secrets.json       # gitignored，不放敏感信息到仓库
└── Properties/launchSettings.json
```

## 3. `Program.cs` 标准模式

```csharp
using Serilog;
using Serilog.Events;

namespace Acme.Ordering;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
#if DEBUG
            .MinimumLevel.Debug()
#else
            .MinimumLevel.Information()
#endif
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Async(c => c.File("Logs/logs.txt"))
            .WriteTo.Async(c => c.Console())
            .CreateLogger();

        try
        {
            Log.Information("Starting HttpApi.Host.");
            var builder = WebApplication.CreateBuilder(args);
            builder.Host.AddAppSettingsSecretsJson()
                .UseAutofac()
                .UseSerilog();

            await builder.AddApplicationAsync<AcmeOrderingHttpApiHostModule>();
            var app = builder.Build();
            await app.InitializeApplicationAsync();
            await app.RunAsync();
            return 0;
        }
        catch (Exception ex) when (ex is not HostAbortedException)
        {
            Log.Fatal(ex, "Host terminated unexpectedly!");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
```

## 4. Host Module 标准职责

```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Volo.Abp;
using Volo.Abp.AspNetCore.Authentication.JwtBearer;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Serilog;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;
using Volo.Abp.Security.Claims;
using Volo.Abp.Swashbuckle;

namespace Acme.Ordering;

[DependsOn(
    typeof(AcmeOrderingHttpApiModule),
    typeof(AcmeOrderingApplicationModule),
    typeof(AcmeOrderingEntityFrameworkCoreModule),
    typeof(AbpAutofacModule),
    typeof(AbpAspNetCoreAuthenticationJwtBearerModule),
    typeof(AbpAspNetCoreSerilogModule),
    typeof(AbpSwashbuckleModule)
)]
public class AcmeOrderingHttpApiHostModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        ConfigureConventionalControllers();
        ConfigureAuthentication(context, configuration);
        ConfigureCors(context, configuration);
        ConfigureSwaggerServices(context, configuration);
        // 需要时：ConfigureVirtualFileSystem、ConfigureMultiTenancy、HealthChecks 等
    }

    private void ConfigureConventionalControllers()
    {
        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(typeof(AcmeOrderingApplicationModule).Assembly);
            // 其他 Application 程序集或模块也在此添加 Create(...)
        });
    }

    private void ConfigureAuthentication(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddAbpJwtBearer(options =>
            {
                options.Authority = configuration["AuthServer:Authority"];
                options.RequireHttpsMetadata = configuration.GetValue<bool>("AuthServer:RequireHttpsMetadata");
                options.Audience = configuration["AuthServer:Audience"];
            });

        context.Services.Configure<AbpClaimsPrincipalFactoryOptions>(options =>
        {
            options.IsDynamicClaimsEnabled = true;
        });
    }

    private void ConfigureCors(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder
                    .WithOrigins(configuration["App:CorsOrigins"]?
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(o => o.RemovePostFix("/"))
                        .ToArray() ?? Array.Empty<string>())
                    .WithAbpExposedHeaders()
                    .SetIsOriginAllowedToAllowWildcardSubdomains()
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
    }

    private static void ConfigureSwaggerServices(ServiceConfigurationContext context, IConfiguration configuration)
    {
        var authority = configuration["AuthServer:Authority"];
        if (!string.IsNullOrWhiteSpace(authority))
        {
            context.Services.AddAbpSwaggerGenWithOAuth(
                authority,
                new Dictionary<string, string> { { "Ordering", "Ordering API" } },
                options =>
                {
                    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Ordering API", Version = "v1" });
                    options.DocInclusionPredicate((_, _) => true);
                    options.CustomSchemaIds(type => type.FullName);
                });
        }
        else
        {
            context.Services.AddAbpSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Ordering API", Version = "v1" });
                options.DocInclusionPredicate((_, _) => true);
                options.CustomSchemaIds(type => type.FullName);
            });
        }
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var env = context.GetEnvironment();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseAbpRequestLocalization();
        app.UseCorrelationId();
        app.UseRouting();
        app.UseCors();
        app.UseAuthentication();

        // 启用多租户时：
        // app.UseMultiTenancy();

        app.UseUnitOfWork();
        app.UseDynamicClaims();
        app.UseAuthorization();

        app.UseSwagger();
        app.UseAbpSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Ordering API");

            var configuration = context.ServiceProvider.GetRequiredService<IConfiguration>();
            if (!string.IsNullOrWhiteSpace(configuration["AuthServer:Authority"]))
            {
                options.OAuthClientId(configuration["AuthServer:SwaggerClientId"]);
                options.OAuthScopes(configuration["AuthServer:SwaggerScopes"] ?? "Ordering");
            }
        });

        app.UseAuditing();
        app.UseAbpSerilogEnrichers();
        app.UseConfiguredEndpoints();
    }
}
```

> `JwtBearerDefaults` 与 `AddAbpJwtBearer` 来自 `Volo.Abp.AspNetCore.Authentication.JwtBearer` / `Microsoft.AspNetCore.Authentication.JwtBearer`；
> 实际项目按所选认证方案调整，但保持“纯 API、无内嵌登录 UI”的原则。

## 5. 标准中间件顺序

见 `docs/03-api-conventions.md` 第 6 节，务必保持：
本地化 → CorrelationId → Routing → CORS → Authentication →（MultiTenancy）→ UnitOfWork → DynamicClaims → Authorization → Swagger → Auditing → Serilog → Endpoints。

## 6. 配置文件示例

```json
{
  "App": {
    "SelfUrl": "https://localhost:44300",
    "CorsOrigins": "https://*.example.com,http://localhost:3000"
  },
  "ConnectionStrings": {
    "Default": "Server=localhost;Database=Ordering;User Id=sa;Password=Your_password123;TrustServerCertificate=True"
  },
  "AuthServer": {
    "Authority": "https://localhost:44399",
    "RequireHttpsMetadata": true,
    "Audience": "Ordering",
    "SwaggerClientId": "Ordering_Swagger",
    "SwaggerScopes": "Ordering"
  },
  "StringEncryption": {
    "DefaultPassPhrase": "change-me-in-secrets"
  }
}
```

- 开发环境可把 `RequireHttpsMetadata` 设为 `false`（仅限本地 http 认证服务）。
- 密码、PassPhrase、生产连接字符串使用环境变量或 `appsettings.secrets.json`。

## 7. 宿主检查清单

- [ ] 无任何 UI 包/页面/主题引用。
- [ ] `ConventionalControllers.Create` 覆盖了所有需要暴露的 Application 程序集。
- [ ] 认证、CORS、Swagger、日志、本地化、UoW、审计、异常处理均已配置。
- [ ] 配置来自 `appsettings` + 环境变量，敏感信息不入库。
- [ ] 健康检查（`/health`）可按部署需要添加。
- [ ] 宿主未注入 `DbContext`/仓储写业务代码。
