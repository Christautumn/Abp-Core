using AbpCore.Framework.Localization;
using Volo.Abp.Application.Services;

namespace AbpCore.Framework;

/// <summary>
/// Base class for platform application services.
/// Application services orchestrate use cases and never return domain entities.
/// </summary>
public abstract class FrameworkAppService : ApplicationService
{
    protected FrameworkAppService()
    {
        LocalizationResource = typeof(FrameworkResource);
        ObjectMapperContext = typeof(AbpCoreFrameworkApplicationModule);
    }
}
