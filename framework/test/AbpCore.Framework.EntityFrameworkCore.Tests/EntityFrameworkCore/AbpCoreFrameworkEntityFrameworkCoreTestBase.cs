namespace AbpCore.Framework.EntityFrameworkCore;

/// <summary>
/// Base class for EF Core integration tests (SQLite in-memory).
/// </summary>
public abstract class AbpCoreFrameworkEntityFrameworkCoreTestBase
    : AbpCoreFrameworkTestBase<AbpCoreFrameworkEntityFrameworkCoreTestModule>
{
}
