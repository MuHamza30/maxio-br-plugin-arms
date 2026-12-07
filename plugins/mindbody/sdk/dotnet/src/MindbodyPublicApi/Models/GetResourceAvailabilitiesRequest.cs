using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

public record GetResourceAvailabilitiesRequest
{
    /// <summary>
    /// Start time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// End date. If default, StartDate is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Filter on resourceIds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIds")]
    public IReadOnlyList<int>? ResourceIds { get; init; }

    /// <summary>
    /// Filter by location ids (optional)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationIds")]
    public IReadOnlyList<int>? LocationIds { get; init; }

    /// <summary>
    /// Filter by schedule types (optional)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduleTypes")]
    public IReadOnlyList<ScheduleTypeVariantDxpkvq>? ScheduleTypes { get; init; }

    /// <summary>
    /// Filter by program ids (optional)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramIds")]
    public IReadOnlyList<int>? ProgramIds { get; init; }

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

    public virtual bool Equals(GetResourceAvailabilitiesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && ResourceIds.ValueEquals(other.ResourceIds)
            && LocationIds.ValueEquals(other.LocationIds)
            && ScheduleTypes.ValueEquals(other.ScheduleTypes)
            && ProgramIds.ValueEquals(other.ProgramIds)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(ResourceIds);
        hash.AddValue(LocationIds);
        hash.AddValue(ScheduleTypes);
        hash.AddValue(ProgramIds);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
