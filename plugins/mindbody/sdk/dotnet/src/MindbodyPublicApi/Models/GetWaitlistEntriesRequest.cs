using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetWaitlistEntriesRequest
{
    /// <summary>
    /// The requested class IDs. If a class ID is present, the request automatically disregards any class schedule IDs in the request. &lt;br /&gt;
    /// Either <c>ClassScheduleIds</c>, <c>ClientIds</c>, <c>WaitlistEntryIds</c>, or <c>ClassIds</c> is required; the others become optional.&lt;br /&gt;
    /// Default: <b>all ClassIds</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassIds")]
    public IReadOnlyList<int>? ClassIds { get; init; }

    /// <summary>
    /// The requested class schedule IDs. If a class ID is present, the request automatically disregards any class schedule IDs in the request.&lt;br /&gt;
    /// Either <c>ClassScheduleIds</c>, <c>ClientIds</c>, <c>WaitlistEntryIds</c>, or <c>ClassIds</c> is required; the others become optional.&lt;br /&gt;
    /// Default: <b>all ClassScheduleIds</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassScheduleIds")]
    public IReadOnlyList<int>? ClassScheduleIds { get; init; }

    /// <summary>
    /// The requested client IDs.&lt;br /&gt;
    /// Either <c>ClassScheduleIds</c>, <c>ClientIds</c>, <c>WaitlistEntryIds</c>, or <c>ClassIds</c> is required; the others become optional.&lt;br /&gt;
    /// Default: <b>all ClientIds</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientIds")]
    public IReadOnlyList<string>? ClientIds { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that past waiting list entries are hidden from clients.&lt;br /&gt;
    /// When <c>false</c>, indicates that past entries are not hidden from clients.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HidePastEntries")]
    public bool? HidePastEntries { get; init; }

    /// <summary>
    /// The requested waiting list entry IDs.&lt;br /&gt;
    /// Either <c>ClassScheduleIds</c>, <c>ClientIds</c>, <c>WaitlistEntryIds</c>, or <c>ClassIds</c> is required; the others become optional.&lt;br /&gt;
    /// Default: <b>all WaitlistEntryIds</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WaitlistEntryIds")]
    public IReadOnlyList<int>? WaitlistEntryIds { get; init; }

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

    public virtual bool Equals(GetWaitlistEntriesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClassIds.ValueEquals(other.ClassIds)
            && ClassScheduleIds.ValueEquals(other.ClassScheduleIds)
            && ClientIds.ValueEquals(other.ClientIds)
            && HidePastEntries.ValueEquals(other.HidePastEntries)
            && WaitlistEntryIds.ValueEquals(other.WaitlistEntryIds)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClassIds);
        hash.AddValue(ClassScheduleIds);
        hash.AddValue(ClientIds);
        hash.AddValue(HidePastEntries);
        hash.AddValue(WaitlistEntryIds);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
