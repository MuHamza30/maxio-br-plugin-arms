using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MaxioAdvancedBilling.Core.Extensions;
using MaxioAdvancedBilling.Core.Models;

namespace MaxioAdvancedBilling.Models;

public record WalletProductsListResponse
{
    [JsonPropertyName("wallet_products")]
    public required IReadOnlyList<WalletProductListItem> WalletProducts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total number of Wallet Products matching the filters, across all pages.
    /// </summary>
    [JsonPropertyName("total_count")]
    public required int TotalCount { get; init; }

    /// <summary>
    /// Not a simple count of archived products matching the filters. With <c>status=archived</c>, equals <c>total_count</c> (there's nothing else to report). With any other <c>status</c>, it's <c>0</c> whenever <c>total_count</c> is non-zero, and only when <c>total_count</c> is <c>0</c> does it become the number of archived Wallet Products matching the same <c>q</c> search term (ignoring <c>status</c>): an empty-state hint, not a running total.
    /// </summary>
    [JsonPropertyName("archived_count")]
    public required int ArchivedCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WalletProductsListResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WalletProducts.ValueEquals(other.WalletProducts)
            && TotalCount.ValueEquals(other.TotalCount)
            && ArchivedCount.ValueEquals(other.ArchivedCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WalletProducts);
        hash.AddValue(TotalCount);
        hash.AddValue(ArchivedCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
