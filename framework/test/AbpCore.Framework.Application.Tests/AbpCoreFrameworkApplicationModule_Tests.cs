using Shouldly;
using Xunit;

namespace AbpCore.Framework;

public class AbpCoreFrameworkApplicationModule_Tests : AbpCoreFrameworkApplicationTestBase
{
    [Fact]
    public void Application_Module_Should_Be_Loaded()
    {
        ServiceProvider.ShouldNotBeNull();
    }
}
