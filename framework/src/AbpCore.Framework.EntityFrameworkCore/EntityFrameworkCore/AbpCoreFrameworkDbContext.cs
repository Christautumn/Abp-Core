using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace AbpCore.Framework.EntityFrameworkCore;

[ConnectionStringName(FrameworkDbProperties.ConnectionStringName)]
public class AbpCoreFrameworkDbContext : AbpDbContext<AbpCoreFrameworkDbContext>
{
    /* 在此添加平台级聚合根的 DbSet：
     * public DbSet<Question> Questions { get; set; }
     */

    public AbpCoreFrameworkDbContext(DbContextOptions<AbpCoreFrameworkDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureFramework();
    }
}
