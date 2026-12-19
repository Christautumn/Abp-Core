using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Application;
using Volo.Abp.Mapperly;
using Volo.Abp.Modularity;

namespace AbpCore.Framework;

[DependsOn(
    typeof(AbpCoreFrameworkDomainModule),
    typeof(AbpCoreFrameworkApplicationContractsModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpMapperlyModule)
)]
public class AbpCoreFrameworkApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMapperlyObjectMapper<AbpCoreFrameworkApplicationModule>();
    }
}
