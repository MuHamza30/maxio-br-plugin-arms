using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Core.Validation.Attributes;

namespace MindbodyPublicApi.Models;

/// <summary>
/// To Update pricing option data
/// </summary>
public record UpdatePricingOptionRequest
{
    /// <summary>
    /// The id of the pricing option (legacy Id in mongo db)
    /// </summary>
    [JsonPropertyName("ProductId")]
    public required double ProductId { get; init; }

    /// <summary>
    /// Pricing option name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    [StringLength(100, MinimumLength = 0)]
    public string? Name { get; init; }

    /// <summary>
    /// Price of this Pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Price")]
    public double? Price { get; init; }

    /// <summary>
    /// Online price of this Pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnlinePrice")]
    public double? OnlinePrice { get; init; }

    /// <summary>
    /// Number of sessions for this pricing option
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    [Minimum(1)]
    [Maximum(2147483647)]
    public int? Count { get; init; }

    /// <summary>
    /// Whether this pricing option sell online or not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SellOnline")]
    public bool? SellOnline { get; init; }

    /// <summary>
    /// Revenue Category of this pricing option
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RevenueCategory")]
    [StringLength(35, MinimumLength = 0)]
    public string? RevenueCategory { get; init; }

    /// <summary>
    /// Whether this pricing option active or inactive
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Discontinued")]
    public bool? Discontinued { get; init; }

    /// <summary>
    /// The ID of the membership required to purchase the pricing option
    /// Default is -1 and will not update Membership if it is not passed in body
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MembershipId")]
    public int? MembershipId { get; init; }

    /// <summary>
    /// Is this pricing option sold at discounted rates by third-parties
    /// Once set to true it cannot be changed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsThirdPartyDiscountPricing")]
    public bool? IsThirdPartyDiscountPricing { get; init; }

    /// <summary>
    /// The priority of the pricing option
    /// Priority can be set to Low(-1), Medium (0), High(1)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Priority")]
    public string? Priority { get; init; }

    /// <summary>
    /// The location IDs where this pricing option is sold
    /// (default is null and will not update SellAtLocation if it is not passed in body)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SellAtLocationIds")]
    public IReadOnlyList<int>? SellAtLocationIds { get; init; }

    /// <summary>
    /// The location IDs where this pricing option is used
    /// (default is null and will not update UseAtLocation if it is not passed in body)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseAtLocationIds")]
    public IReadOnlyList<int>? UseAtLocationIds { get; init; }

    /// <summary>
    /// The Expiration unit, either Days or Months
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationUnit")]
    public string? ExpirationUnit { get; init; }

    /// <summary>
    /// The number of days or months that the pricing option is active for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationLength")]
    [Minimum(1)]
    [Maximum(32767)]
    public int? ExpirationLength { get; init; }

    /// <summary>
    /// The date the pricing option begins its activation,
    /// either the SaleDate or DateOfClientFirstVisit
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationType")]
    public string? ExpirationType { get; init; }

    /// <summary>
    /// This pricing option can be used under these memberships only
    /// If null/empty then not restricted to any membership
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RestrictedMembershipIds")]
    public IReadOnlyList<int>? RestrictedMembershipIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdatePricingOptionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProductId.ValueEquals(other.ProductId)
            && Name.ValueEquals(other.Name)
            && Price.ValueEquals(other.Price)
            && OnlinePrice.ValueEquals(other.OnlinePrice)
            && Count.ValueEquals(other.Count)
            && SellOnline.ValueEquals(other.SellOnline)
            && RevenueCategory.ValueEquals(other.RevenueCategory)
            && Discontinued.ValueEquals(other.Discontinued)
            && MembershipId.ValueEquals(other.MembershipId)
            && IsThirdPartyDiscountPricing.ValueEquals(other.IsThirdPartyDiscountPricing)
            && Priority.ValueEquals(other.Priority)
            && SellAtLocationIds.ValueEquals(other.SellAtLocationIds)
            && UseAtLocationIds.ValueEquals(other.UseAtLocationIds)
            && ExpirationUnit.ValueEquals(other.ExpirationUnit)
            && ExpirationLength.ValueEquals(other.ExpirationLength)
            && ExpirationType.ValueEquals(other.ExpirationType)
            && RestrictedMembershipIds.ValueEquals(other.RestrictedMembershipIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProductId);
        hash.AddValue(Name);
        hash.AddValue(Price);
        hash.AddValue(OnlinePrice);
        hash.AddValue(Count);
        hash.AddValue(SellOnline);
        hash.AddValue(RevenueCategory);
        hash.AddValue(Discontinued);
        hash.AddValue(MembershipId);
        hash.AddValue(IsThirdPartyDiscountPricing);
        hash.AddValue(Priority);
        hash.AddValue(SellAtLocationIds);
        hash.AddValue(UseAtLocationIds);
        hash.AddValue(ExpirationUnit);
        hash.AddValue(ExpirationLength);
        hash.AddValue(ExpirationType);
        hash.AddValue(RestrictedMembershipIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
