using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MaxioAdvancedBilling.Core.Extensions;
using MaxioAdvancedBilling.Core.Models;

namespace MaxioAdvancedBilling.Models;

public record WalletPurchasePreviewResponse
{
    [JsonPropertyName("wallet_purchase_previews")]
    public required IReadOnlyList<WalletPurchasePreview> WalletPurchasePreviews
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WalletPurchasePreviewResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WalletPurchasePreviews.ValueEquals(other.WalletPurchasePreviews)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WalletPurchasePreviews);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
