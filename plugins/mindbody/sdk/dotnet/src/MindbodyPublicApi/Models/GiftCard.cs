using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GiftCard
{
    /// <summary>
    /// The gift card's <c>ProductID</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The IDs of the locations where the gift card is sold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationIds")]
    public IReadOnlyList<int>? LocationIds { get; init; }

    /// <summary>
    /// A description of the gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the gift card can be edited by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EditableByConsumer")]
    public bool? EditableByConsumer { get; init; }

    /// <summary>
    /// The value of the gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CardValue")]
    public double? CardValue { get; init; }

    /// <summary>
    /// The sale price of the gift card, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalePrice")]
    public double? SalePrice { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the gift card is sold online.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoldOnline")]
    public bool? SoldOnline { get; init; }

    /// <summary>
    /// A list of IDs for membership restrictions, if this card is restricted to members with certain types of memberships.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MembershipRestrictionIds")]
    public IReadOnlyList<int>? MembershipRestrictionIds { get; init; }

    /// <summary>
    /// The terms of the gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GiftCardTerms")]
    public string? GiftCardTerms { get; init; }

    /// <summary>
    /// Contact information for the gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactInfo")]
    public string? ContactInfo { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the logo should be displayed on the gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayLogo")]
    public bool? DisplayLogo { get; init; }

    /// <summary>
    /// A list of layouts available for the gift card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Layouts")]
    public IReadOnlyList<GiftCardLayout>? Layouts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GiftCard? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && LocationIds.ValueEquals(other.LocationIds)
            && Description.ValueEquals(other.Description)
            && EditableByConsumer.ValueEquals(other.EditableByConsumer)
            && CardValue.ValueEquals(other.CardValue)
            && SalePrice.ValueEquals(other.SalePrice)
            && SoldOnline.ValueEquals(other.SoldOnline)
            && MembershipRestrictionIds.ValueEquals(other.MembershipRestrictionIds)
            && GiftCardTerms.ValueEquals(other.GiftCardTerms)
            && ContactInfo.ValueEquals(other.ContactInfo)
            && DisplayLogo.ValueEquals(other.DisplayLogo)
            && Layouts.ValueEquals(other.Layouts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(LocationIds);
        hash.AddValue(Description);
        hash.AddValue(EditableByConsumer);
        hash.AddValue(CardValue);
        hash.AddValue(SalePrice);
        hash.AddValue(SoldOnline);
        hash.AddValue(MembershipRestrictionIds);
        hash.AddValue(GiftCardTerms);
        hash.AddValue(ContactInfo);
        hash.AddValue(DisplayLogo);
        hash.AddValue(Layouts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
