using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MaxioAdvancedBilling.Core.Extensions;
using MaxioAdvancedBilling.Core.Models;

namespace MaxioAdvancedBilling.Models;

/// <summary>
/// Returned by an adjustment: the ledger row written, plus the wallet's new balance.
/// </summary>
public record WalletGrantResultResponse
{
    [JsonPropertyName("wallet_transactions")]
    public required IReadOnlyList<WalletTransaction> WalletTransactions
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

    public virtual bool Equals(WalletGrantResultResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WalletTransactions.ValueEquals(other.WalletTransactions)
            && Balance.ValueEquals(other.Balance)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WalletTransactions);
        hash.AddValue(Balance);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
