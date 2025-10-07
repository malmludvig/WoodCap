using WoodCap.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace WoodCap.Permissions;

public class WoodCapPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(WoodCapPermissions.GroupName);


        var booksPermission = myGroup.AddPermission(WoodCapPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(WoodCapPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(WoodCapPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(WoodCapPermissions.Books.Delete, L("Permission:Books.Delete"));

        //Define your own permissions here. Example:
        //myGroup.AddPermission(WoodCapPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<WoodCapResource>(name);
    }
}
