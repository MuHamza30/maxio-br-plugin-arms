using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record WrittenClassSchedulesInfo
{
    /// <summary>
    /// The ClassScheduleId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassId")]
    public int? ClassId { get; init; }

    /// <summary>
    /// The individual ClassIds of the enrollment schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassInstanceIds")]
    public IReadOnlyList<int>? ClassInstanceIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WrittenClassSchedulesInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClassId.ValueEquals(other.ClassId)
            && ClassInstanceIds.ValueEquals(other.ClassInstanceIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClassId);
        hash.AddValue(ClassInstanceIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
