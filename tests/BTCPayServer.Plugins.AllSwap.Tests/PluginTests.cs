using System.Net.Http;

namespace BTCPayServer.Plugins.AllSwap.Tests;

public class PluginTests
{
    [Fact]
    public void ValidateAddress_DetectsValidAndMemoRequiredChains()
    {
        var service = new AllSwapService(new HttpClient());

        var eth = service.ValidateAddress("ETH", "0x742d35Cc6634C0532925a3b844Bc454e4438f44e");
        Assert.True(eth.IsFormatValid);
        Assert.False(eth.MemoRecommendedOrRequired);

        var xrpMissingMemo = service.ValidateAddress("XRP", "rPT1Sjq2YGrBMTttX4GZHjKu9dyfzbpAYe");
        Assert.True(xrpMissingMemo.IsFormatValid);
        Assert.True(xrpMissingMemo.MemoRecommendedOrRequired);
        Assert.True(xrpMissingMemo.MissingMemoWarning);
    }
}
