using BTCPayServer.Abstractions.Contracts;
using BTCPayServer.Abstractions.Models;
using Microsoft.Extensions.DependencyInjection;

namespace BTCPayServer.Plugins.AllSwap;

public class Plugin : BaseBTCPayServerPlugin
{
    public const string Area = "AllSwap";
    public const string ViewsDirectory = "/Plugins/" + Area + "/Views";

    public override IBTCPayServerPlugin.PluginDependency[] Dependencies { get; } =
    {
        new IBTCPayServerPlugin.PluginDependency { Identifier = nameof(BTCPayServer), Condition = ">=2.4.0" }
    };

    public override void Execute(IServiceCollection services)
    {
        services.AddHttpClient<AllSwapService>(client =>
        {
            client.BaseAddress = new Uri("https://allswap.io/");
            client.Timeout = TimeSpan.FromSeconds(15);
        });
        services.AddUIExtension("user-nav", $"{ViewsDirectory}/NavExtension.cshtml");
    }
}
