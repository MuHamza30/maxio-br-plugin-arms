using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetBookableItemsRequest
{
    /// <summary>
    /// A list of the requested session type IDs.
    /// </summary>
    [JsonPropertyName("SessionTypeIds")]
    public required IReadOnlyList<int> SessionTypeIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of the requested location IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationIds")]
    public IReadOnlyList<int>? LocationIds { get; init; }

    /// <summary>
    /// A list of the requested staff IDs. Omit parameter to return all staff availabilities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffIds")]
    public IReadOnlyList<long>? StaffIds { get; init; }

    /// <summary>
    /// The start date of the requested date range.
    /// &lt;br /&gt;Default: <b>today’s date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The end date of the requested date range.
    /// &lt;br /&gt;Default: <b>StartDate</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// If provided, filters out the appointment with this ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentId")]
    public long? AppointmentId { get; init; }

    /// <summary>
    /// When <c>true</c>, availabilities that are non-default return, for example, a 30-minute availability with a 60-minute default session length.&lt;br /&gt;
    /// When <c>false</c>, only availabilities that have the default session length return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IgnoreDefaultSessionLength")]
    public bool? IgnoreDefaultSessionLength { get; init; }

    /// <summary>
    /// When <c>true</c>, resource availabilities for the session type are returned.&lt;br /&gt;
    /// When <c>false</c>, resource availabilities are not returned default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeResourceAvailability")]
    public bool? IncludeResourceAvailability { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Limit")]
    public int? Limit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Offset")]
    public int? Offset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetBookableItemsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionTypeIds.ValueEquals(other.SessionTypeIds)
            && LocationIds.ValueEquals(other.LocationIds)
            && StaffIds.ValueEquals(other.StaffIds)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && AppointmentId.ValueEquals(other.AppointmentId)
            && IgnoreDefaultSessionLength.ValueEquals(other.IgnoreDefaultSessionLength)
            && IncludeResourceAvailability.ValueEquals(other.IncludeResourceAvailability)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionTypeIds);
        hash.AddValue(LocationIds);
        hash.AddValue(StaffIds);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(AppointmentId);
        hash.AddValue(IgnoreDefaultSessionLength);
        hash.AddValue(IncludeResourceAvailability);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
