using AbpCore.Framework.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace AbpCore.Framework.Permissions;

public class FrameworkPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(FrameworkPermissions.GroupName, L("Permission:Framework"));

        // 在此注册平台级权限：
        // group.AddPermission(FrameworkPermissions.SomePermission, L("Permission:SomePermission"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<FrameworkResource>(name);
    }
}
