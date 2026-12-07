using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record Site
{
    /// <summary>
    /// When <c>true</c>, indicates that this site accepts American Express cards.&lt;br /&gt;
    /// When <c>false</c>, indicates that this site does not accept American Express credit cards.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptsAmericanExpress")]
    public bool? AcceptsAmericanExpress { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this site accepts Discover cards.&lt;br /&gt;
    /// When <c>false</c>, indicates that this site does not accept Discover credit cards.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptsDiscover")]
    public bool? AcceptsDiscover { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this site accepts MasterCard cards.&lt;br /&gt;
    /// When <c>false</c>, indicates that this site does not accept MasterCard credit cards.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptsMasterCard")]
    public bool? AcceptsMasterCard { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this site accepts Visa cards.&lt;br /&gt;
    /// When <c>false</c>, indicates that this site does not accept Visa credit cards.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptsVisa")]
    public bool? AcceptsVisa { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this site allows access to its dashboard.&lt;br /&gt;
    /// When <c>false</c>, indicates that this site does not allow access to its dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowsDashboardAccess")]
    public bool? AllowsDashboardAccess { get; init; }

    /// <summary>
    /// The site’s email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactEmail")]
    public string? ContactEmail { get; init; }

    /// <summary>
    /// A description of the site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The site ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The URL to the site’s logo.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogoUrl")]
    public string? LogoUrl { get; init; }

    /// <summary>
    /// The name of the site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A hex code for a color the business owner uses in marketing. This color can be used to set a theme for an integration so that it matches the configured color-scheme for the business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PageColor1")]
    public string? PageColor1 { get; init; }

    /// <summary>
    /// The hex code for a second color, to be used in the same manner as <c>pageColor1</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PageColor2")]
    public string? PageColor2 { get; init; }

    /// <summary>
    /// The hex code for a third color, to be used in the same manner as <c>pageColor1</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PageColor3")]
    public string? PageColor3 { get; init; }

    /// <summary>
    /// The hex code for a fourth color, to be used in the same manner as <c>pageColor1</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PageColor4")]
    public string? PageColor4 { get; init; }

    /// <summary>
    /// The MINDBODY pricing level for the business. Possible values are:
    /// Accelerate - The business is on MINDBODY’s Accelerate pricing tier.
    /// Grow - The business is on MINDBODY’s Essential pricing tier.
    /// Legacy - The business is on an older MINDBODY pricing tier that is no longer offered.
    /// Listing - The business is on an older MINDBODY pricing tier that is no longer offered.
    /// Pro - The business is on an older MINDBODY pricing tier that is no longer offered.
    /// Solo - The business is on an older MINDBODY pricing tier that is no longer offered.
    /// Ultimate - The business is on MINDBODY’s Ultimate pricing tier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PricingLevel")]
    public string? PricingLevel { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the business uses SMS text messages to communicate with its clients.&lt;br /&gt;
    /// When <c>false</c>, indicates that the business does not use SMS text messages to communicate with its clients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SmsPackageEnabled")]
    public bool? SmsPackageEnabled { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the total includes tax.&lt;br /&gt;
    /// When <c>false</c>, indicates that the total does not include tax.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaxInclusivePrices")]
    public bool? TaxInclusivePrices { get; init; }

    /// <summary>
    /// The currency ISO code for the site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyIsoCode")]
    public string? CurrencyIsoCode { get; init; }

    /// <summary>
    /// The country code for the site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CountryCode")]
    public string? CountryCode { get; init; }

    /// <summary>
    /// The time zone the site is located in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeZone")]
    public string? TimeZone { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that direct debit can be used by clients at this site.&lt;br /&gt;
    /// When <c>false</c>, indicates that direct debit can not by used by clients at this site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptsDirectDebit")]
    public bool? AcceptsDirectDebit { get; init; }

    /// <summary>
    /// The list of lead channels available for a subscriber/studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LeadChannels")]
    public IReadOnlyList<LeadChannel>? LeadChannels { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that per-staff pricing is enabled at this site.&lt;br /&gt;
    /// When <c>false</c>, indicates that per-staff pricing is not enabled at this site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerStaffPricing")]
    public bool? PerStaffPricing { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Site? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AcceptsAmericanExpress.ValueEquals(other.AcceptsAmericanExpress)
            && AcceptsDiscover.ValueEquals(other.AcceptsDiscover)
            && AcceptsMasterCard.ValueEquals(other.AcceptsMasterCard)
            && AcceptsVisa.ValueEquals(other.AcceptsVisa)
            && AllowsDashboardAccess.ValueEquals(other.AllowsDashboardAccess)
            && ContactEmail.ValueEquals(other.ContactEmail)
            && Description.ValueEquals(other.Description)
            && Id.ValueEquals(other.Id)
            && LogoUrl.ValueEquals(other.LogoUrl)
            && Name.ValueEquals(other.Name)
            && PageColor1.ValueEquals(other.PageColor1)
            && PageColor2.ValueEquals(other.PageColor2)
            && PageColor3.ValueEquals(other.PageColor3)
            && PageColor4.ValueEquals(other.PageColor4)
            && PricingLevel.ValueEquals(other.PricingLevel)
            && SmsPackageEnabled.ValueEquals(other.SmsPackageEnabled)
            && TaxInclusivePrices.ValueEquals(other.TaxInclusivePrices)
            && CurrencyIsoCode.ValueEquals(other.CurrencyIsoCode)
            && CountryCode.ValueEquals(other.CountryCode)
            && TimeZone.ValueEquals(other.TimeZone)
            && AcceptsDirectDebit.ValueEquals(other.AcceptsDirectDebit)
            && LeadChannels.ValueEquals(other.LeadChannels)
            && PerStaffPricing.ValueEquals(other.PerStaffPricing)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AcceptsAmericanExpress);
        hash.AddValue(AcceptsDiscover);
        hash.AddValue(AcceptsMasterCard);
        hash.AddValue(AcceptsVisa);
        hash.AddValue(AllowsDashboardAccess);
        hash.AddValue(ContactEmail);
        hash.AddValue(Description);
        hash.AddValue(Id);
        hash.AddValue(LogoUrl);
        hash.AddValue(Name);
        hash.AddValue(PageColor1);
        hash.AddValue(PageColor2);
        hash.AddValue(PageColor3);
        hash.AddValue(PageColor4);
        hash.AddValue(PricingLevel);
        hash.AddValue(SmsPackageEnabled);
        hash.AddValue(TaxInclusivePrices);
        hash.AddValue(CurrencyIsoCode);
        hash.AddValue(CountryCode);
        hash.AddValue(TimeZone);
        hash.AddValue(AcceptsDirectDebit);
        hash.AddValue(LeadChannels);
        hash.AddValue(PerStaffPricing);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
