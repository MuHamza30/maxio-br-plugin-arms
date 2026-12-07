using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MaxioAdvancedBilling.Core.Extensions;
using MaxioAdvancedBilling.Core.Models;

namespace MaxioAdvancedBilling.Models;

public record WalletPurchaseResultResponse
{
    [JsonPropertyName("wallet_purchases")]
    public required IReadOnlyList<WalletPurchase> WalletPurchases
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The wallet's new balance, as a decimal string.
    /// </summary>
    [JsonPropertyName("balance")]
    public required string Balance
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WalletPurchaseResultResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WalletPurchases.ValueEquals(other.WalletPurchases)
            && Balance.ValueEquals(other.Balance)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WalletPurchases);
        hash.AddValue(Balance);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
