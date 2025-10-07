using Microsoft.AspNetCore.Builder;
using WoodCap;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("WoodCap.csproj");
await builder.RunAbpModuleAsync<WoodCapTestModule>(applicationName: "WoodCap");
namespace WoodCap
{
    public partial class Program
    {
    }
}
