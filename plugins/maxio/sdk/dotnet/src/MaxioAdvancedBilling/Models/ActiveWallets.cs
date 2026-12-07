using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MaxioAdvancedBilling.Core.Extensions;
using MaxioAdvancedBilling.Core.Models;

namespace MaxioAdvancedBilling.Models;

public record ActiveWallets
{
    /// <summary>
    /// Total count of active wallets drawing on this product.
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    /// <summary>
    /// Up to 50 of the most recently created active wallets, newest first.
    /// </summary>
    [JsonPropertyName("sample")]
    public required IReadOnlyList<WalletProductActiveWallet> Sample
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActiveWallets? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Total.ValueEquals(other.Total)
            && Sample.ValueEquals(other.Sample)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Total);
        hash.AddValue(Sample);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
