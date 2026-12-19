using AbpCore.Framework.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace AbpCore.Framework;

[DependsOn(
    typeof(AbpCoreFrameworkDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class AbpCoreFrameworkEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<AbpCoreFrameworkDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);
        });

        // 数据库提供程序（SqlServer / Npgsql / MySql / Sqlite）由宿主项目统一选择，
        // 例如：Configure<AbpDbContextOptions>(options => options.UseSqlServer());
    }
}
