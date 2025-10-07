using WoodCap.Localization;
using Volo.Abp.AspNetCore.Components;

namespace WoodCap;

public abstract class WoodCapComponentBase : AbpComponentBase
{
    protected WoodCapComponentBase()
    {
        LocalizationResource = typeof(WoodCapResource);
    }
}
