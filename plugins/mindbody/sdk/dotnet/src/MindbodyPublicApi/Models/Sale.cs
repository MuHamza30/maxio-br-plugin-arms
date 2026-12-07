using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains the Sale details.
/// </summary>
public record Sale
{
    /// <summary>
    /// The sale ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// The date the item was sold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleDate")]
    public DateTimeOffset? SaleDate { get; init; }

    /// <summary>
    /// The time the item was sold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleTime")]
    public string? SaleTime { get; init; }

    /// <summary>
    /// The date and time the item was sold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleDateTime")]
    public DateTimeOffset? SaleDateTime { get; init; }

    /// <summary>
    /// The date and time the item was sold originally.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalSaleDateTime")]
    public DateTimeOffset? OriginalSaleDateTime { get; init; }

    /// <summary>
    /// The sales representative ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalesRepId")]
    public long? SalesRepId { get; init; }

    /// <summary>
    /// The ID of the client who made the purchase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// Recipient Client Id.
    /// Note: This field will be deprecated in a future release.
    /// This information will live inside the <c>PurchasedItems</c> list instead, since items can be purchased to different recipients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipientClientId")]
    public long? RecipientClientId { get; init; }

    /// <summary>
    /// Contains the <c>PurchasedItem</c> objects that describe the purchased items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PurchasedItems")]
    public IReadOnlyList<PurchasedItem>? PurchasedItems { get; init; }

    /// <summary>
    /// The ID of the location where the sale takes place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// Contains the <c>SalePayment</c> objects that describe the payments that contributed to this sale.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Payments")]
    public IReadOnlyList<SalePayment>? Payments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Sale? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && SaleDate.ValueEquals(other.SaleDate)
            && SaleTime.ValueEquals(other.SaleTime)
            && SaleDateTime.ValueEquals(other.SaleDateTime)
            && OriginalSaleDateTime.ValueEquals(other.OriginalSaleDateTime)
            && SalesRepId.ValueEquals(other.SalesRepId)
            && ClientId.ValueEquals(other.ClientId)
            && RecipientClientId.ValueEquals(other.RecipientClientId)
            && PurchasedItems.ValueEquals(other.PurchasedItems)
            && LocationId.ValueEquals(other.LocationId)
            && Payments.ValueEquals(other.Payments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(SaleDate);
        hash.AddValue(SaleTime);
        hash.AddValue(SaleDateTime);
        hash.AddValue(OriginalSaleDateTime);
        hash.AddValue(SalesRepId);
        hash.AddValue(ClientId);
        hash.AddValue(RecipientClientId);
        hash.AddValue(PurchasedItems);
        hash.AddValue(LocationId);
        hash.AddValue(Payments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
