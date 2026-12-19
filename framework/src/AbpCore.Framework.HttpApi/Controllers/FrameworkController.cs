using AbpCore.Framework.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace AbpCore.Framework.Controllers;

/// <summary>
/// Base class for custom API controllers.
/// Prefer ABP Auto API Controllers; only create controllers when routes or
/// HTTP-specific behavior must be customized.
/// </summary>
public abstract class FrameworkController : AbpControllerBase
{
    protected FrameworkController()
    {
        LocalizationResource = typeof(FrameworkResource);
    }
}
