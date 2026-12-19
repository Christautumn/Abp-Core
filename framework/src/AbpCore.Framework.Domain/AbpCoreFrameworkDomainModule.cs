using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace AbpCore.Framework;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(AbpCoreFrameworkDomainSharedModule)
)]
public class AbpCoreFrameworkDomainModule : AbpModule
{
}
