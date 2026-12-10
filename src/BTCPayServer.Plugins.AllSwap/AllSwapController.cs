using System.Threading;
using System.Threading.Tasks;
using BTCPayServer.Abstractions.Constants;
using BTCPayServer.Client;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BTCPayServer.Plugins.AllSwap;

[Area(Plugin.Area)]
[Authorize(AuthenticationSchemes = AuthenticationSchemes.Cookie, Policy = Policies.CanViewProfile)]
public class AllSwapController : Controller
{
    private readonly AllSwapService _allSwapService;

    public AllSwapController(AllSwapService allSwapService)
    {
        _allSwapService = allSwapService;
    }

    [HttpGet("~/plugins/allswap")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var assetCount = await _allSwapService.FetchSupportedAssetCountAsync(cancellationToken);
        ViewData["AssetCount"] = assetCount;
        return View();
    }
}
