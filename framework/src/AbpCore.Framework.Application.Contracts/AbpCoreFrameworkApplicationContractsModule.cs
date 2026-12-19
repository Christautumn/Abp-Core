using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.Modularity;

namespace AbpCore.Framework;

[DependsOn(
    typeof(AbpCoreFrameworkDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
)]
public class AbpCoreFrameworkApplicationContractsModule : AbpModule
{
}
