using Microsoft.EntityFrameworkCore;
using Volo.Abp;

namespace AbpCore.Framework.EntityFrameworkCore;

public static class AbpCoreFrameworkDbContextModelCreatingExtensions
{
    public static void ConfigureFramework(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        /* 在此配置平台级实体映射：
        builder.Entity<SomeEntity>(b =>
        {
            b.ToTable(FrameworkDbProperties.DbTablePrefix + "SomeEntities", FrameworkDbProperties.DbSchema);
            b.ConfigureByConvention();
        });
        */
    }
}
