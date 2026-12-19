using Volo.Abp.Reflection;

namespace AbpCore.Framework.Permissions;

public static class FrameworkPermissions
{
    public const string GroupName = "Framework";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(FrameworkPermissions));
    }
}
