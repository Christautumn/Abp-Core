using Volo.Abp.Modularity;

namespace AbpCore.Framework;

[DependsOn(
    typeof(AbpCoreFrameworkDomainModule),
    typeof(AbpCoreFrameworkTestBaseModule)
)]
public class AbpCoreFrameworkDomainTestModule : AbpModule
{
}
