using Microsoft.Extensions.Localization;
using WoodCap.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace WoodCap;

[Dependency(ReplaceServices = true)]
public class WoodCapBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<WoodCapResource> _localizer;

    public WoodCapBrandingProvider(IStringLocalizer<WoodCapResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
