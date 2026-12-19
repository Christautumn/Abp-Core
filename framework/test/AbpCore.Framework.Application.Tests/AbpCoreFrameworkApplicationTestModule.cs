using Volo.Abp.Modularity;

namespace AbpCore.Framework;

[DependsOn(
    typeof(AbpCoreFrameworkApplicationModule),
    typeof(AbpCoreFrameworkDomainTestModule)
)]
public class AbpCoreFrameworkApplicationTestModule : AbpModule
{
}
