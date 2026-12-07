using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents a shopping cart.
/// </summary>
public record ShoppingCart
{
    /// <summary>
    /// The shopping cart ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// Contains information about the items in the shopping cart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CartItems")]
    public IReadOnlyList<CartItem>? CartItems { get; init; }

    /// <summary>
    /// The cart’s total cost before taxes and discounts were applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubTotal")]
    public double? SubTotal { get; init; }

    /// <summary>
    /// The monetary amount removed from the cart’s total cost by applied discounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiscountTotal")]
    public double? DiscountTotal { get; init; }

    /// <summary>
    /// The monetary amount paid in taxes, included in the cart’s <c>GrandTotal</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaxTotal")]
    public double? TaxTotal { get; init; }

    /// <summary>
    /// The cart’s total cost, including taxes and discounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GrandTotal")]
    public double? GrandTotal { get; init; }

    /// <summary>
    /// Contains information returned from the first call to CheckoutShoppingCart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Transactions")]
    public IReadOnlyList<TransactionResponse>? Transactions { get; init; }

    /// <summary>
    /// The ID of the sale associated with the shopping cart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleId")]
    public long? SaleId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ShoppingCart? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CartItems.ValueEquals(other.CartItems)
            && SubTotal.ValueEquals(other.SubTotal)
            && DiscountTotal.ValueEquals(other.DiscountTotal)
            && TaxTotal.ValueEquals(other.TaxTotal)
            && GrandTotal.ValueEquals(other.GrandTotal)
            && Transactions.ValueEquals(other.Transactions)
            && SaleId.ValueEquals(other.SaleId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(CartItems);
        hash.AddValue(SubTotal);
        hash.AddValue(DiscountTotal);
        hash.AddValue(TaxTotal);
        hash.AddValue(GrandTotal);
        hash.AddValue(Transactions);
        hash.AddValue(SaleId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
