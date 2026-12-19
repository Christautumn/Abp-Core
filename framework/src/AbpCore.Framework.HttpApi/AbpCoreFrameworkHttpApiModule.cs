using AbpCore.Framework.Localization;
using Localization.Resources.AbpUi;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace AbpCore.Framework;

[DependsOn(
    typeof(AbpCoreFrameworkApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule)
)]
public class AbpCoreFrameworkHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(AbpCoreFrameworkHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<FrameworkResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
