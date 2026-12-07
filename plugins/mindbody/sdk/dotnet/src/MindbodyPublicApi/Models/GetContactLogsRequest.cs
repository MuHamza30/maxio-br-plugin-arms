using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetContactLogsRequest
{
    /// <summary>
    /// The ID of the client whose contact logs are being requested.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Filters the results to contact logs created on or after this date.&lt;br /&gt;
    /// Default: <b>the current date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// Filters the results to contact logs created before this date.&lt;br /&gt;
    /// Default: <b>the start date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Filters the results to return contact logs assigned to one or more staff IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffIds")]
    public IReadOnlyList<long>? StaffIds { get; init; }

    /// <summary>
    /// When <c>true</c>, system-generated contact logs are returned in the results.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShowSystemGenerated")]
    public bool? ShowSystemGenerated { get; init; }

    /// <summary>
    /// Filters the results to contact logs assigned one or more of these type IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeIds")]
    public IReadOnlyList<int>? TypeIds { get; init; }

    /// <summary>
    /// Filters the results to contact logs assigned one or more of these subtype IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubtypeIds")]
    public IReadOnlyList<int>? SubtypeIds { get; init; }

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

    public virtual bool Equals(GetContactLogsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientId.ValueEquals(other.ClientId)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && StaffIds.ValueEquals(other.StaffIds)
            && ShowSystemGenerated.ValueEquals(other.ShowSystemGenerated)
            && TypeIds.ValueEquals(other.TypeIds)
            && SubtypeIds.ValueEquals(other.SubtypeIds)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientId);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(StaffIds);
        hash.AddValue(ShowSystemGenerated);
        hash.AddValue(TypeIds);
        hash.AddValue(SubtypeIds);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
