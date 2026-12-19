using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;

namespace AbpCore.Framework;

[DependsOn(
    typeof(AbpCoreFrameworkApplicationContractsModule),
    typeof(AbpHttpClientModule)
)]
public class AbpCoreFrameworkHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(AbpCoreFrameworkApplicationContractsModule).Assembly,
            FrameworkRemoteServiceConsts.RemoteServiceName
        );
    }
}
