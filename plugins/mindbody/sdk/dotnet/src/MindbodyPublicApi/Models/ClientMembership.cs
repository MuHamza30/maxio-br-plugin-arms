using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

public record ClientMembership
{
    /// <summary>
    /// The locations that the membership is restricted to, if any.
    /// Please note that client memberships with location restrictions can only be used to pay for scheduled services at the site to which they belong. Memberships with location restrictions can not be used to pay for scheduled services at other sites within an organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RestrictedLocations")]
    public IReadOnlyList<Location>? RestrictedLocations { get; init; }

    /// <summary>
    /// Text code that represents the <c>MembershipIcon</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IconCode")]
    public string? IconCode { get; init; }

    /// <summary>
    /// The membership's ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MembershipId")]
    public int? MembershipId { get; init; }

    /// <summary>
    /// The date that this pricing option became active and could be used to pay for services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveDate")]
    public DateTimeOffset? ActiveDate { get; init; }

    /// <summary>
    /// The number of service sessions this pricing option contained when first purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    /// <summary>
    /// When <c>true</c>, there are service sessions remaining on the pricing option that can be used pay for the current session.&lt;br /&gt;
    /// When <c>false</c>, the client cannot use this pricing option to pay for other services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Current")]
    public bool? Current { get; init; }

    /// <summary>
    /// The date when the pricing option expires and can no longer be used to pay for services, even if unused service sessions remain on the option; expressed as UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationDate")]
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>
    /// The unique ID assigned to this pricing option, specific to when it was purchased by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// The unique ID of this pricing option, not specific to any client's purchase of it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductId")]
    public int? ProductId { get; init; }

    /// <summary>
    /// The name of this pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The date on which the client paid for this pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentDate")]
    public DateTimeOffset? PaymentDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Program")]
    public Program? Program { get; init; }

    /// <summary>
    /// The number of service sessions remaining in the pricing option that can still be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Remaining")]
    public int? Remaining { get; init; }

    /// <summary>
    /// The ID of the subscriber site associated with this pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public int? SiteId { get; init; }

    /// <summary>
    /// The action taken.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionVariantHxzhiv? Action { get; init; }

    /// <summary>
    /// The Client ID assigned to this pricing option, specific to when it was purchased by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientID")]
    public string? ClientId { get; init; }

    /// <summary>
    /// Identification for purchased service is returned or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Returned")]
    public bool? Returned { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClientMembership? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RestrictedLocations.ValueEquals(other.RestrictedLocations)
            && IconCode.ValueEquals(other.IconCode)
            && MembershipId.ValueEquals(other.MembershipId)
            && ActiveDate.ValueEquals(other.ActiveDate)
            && Count.ValueEquals(other.Count)
            && Current.ValueEquals(other.Current)
            && ExpirationDate.ValueEquals(other.ExpirationDate)
            && Id.ValueEquals(other.Id)
            && ProductId.ValueEquals(other.ProductId)
            && Name.ValueEquals(other.Name)
            && PaymentDate.ValueEquals(other.PaymentDate)
            && Program.ValueEquals(other.Program)
            && Remaining.ValueEquals(other.Remaining)
            && SiteId.ValueEquals(other.SiteId)
            && Action.ValueEquals(other.Action)
            && ClientId.ValueEquals(other.ClientId)
            && Returned.ValueEquals(other.Returned)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RestrictedLocations);
        hash.AddValue(IconCode);
        hash.AddValue(MembershipId);
        hash.AddValue(ActiveDate);
        hash.AddValue(Count);
        hash.AddValue(Current);
        hash.AddValue(ExpirationDate);
        hash.AddValue(Id);
        hash.AddValue(ProductId);
        hash.AddValue(Name);
        hash.AddValue(PaymentDate);
        hash.AddValue(Program);
        hash.AddValue(Remaining);
        hash.AddValue(SiteId);
        hash.AddValue(Action);
        hash.AddValue(ClientId);
        hash.AddValue(Returned);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
