namespace AbpCore.Framework;

/// <summary>
/// Database naming properties for the platform framework.
/// Hosts may override the table prefix and schema at startup.
/// </summary>
public static class FrameworkDbProperties
{
    public static string DbTablePrefix { get; set; } = "Framework";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "Default";
}
