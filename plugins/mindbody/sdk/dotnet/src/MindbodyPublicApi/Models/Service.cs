using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record Service
{
    /// <summary>
    /// The cost of the pricing option when sold at a physical location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Price")]
    public double? Price { get; init; }

    /// <summary>
    /// The cost of the pricing option when sold online.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnlinePrice")]
    public double? OnlinePrice { get; init; }

    /// <summary>
    /// The amount of tax included in the price, if inclusive pricing is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaxIncluded")]
    public double? TaxIncluded { get; init; }

    /// <summary>
    /// The ID of the program that this pricing option applies to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramId")]
    public int? ProgramId { get; init; }

    /// <summary>
    /// The tax rate applied to the pricing option. This field is populated only when you include a <c>LocationID</c> in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaxRate")]
    public double? TaxRate { get; init; }

    /// <summary>
    /// The unique ID of this pricing option. This is the <c>PurchasedItems[].Id</c> returned from GET Sales.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductId")]
    public int? ProductId { get; init; }

    /// <summary>
    /// The barcode ID of the pricing option. This is the <c>PurchasedItems[].BarcodeId</c> returned from GET Sales.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The initial count of usages available for the pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    /// <summary>
    /// When true, filters to the pricing options that can be sold online.
    /// Default: *false*
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SellOnline")]
    public bool? SellOnline { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the pricing option is allowed to be purchased in a contract or package.
    /// When <c>false</c>, indicates that the pricing option is not allowed to be purchased in a contract or package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleInContractOnly")]
    public bool? SaleInContractOnly { get; init; }

    /// <summary>
    /// The type of the pricing option, either Drop-in, Series, or Unlimited.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The date the pricing option begins its activation, either the date of sale or the date the client first used it for a visit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationType")]
    public string? ExpirationType { get; init; }

    /// <summary>
    /// The unit, either days or months, of <c>ExpirationLength</c>, indicating how long the pricing option is active for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationUnit")]
    public string? ExpirationUnit { get; init; }

    /// <summary>
    /// The number of days or months that the pricing option is active for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationLength")]
    public int? ExpirationLength { get; init; }

    /// <summary>
    /// The revenue category of the pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RevenueCategory")]
    public string? RevenueCategory { get; init; }

    /// <summary>
    /// The ID that this pricing option grants membership to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MembershipId")]
    public int? MembershipId { get; init; }

    /// <summary>
    /// The location IDs where this pricing option is sold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SellAtLocationIds")]
    public IReadOnlyList<int>? SellAtLocationIds { get; init; }

    /// <summary>
    /// The location IDs where this pricing option may be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseAtLocationIds")]
    public IReadOnlyList<int>? UseAtLocationIds { get; init; }

    /// <summary>
    /// The priority of the pricing option, either High, Medium, or Low.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Priority")]
    public string? Priority { get; init; }

    /// <summary>
    /// Indicates if this pricing option is an introductory offer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsIntroOffer")]
    public bool? IsIntroOffer { get; init; }

    /// <summary>
    /// When <c>IsIntroOffer</c> is true, this indicates if this introductory offer may be purchased by new clients or new and existing clients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntroOfferType")]
    public string? IntroOfferType { get; init; }

    /// <summary>
    /// Indicates whether this pricing option is sold at discounted rates by third-party services, such as ClassPass.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsThirdPartyDiscountPricing")]
    public bool? IsThirdPartyDiscountPricing { get; init; }

    /// <summary>
    /// The name of the service category the pricing option belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Program")]
    public string? Program { get; init; }

    /// <summary>
    /// If the pricing option has been marked discontinued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Discontinued")]
    public bool? Discontinued { get; init; }

    /// <summary>
    /// Restricted to members of these membership ids.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RestrictToMembershipIds")]
    public IReadOnlyList<int>? RestrictToMembershipIds { get; init; }

    /// <summary>
    /// Discounts applied of these membership ids.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplyMemberDiscountsOfMembershipIds")]
    public IReadOnlyList<int>? ApplyMemberDiscountsOfMembershipIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Service? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Price.ValueEquals(other.Price)
            && OnlinePrice.ValueEquals(other.OnlinePrice)
            && TaxIncluded.ValueEquals(other.TaxIncluded)
            && ProgramId.ValueEquals(other.ProgramId)
            && TaxRate.ValueEquals(other.TaxRate)
            && ProductId.ValueEquals(other.ProductId)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Count.ValueEquals(other.Count)
            && SellOnline.ValueEquals(other.SellOnline)
            && SaleInContractOnly.ValueEquals(other.SaleInContractOnly)
            && Type.ValueEquals(other.Type)
            && ExpirationType.ValueEquals(other.ExpirationType)
            && ExpirationUnit.ValueEquals(other.ExpirationUnit)
            && ExpirationLength.ValueEquals(other.ExpirationLength)
            && RevenueCategory.ValueEquals(other.RevenueCategory)
            && MembershipId.ValueEquals(other.MembershipId)
            && SellAtLocationIds.ValueEquals(other.SellAtLocationIds)
            && UseAtLocationIds.ValueEquals(other.UseAtLocationIds)
            && Priority.ValueEquals(other.Priority)
            && IsIntroOffer.ValueEquals(other.IsIntroOffer)
            && IntroOfferType.ValueEquals(other.IntroOfferType)
            && IsThirdPartyDiscountPricing.ValueEquals(other.IsThirdPartyDiscountPricing)
            && Program.ValueEquals(other.Program)
            && Discontinued.ValueEquals(other.Discontinued)
            && RestrictToMembershipIds.ValueEquals(other.RestrictToMembershipIds)
            && ApplyMemberDiscountsOfMembershipIds.ValueEquals(other.ApplyMemberDiscountsOfMembershipIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Price);
        hash.AddValue(OnlinePrice);
        hash.AddValue(TaxIncluded);
        hash.AddValue(ProgramId);
        hash.AddValue(TaxRate);
        hash.AddValue(ProductId);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Count);
        hash.AddValue(SellOnline);
        hash.AddValue(SaleInContractOnly);
        hash.AddValue(Type);
        hash.AddValue(ExpirationType);
        hash.AddValue(ExpirationUnit);
        hash.AddValue(ExpirationLength);
        hash.AddValue(RevenueCategory);
        hash.AddValue(MembershipId);
        hash.AddValue(SellAtLocationIds);
        hash.AddValue(UseAtLocationIds);
        hash.AddValue(Priority);
        hash.AddValue(IsIntroOffer);
        hash.AddValue(IntroOfferType);
        hash.AddValue(IsThirdPartyDiscountPricing);
        hash.AddValue(Program);
        hash.AddValue(Discontinued);
        hash.AddValue(RestrictToMembershipIds);
        hash.AddValue(ApplyMemberDiscountsOfMembershipIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
