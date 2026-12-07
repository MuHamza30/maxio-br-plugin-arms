using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

public record LocationWithBusinessId
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessId")]
    public int? BusinessId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public int? SiteId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BusinessDescription")]
    public string? BusinessDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalImageURLs")]
    public IReadOnlyList<string>? AdditionalImageUrLs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FacilitySquareFeet")]
    public int? FacilitySquareFeet { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProSpaFinderSite")]
    public bool? ProSpaFinderSite { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HasClasses")]
    public bool? HasClasses { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneExtension")]
    public string? PhoneExtension { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionEnum? Action { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public string? Address { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address2")]
    public string? Address2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax1")]
    public double? Tax1 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax2")]
    public double? Tax2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax3")]
    public double? Tax3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax4")]
    public double? Tax4 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax5")]
    public double? Tax5 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phone")]
    public string? Phone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateProvCode")]
    public string? StateProvCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostalCode")]
    public string? PostalCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Latitude")]
    public double? Latitude { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Longitude")]
    public double? Longitude { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DistanceInMiles")]
    public double? DistanceInMiles { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageURL")]
    public string? ImageUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HasSite")]
    public bool? HasSite { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CanBook")]
    public bool? CanBook { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberTreatmentRooms")]
    public int? NumberTreatmentRooms { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvActive")]
    public bool? InvActive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WsShow")]
    public bool? WsShow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Email")]
    public string? Email { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactName")]
    public string? ContactName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShipAddress")]
    public string? ShipAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShipState")]
    public string? ShipState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShipPostal")]
    public string? ShipPostal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShipPhone")]
    public string? ShipPhone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShipPOC")]
    public string? ShipPoc { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaxGrouping")]
    public bool? TaxGrouping { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LabelTax1")]
    public string? LabelTax1 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LabelTax2")]
    public string? LabelTax2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LabelTax3")]
    public string? LabelTax3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LabelTax4")]
    public string? LabelTax4 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LabelTax5")]
    public string? LabelTax5 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WAC")]
    public bool? Wac { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShipAddress2")]
    public string? ShipAddress2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterLocId")]
    public int? MasterLocId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreetAddress")]
    public string? StreetAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Country")]
    public string? Country { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ext")]
    public string? Ext { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Amenities")]
    public IReadOnlyList<AmenityLocation>? Amenities { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalNumberOfDeals")]
    public long? TotalNumberOfDeals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalNumberOfRatings")]
    public int? TotalNumberOfRatings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageRating")]
    public double? AverageRating { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LocationWithBusinessId? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BusinessId.ValueEquals(other.BusinessId)
            && SiteId.ValueEquals(other.SiteId)
            && BusinessDescription.ValueEquals(other.BusinessDescription)
            && AdditionalImageUrLs.ValueEquals(other.AdditionalImageUrLs)
            && FacilitySquareFeet.ValueEquals(other.FacilitySquareFeet)
            && ProSpaFinderSite.ValueEquals(other.ProSpaFinderSite)
            && HasClasses.ValueEquals(other.HasClasses)
            && PhoneExtension.ValueEquals(other.PhoneExtension)
            && Action.ValueEquals(other.Action)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Address.ValueEquals(other.Address)
            && Address2.ValueEquals(other.Address2)
            && Tax1.ValueEquals(other.Tax1)
            && Tax2.ValueEquals(other.Tax2)
            && Tax3.ValueEquals(other.Tax3)
            && Tax4.ValueEquals(other.Tax4)
            && Tax5.ValueEquals(other.Tax5)
            && Phone.ValueEquals(other.Phone)
            && City.ValueEquals(other.City)
            && StateProvCode.ValueEquals(other.StateProvCode)
            && PostalCode.ValueEquals(other.PostalCode)
            && Latitude.ValueEquals(other.Latitude)
            && Longitude.ValueEquals(other.Longitude)
            && DistanceInMiles.ValueEquals(other.DistanceInMiles)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && Description.ValueEquals(other.Description)
            && HasSite.ValueEquals(other.HasSite)
            && CanBook.ValueEquals(other.CanBook)
            && NumberTreatmentRooms.ValueEquals(other.NumberTreatmentRooms)
            && Active.ValueEquals(other.Active)
            && InvActive.ValueEquals(other.InvActive)
            && WsShow.ValueEquals(other.WsShow)
            && Email.ValueEquals(other.Email)
            && ContactName.ValueEquals(other.ContactName)
            && ShipAddress.ValueEquals(other.ShipAddress)
            && ShipState.ValueEquals(other.ShipState)
            && ShipPostal.ValueEquals(other.ShipPostal)
            && ShipPhone.ValueEquals(other.ShipPhone)
            && ShipPoc.ValueEquals(other.ShipPoc)
            && TaxGrouping.ValueEquals(other.TaxGrouping)
            && LabelTax1.ValueEquals(other.LabelTax1)
            && LabelTax2.ValueEquals(other.LabelTax2)
            && LabelTax3.ValueEquals(other.LabelTax3)
            && LabelTax4.ValueEquals(other.LabelTax4)
            && LabelTax5.ValueEquals(other.LabelTax5)
            && Wac.ValueEquals(other.Wac)
            && ShipAddress2.ValueEquals(other.ShipAddress2)
            && MasterLocId.ValueEquals(other.MasterLocId)
            && StreetAddress.ValueEquals(other.StreetAddress)
            && Country.ValueEquals(other.Country)
            && Ext.ValueEquals(other.Ext)
            && Amenities.ValueEquals(other.Amenities)
            && TotalNumberOfDeals.ValueEquals(other.TotalNumberOfDeals)
            && TotalNumberOfRatings.ValueEquals(other.TotalNumberOfRatings)
            && AverageRating.ValueEquals(other.AverageRating)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BusinessId);
        hash.AddValue(SiteId);
        hash.AddValue(BusinessDescription);
        hash.AddValue(AdditionalImageUrLs);
        hash.AddValue(FacilitySquareFeet);
        hash.AddValue(ProSpaFinderSite);
        hash.AddValue(HasClasses);
        hash.AddValue(PhoneExtension);
        hash.AddValue(Action);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Address);
        hash.AddValue(Address2);
        hash.AddValue(Tax1);
        hash.AddValue(Tax2);
        hash.AddValue(Tax3);
        hash.AddValue(Tax4);
        hash.AddValue(Tax5);
        hash.AddValue(Phone);
        hash.AddValue(City);
        hash.AddValue(StateProvCode);
        hash.AddValue(PostalCode);
        hash.AddValue(Latitude);
        hash.AddValue(Longitude);
        hash.AddValue(DistanceInMiles);
        hash.AddValue(ImageUrl);
        hash.AddValue(Description);
        hash.AddValue(HasSite);
        hash.AddValue(CanBook);
        hash.AddValue(NumberTreatmentRooms);
        hash.AddValue(Active);
        hash.AddValue(InvActive);
        hash.AddValue(WsShow);
        hash.AddValue(Email);
        hash.AddValue(ContactName);
        hash.AddValue(ShipAddress);
        hash.AddValue(ShipState);
        hash.AddValue(ShipPostal);
        hash.AddValue(ShipPhone);
        hash.AddValue(ShipPoc);
        hash.AddValue(TaxGrouping);
        hash.AddValue(LabelTax1);
        hash.AddValue(LabelTax2);
        hash.AddValue(LabelTax3);
        hash.AddValue(LabelTax4);
        hash.AddValue(LabelTax5);
        hash.AddValue(Wac);
        hash.AddValue(ShipAddress2);
        hash.AddValue(MasterLocId);
        hash.AddValue(StreetAddress);
        hash.AddValue(Country);
        hash.AddValue(Ext);
        hash.AddValue(Amenities);
        hash.AddValue(TotalNumberOfDeals);
        hash.AddValue(TotalNumberOfRatings);
        hash.AddValue(AverageRating);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
