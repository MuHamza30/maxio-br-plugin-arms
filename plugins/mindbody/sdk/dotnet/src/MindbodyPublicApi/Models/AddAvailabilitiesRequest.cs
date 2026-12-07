using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

public record AddAvailabilitiesRequest
{
    /// <summary>
    /// When <c>true</c>, the request ensures that its parameters are valid without affecting real data.
    /// When <c>false</c>, the request performs as intended and may affect live client data.
    /// (optional) Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// Location of availability.
    /// &lt;br /&gt;Not used when IsUnavailable is <c>true</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationID")]
    public int? LocationId { get; init; }

    /// <summary>
    /// A list of requested staff IDs.&lt;br /&gt;
    /// (optional) Defaults to staff ID of user credentials. Use 0 for all.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffIDs")]
    public IReadOnlyList<long>? StaffIDs { get; init; }

    /// <summary>
    /// A list of program IDs.&lt;br /&gt;
    /// (optional) Defaults to all.
    /// &lt;br /&gt;Not used when IsUnavailable is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramIDs")]
    public IReadOnlyList<int>? ProgramIDs { get; init; }

    /// <summary>
    /// The start date and time of the new availabilities or unavailabilities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The end date and time of the new availabilities or unavailabilities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// The days of the week to set.&lt;br /&gt;
    /// (optional) Defaults to all.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DaysOfWeek")]
    public IReadOnlyList<DaysOfWeek>? DaysOfWeek { get; init; }

    /// <summary>
    /// Description of unavalability.
    /// &lt;br /&gt;Only used when IsUnavailable is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnavailableDescription")]
    public string? UnavailableDescription { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that unavailability is getting added. When <c>false</c>, indicates that availability is getting added.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsUnavailable")]
    public bool? IsUnavailable { get; init; }

    /// <summary>
    /// Sets the public display of the availability.&lt;br /&gt;&lt;ul&gt;&lt;li&gt;Show&lt;/li&gt;&lt;li&gt;Mask&lt;/li&gt;&lt;li&gt;Hide&lt;/li&gt;&lt;/ul&gt;
    /// (optional) Defaults to Show.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicDisplay")]
    public PublicDisplayAddAvailabilitiesRequest? PublicDisplay { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddAvailabilitiesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Test.ValueEquals(other.Test)
            && LocationId.ValueEquals(other.LocationId)
            && StaffIDs.ValueEquals(other.StaffIDs)
            && ProgramIDs.ValueEquals(other.ProgramIDs)
            && StartDateTime.ValueEquals(other.StartDateTime)
            && EndDateTime.ValueEquals(other.EndDateTime)
            && DaysOfWeek.ValueEquals(other.DaysOfWeek)
            && UnavailableDescription.ValueEquals(other.UnavailableDescription)
            && IsUnavailable.ValueEquals(other.IsUnavailable)
            && PublicDisplay.ValueEquals(other.PublicDisplay)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Test);
        hash.AddValue(LocationId);
        hash.AddValue(StaffIDs);
        hash.AddValue(ProgramIDs);
        hash.AddValue(StartDateTime);
        hash.AddValue(EndDateTime);
        hash.AddValue(DaysOfWeek);
        hash.AddValue(UnavailableDescription);
        hash.AddValue(IsUnavailable);
        hash.AddValue(PublicDisplay);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
