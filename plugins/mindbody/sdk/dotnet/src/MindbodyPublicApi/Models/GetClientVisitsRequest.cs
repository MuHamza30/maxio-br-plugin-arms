using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetClientVisitsRequest
{
    /// <summary>
    /// The ID of the requested client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The unique ID of the requested client.
    /// Note: you need to provide the 'UniqueClientId' OR the 'ClientId'. If both are provided, the 'UniqueClientId' takes precedence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueClientId")]
    public long? UniqueClientId { get; init; }

    /// <summary>
    /// The number of sites to skip when returning the site associated with a client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientAssociatedSitesOffset")]
    public int? ClientAssociatedSitesOffset { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that past and scheduled client visits across all sites in the region are returned.&lt;br /&gt;
    /// When <c>false</c>, indicates that only visits at the current site are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossRegionalLookup")]
    public bool? CrossRegionalLookup { get; init; }

    /// <summary>
    /// The date past which class visits are not returned.
    /// Default: <b>today's date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// The date before which class visits are not returned.
    /// Default: <b>the end date</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that only visits that have not been paid for are returned.&lt;br /&gt;
    /// When <c>false</c>, indicates that all visits are returned, regardless of whether they have been paid for.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnpaidsOnly")]
    public bool? UnpaidsOnly { get; init; }

    /// <summary>
    /// The sort order for the results.&lt;br /&gt;
    /// When <c>desc</c>, results are returned in descending order (newest first).&lt;br /&gt;
    /// When <c>asc</c>, results are returned in ascending order (oldest first).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Order")]
    public string? Order { get; init; }

    /// <summary>
    /// A list of TypeTaken description values (case-insensitive) to exclude from the results.&lt;br /&gt;
    /// Visits whose TypeTaken matches any value in this list are omitted.&lt;br /&gt;
    /// When empty or not provided, no visits are excluded by TypeTaken.&lt;br /&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeTypeTakenDescriptions")]
    public IReadOnlyList<string>? ExcludeTypeTakenDescriptions { get; init; }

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

    public virtual bool Equals(GetClientVisitsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientId.ValueEquals(other.ClientId)
            && UniqueClientId.ValueEquals(other.UniqueClientId)
            && ClientAssociatedSitesOffset.ValueEquals(other.ClientAssociatedSitesOffset)
            && CrossRegionalLookup.ValueEquals(other.CrossRegionalLookup)
            && EndDate.ValueEquals(other.EndDate)
            && StartDate.ValueEquals(other.StartDate)
            && UnpaidsOnly.ValueEquals(other.UnpaidsOnly)
            && Order.ValueEquals(other.Order)
            && ExcludeTypeTakenDescriptions.ValueEquals(other.ExcludeTypeTakenDescriptions)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientId);
        hash.AddValue(UniqueClientId);
        hash.AddValue(ClientAssociatedSitesOffset);
        hash.AddValue(CrossRegionalLookup);
        hash.AddValue(EndDate);
        hash.AddValue(StartDate);
        hash.AddValue(UnpaidsOnly);
        hash.AddValue(Order);
        hash.AddValue(ExcludeTypeTakenDescriptions);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
