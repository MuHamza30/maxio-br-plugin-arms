using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetClientsRequest
{
    /// <summary>
    /// The requested client IDs.
    /// Default: <b>all IDs</b> that the authenticated user’s access level allows.&lt;br /&gt;
    /// Note: You can fetch information for maximum 20 clients at once.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientIDs")]
    public IReadOnlyList<string>? ClientIDs { get; init; }

    /// <summary>
    /// Text to use in the search. Can include FirstName, LastName, and Email. Note that user credentials must be provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SearchText")]
    public string? SearchText { get; init; }

    /// <summary>
    /// When <c>true</c>, filters the results to include only those clients marked as prospects for the business.&lt;br /&gt;
    /// When <c>false</c>, indicates that only those clients who are not marked prospects should be returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsProspect")]
    public bool? IsProspect { get; init; }

    /// <summary>
    /// Filters the results to include only the clients that have been modified on or after this date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// Filters results to clients with these <c>UniqueIDs</c>. This parameter cannot be used with <c>ClientIDs</c> or <c>SearchText</c>.
    /// Default: <b>all UniqueIDs</b> that the authenticated user’s access level allows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueIds")]
    public IReadOnlyList<long>? UniqueIds { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates the results to include active and inactive clients.&lt;br /&gt;
    /// When <c>false</c>, indicates that only those clients who are marked as active should be returned.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeInactive")]
    public bool? IncludeInactive { get; init; }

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

    public virtual bool Equals(GetClientsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientIDs.ValueEquals(other.ClientIDs)
            && SearchText.ValueEquals(other.SearchText)
            && IsProspect.ValueEquals(other.IsProspect)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && UniqueIds.ValueEquals(other.UniqueIds)
            && IncludeInactive.ValueEquals(other.IncludeInactive)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientIDs);
        hash.AddValue(SearchText);
        hash.AddValue(IsProspect);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(UniqueIds);
        hash.AddValue(IncludeInactive);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
