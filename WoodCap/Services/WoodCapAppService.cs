using Volo.Abp.Application.Services;
using WoodCap.Localization;

namespace WoodCap.Services;

/* Inherit your application services from this class. */
public abstract class WoodCapAppService : ApplicationService
{
    protected WoodCapAppService()
    {
        LocalizationResource = typeof(WoodCapResource);
    }
}