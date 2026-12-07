using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// This is the update avaialability request coming DTO
/// </summary>
public record UpdateAvailabilityRequest
{
    /// <summary>
    /// Unique IDs for the availabilities or unavailabilities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityIds")]
    public IReadOnlyList<int>? AvailabilityIds { get; init; }

    /// <summary>
    /// Choice that decides whether the availablity should be publicly visible, masked or hidden.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicDisplay")]
    public PublicDisplay? PublicDisplay { get; init; }

    /// <summary>
    /// The days of week to update the availabilities or unavailabilities.&lt;br /&gt;
    /// Default: <b>All</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaysOfWeek")]
    public IReadOnlyList<DaysOfWeek>? DaysOfWeek { get; init; }

    /// <summary>
    /// The program Id to be set for the availabilities.
    /// Default: <b>All</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramIds")]
    public IReadOnlyList<int>? ProgramIds { get; init; }

    /// <summary>
    /// The start date and time for the availabilities or unavailabilities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The end date and time for the availabilities or unavailabilities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// The location Id to be updated for the provided availability Ids.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The description for unavailability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnavailableDescription")]
    public string? UnavailableDescription { get; init; }

    /// <summary>
    /// When <c>true</c>, the request ensures that its parameters are valid without affecting real data.
    /// When ``false`, the request performs as intended and may affect live client data.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateAvailabilityRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityIds.ValueEquals(other.AvailabilityIds)
            && PublicDisplay.ValueEquals(other.PublicDisplay)
            && DaysOfWeek.ValueEquals(other.DaysOfWeek)
            && ProgramIds.ValueEquals(other.ProgramIds)
            && StartDateTime.ValueEquals(other.StartDateTime)
            && EndDateTime.ValueEquals(other.EndDateTime)
            && LocationId.ValueEquals(other.LocationId)
            && UnavailableDescription.ValueEquals(other.UnavailableDescription)
            && Test.ValueEquals(other.Test)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityIds);
        hash.AddValue(PublicDisplay);
        hash.AddValue(DaysOfWeek);
        hash.AddValue(ProgramIds);
        hash.AddValue(StartDateTime);
        hash.AddValue(EndDateTime);
        hash.AddValue(LocationId);
        hash.AddValue(UnavailableDescription);
        hash.AddValue(Test);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
