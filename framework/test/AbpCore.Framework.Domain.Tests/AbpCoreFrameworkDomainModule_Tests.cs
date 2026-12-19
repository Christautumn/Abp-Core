using Shouldly;
using Xunit;

namespace AbpCore.Framework;

public class AbpCoreFrameworkDomainModule_Tests : AbpCoreFrameworkDomainTestBase
{
    [Fact]
    public void Domain_Module_Should_Be_Loaded()
    {
        ServiceProvider.ShouldNotBeNull();
    }
}
