using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MaxioAdvancedBilling.Core.Extensions;
using MaxioAdvancedBilling.Core.Models;

namespace MaxioAdvancedBilling.Models;

public record WalletProductUsageResponse
{
    /// <summary>
    /// Wallet templates billing through this product at its default price point.
    /// </summary>
    [JsonPropertyName("wallet_templates")]
    public required IReadOnlyList<WalletProductUsageTemplate> WalletTemplates
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Wallet templates billing through this product at a price point other than the default.
    /// </summary>
    [JsonPropertyName("price_point_overrides")]
    public required IReadOnlyList<WalletProductUsageTemplate> PricePointOverrides
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("active_wallets")]
    public required ActiveWallets ActiveWallets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WalletProductUsageResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WalletTemplates.ValueEquals(other.WalletTemplates)
            && PricePointOverrides.ValueEquals(other.PricePointOverrides)
            && ActiveWallets.ValueEquals(other.ActiveWallets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WalletTemplates);
        hash.AddValue(PricePointOverrides);
        hash.AddValue(ActiveWallets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
