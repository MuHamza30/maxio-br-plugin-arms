using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record CommissionPayrollPurchaseEvent
{
    /// <summary>
    /// The ID of the staff member who earned commissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// The date and time when the sale occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleDateTime")]
    public DateTimeOffset? SaleDateTime { get; init; }

    /// <summary>
    /// The sale’s ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleId")]
    public long? SaleId { get; init; }

    /// <summary>
    /// The Sales type. When this is "Purchase" indicates that this sale paid commission to a staff. When this is "Return"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleType")]
    public string? SaleType { get; init; }

    /// <summary>
    /// The product ID of the item for which the staff earned commissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductId")]
    public long? ProductId { get; init; }

    /// <summary>
    /// Contains information about which commissions the staff earned for this item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EarningsDetails")]
    public IReadOnlyList<CommissionDetail>? EarningsDetails { get; init; }

    /// <summary>
    /// The total commissions earned by the staff for this item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Earnings")]
    public double? Earnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CommissionPayrollPurchaseEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StaffId.ValueEquals(other.StaffId)
            && SaleDateTime.ValueEquals(other.SaleDateTime)
            && SaleId.ValueEquals(other.SaleId)
            && SaleType.ValueEquals(other.SaleType)
            && ProductId.ValueEquals(other.ProductId)
            && EarningsDetails.ValueEquals(other.EarningsDetails)
            && Earnings.ValueEquals(other.Earnings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StaffId);
        hash.AddValue(SaleDateTime);
        hash.AddValue(SaleId);
        hash.AddValue(SaleType);
        hash.AddValue(ProductId);
        hash.AddValue(EarningsDetails);
        hash.AddValue(Earnings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
