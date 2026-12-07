using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record Location
{
    /// <summary>
    /// A list of URLs of any images associated with this location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalImageURLs")]
    public IReadOnlyList<string>? AdditionalImageUrLs { get; init; }

    /// <summary>
    /// The first line of the location’s street address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public string? Address { get; init; }

    /// <summary>
    /// A second address line for the location’s street address, if needed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address2")]
    public string? Address2 { get; init; }

    /// <summary>
    /// A list of strings representing amenities available at the location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Amenities")]
    public IReadOnlyList<Amenity>? Amenities { get; init; }

    /// <summary>
    /// The business description for the location, as configured by the business owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessDescription")]
    public string? BusinessDescription { get; init; }

    /// <summary>
    /// The location’s city.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// A description of the location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that classes are held at this location.&lt;br /&gt;
    /// When <c>false</c>, Indicates that classes are not held at this location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HasClasses")]
    public bool? HasClasses { get; init; }

    /// <summary>
    /// The ID assigned to this location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The location’s latitude.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Latitude")]
    public double? Latitude { get; init; }

    /// <summary>
    /// The location’s longitude.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Longitude")]
    public double? Longitude { get; init; }

    /// <summary>
    /// The name of this location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The location’s phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phone")]
    public string? Phone { get; init; }

    /// <summary>
    /// The location’s phone extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneExtension")]
    public string? PhoneExtension { get; init; }

    /// <summary>
    /// The location’s postal code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostalCode")]
    public string? PostalCode { get; init; }

    /// <summary>
    /// The ID number assigned to this location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteID")]
    public int? SiteId { get; init; }

    /// <summary>
    /// The location’s state or province code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateProvCode")]
    public string? StateProvCode { get; init; }

    /// <summary>
    /// A decimal representation of the location’s first tax rate. Tax properties are provided to apply all taxes to the purchase price that the purchase is subject to. Use as many tax properties as needed to represent all the taxes that apply in the location. Enter a decimal number that represents the appropriate tax rate. For example, for an 8% sales tax, enter 0.08.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax1")]
    public double? Tax1 { get; init; }

    /// <summary>
    /// A decimal representation of the location’s second tax rate. See the example in the description of Tax1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax2")]
    public double? Tax2 { get; init; }

    /// <summary>
    /// A decimal representation of the location’s third tax rate. See the example in the description of Tax1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax3")]
    public double? Tax3 { get; init; }

    /// <summary>
    /// A decimal representation of the location’s fourth tax rate. See the example in the description of Tax1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax4")]
    public double? Tax4 { get; init; }

    /// <summary>
    /// A decimal representation of the location’s fifth tax rate. See the example in the description of Tax1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax5")]
    public double? Tax5 { get; init; }

    /// <summary>
    /// The number of reviews that clients have left for this location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalNumberOfRatings")]
    public int? TotalNumberOfRatings { get; init; }

    /// <summary>
    /// The average rating for the location, out of five stars.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageRating")]
    public double? AverageRating { get; init; }

    /// <summary>
    /// The number of distinct introductory pricing options available for purchase at this location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalNumberOfDeals")]
    public long? TotalNumberOfDeals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Location? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdditionalImageUrLs.ValueEquals(other.AdditionalImageUrLs)
            && Address.ValueEquals(other.Address)
            && Address2.ValueEquals(other.Address2)
            && Amenities.ValueEquals(other.Amenities)
            && BusinessDescription.ValueEquals(other.BusinessDescription)
            && City.ValueEquals(other.City)
            && Description.ValueEquals(other.Description)
            && HasClasses.ValueEquals(other.HasClasses)
            && Id.ValueEquals(other.Id)
            && Latitude.ValueEquals(other.Latitude)
            && Longitude.ValueEquals(other.Longitude)
            && Name.ValueEquals(other.Name)
            && Phone.ValueEquals(other.Phone)
            && PhoneExtension.ValueEquals(other.PhoneExtension)
            && PostalCode.ValueEquals(other.PostalCode)
            && SiteId.ValueEquals(other.SiteId)
            && StateProvCode.ValueEquals(other.StateProvCode)
            && Tax1.ValueEquals(other.Tax1)
            && Tax2.ValueEquals(other.Tax2)
            && Tax3.ValueEquals(other.Tax3)
            && Tax4.ValueEquals(other.Tax4)
            && Tax5.ValueEquals(other.Tax5)
            && TotalNumberOfRatings.ValueEquals(other.TotalNumberOfRatings)
            && AverageRating.ValueEquals(other.AverageRating)
            && TotalNumberOfDeals.ValueEquals(other.TotalNumberOfDeals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdditionalImageUrLs);
        hash.AddValue(Address);
        hash.AddValue(Address2);
        hash.AddValue(Amenities);
        hash.AddValue(BusinessDescription);
        hash.AddValue(City);
        hash.AddValue(Description);
        hash.AddValue(HasClasses);
        hash.AddValue(Id);
        hash.AddValue(Latitude);
        hash.AddValue(Longitude);
        hash.AddValue(Name);
        hash.AddValue(Phone);
        hash.AddValue(PhoneExtension);
        hash.AddValue(PostalCode);
        hash.AddValue(SiteId);
        hash.AddValue(StateProvCode);
        hash.AddValue(Tax1);
        hash.AddValue(Tax2);
        hash.AddValue(Tax3);
        hash.AddValue(Tax4);
        hash.AddValue(Tax5);
        hash.AddValue(TotalNumberOfRatings);
        hash.AddValue(AverageRating);
        hash.AddValue(TotalNumberOfDeals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
