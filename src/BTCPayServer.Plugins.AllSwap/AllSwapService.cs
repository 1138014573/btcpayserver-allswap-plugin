using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace BTCPayServer.Plugins.AllSwap;

public class AllSwapService
{
    private static readonly Dictionary<string, Regex> AddressPatterns = new(StringComparer.OrdinalIgnoreCase)
    {
        ["BTC"] = new Regex(@"^(bc1[a-zA-HJ-NP-Z0-9]{25,62}|[13][a-km-zA-HJ-NP-Z1-9]{25,34})$", RegexOptions.Compiled),
        ["ETH"] = new Regex(@"^0x[a-fA-F0-9]{40}$", RegexOptions.Compiled),
        ["SOL"] = new Regex(@"^[1-9A-HJ-NP-Za-km-z]{32,44}$", RegexOptions.Compiled),
        ["TRX"] = new Regex(@"^T[1-9A-HJ-NP-Za-km-z]{33}$", RegexOptions.Compiled),
        ["XRP"] = new Regex(@"^r[1-9A-HJ-NP-Za-km-z]{24,34}$", RegexOptions.Compiled),
        ["XLM"] = new Regex(@"^G[A-Z2-7]{55}$", RegexOptions.Compiled),
        ["TON"] = new Regex(@"^(EQ|UQ)[A-Za-z0-9_-]{46}$", RegexOptions.Compiled)
    };

    private static readonly HashSet<string> MemoChains = new(StringComparer.OrdinalIgnoreCase)
    {
        "XRP", "XLM", "TON", "ATOM", "EOS", "HBAR"
    };

    private readonly HttpClient _httpClient;

    public AllSwapService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<int> FetchSupportedAssetCountAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync("api/v2/assets", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return 0;
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            if (doc.RootElement.ValueKind == JsonValueKind.Array)
            {
                return doc.RootElement.GetArrayLength();
            }

            if (doc.RootElement.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
            {
                return assets.GetArrayLength();
            }
        }
        catch
        {
            // Return 0 when offline or rate-limited without breaking the BTCPay UI.
        }

        return 0;
    }

    public AddressValidationResult ValidateAddress(string chain, string address, string? memo = null)
    {
        var normalizedChain = (chain ?? string.Empty).Trim().ToUpperInvariant();
        var trimmedAddress = (address ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(trimmedAddress))
        {
            return new AddressValidationResult(normalizedChain, false, MemoChains.Contains(normalizedChain), false);
        }

        var isValid = AddressPatterns.TryGetValue(normalizedChain, out var regex)
            ? regex.IsMatch(trimmedAddress)
            : trimmedAddress.Length >= 16;

        var requiresMemo = MemoChains.Contains(normalizedChain);
        var missingMemo = requiresMemo && string.IsNullOrWhiteSpace(memo);
        return new AddressValidationResult(normalizedChain, isValid, requiresMemo, missingMemo);
    }
}

public record AddressValidationResult(
    string Chain,
    bool IsFormatValid,
    bool MemoRecommendedOrRequired,
    bool MissingMemoWarning);
