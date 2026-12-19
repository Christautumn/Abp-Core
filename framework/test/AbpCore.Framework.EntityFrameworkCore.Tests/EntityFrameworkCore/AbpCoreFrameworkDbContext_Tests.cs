using AbpCore.Framework.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Volo.Abp.EntityFrameworkCore;
using Xunit;

namespace AbpCore.Framework.EntityFrameworkCore;

public class AbpCoreFrameworkDbContext_Tests : AbpCoreFrameworkEntityFrameworkCoreTestBase
{
    [Fact]
    public void DbContext_Provider_Should_Be_Resolved()
    {
        using var scope = ServiceProvider.CreateScope();
        var provider = scope.ServiceProvider.GetService<IDbContextProvider<AbpCoreFrameworkDbContext>>();

        provider.ShouldNotBeNull();
    }
}
