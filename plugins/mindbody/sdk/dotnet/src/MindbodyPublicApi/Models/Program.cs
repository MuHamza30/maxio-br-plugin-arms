using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

public record Program
{
    /// <summary>
    /// The service category’s ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The name of this service category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The service category’s schedule type. Possible values are:
    /// * All
    /// * Class
    /// * Enrollment
    /// * Appointment
    /// * Resource
    /// * Arrival
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduleType")]
    public ScheduleType? ScheduleType { get; init; }

    /// <summary>
    /// The offset to use for the service category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CancelOffset")]
    public int? CancelOffset { get; init; }

    /// <summary>
    /// The content delivery platform(s) used by the service category. Possible values are:
    /// * InPerson
    /// * Livestream:Mindbody
    /// * Livestream:Other
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentFormats")]
    public IReadOnlyList<string>? ContentFormats { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PricingRelationships")]
    public PricingRelationships? PricingRelationships { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Program? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && ScheduleType.ValueEquals(other.ScheduleType)
            && CancelOffset.ValueEquals(other.CancelOffset)
            && ContentFormats.ValueEquals(other.ContentFormats)
            && PricingRelationships.ValueEquals(other.PricingRelationships)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(ScheduleType);
        hash.AddValue(CancelOffset);
        hash.AddValue(ContentFormats);
        hash.AddValue(PricingRelationships);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
