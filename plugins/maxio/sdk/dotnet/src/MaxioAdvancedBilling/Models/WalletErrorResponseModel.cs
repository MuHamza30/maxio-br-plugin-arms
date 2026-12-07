using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MaxioAdvancedBilling.Core.Extensions;
using MaxioAdvancedBilling.Core.Models;

namespace MaxioAdvancedBilling.Models;

/// <summary>
/// The JSON error body returned by every wallet, transaction, adjustment, purchase, and Wallet Product endpoint for <c>404</c>, <c>409</c>, <c>422</c>, <c>500</c>, and <c>503</c> responses. A <c>403</c> is not JSON; it is the plain text <c>403 Forbidden</c>.
/// </summary>
public record WalletErrorResponseModel
{
    /// <summary>
    /// Human-readable messages. These may be reworded, so match on <c>code</c> instead.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<string> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A stable, machine-readable reason, for example <c>wallet_depleted</c>, <c>wallet_not_found</c>, <c>wallet_product_not_found</c>, <c>price_point_archived</c>, <c>kind_invalid</c>, or <c>parameter_missing</c>. Failures that come from record validation, such as a field that fails a model rule, report <c>validation_failed</c>.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WalletErrorResponseModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Errors.ValueEquals(other.Errors)
            && Code.ValueEquals(other.Code)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Errors);
        hash.AddValue(Code);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
