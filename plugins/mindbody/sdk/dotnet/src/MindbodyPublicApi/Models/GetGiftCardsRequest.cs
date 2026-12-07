using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetGiftCardsRequest
{
    /// <summary>
    /// When included, returns gift cards that are sold at the provided location ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// When <c>true</c>, only returns gift cards that are sold online.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoldOnline")]
    public bool? SoldOnline { get; init; }

    /// <summary>
    /// When <c>true</c>, includes custom gift card layouts.&lt;br /&gt;
    /// When <c>false</c>, includes only system layouts.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeCustomLayouts")]
    public bool? IncludeCustomLayouts { get; init; }

    /// <summary>
    /// Filters the results to the requested gift card IDs.&lt;br /&gt;
    /// Default: <b>all</b> gift cards.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ids")]
    public IReadOnlyList<int>? Ids { get; init; }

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

    public virtual bool Equals(GetGiftCardsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationId.ValueEquals(other.LocationId)
            && SoldOnline.ValueEquals(other.SoldOnline)
            && IncludeCustomLayouts.ValueEquals(other.IncludeCustomLayouts)
            && Ids.ValueEquals(other.Ids)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocationId);
        hash.AddValue(SoldOnline);
        hash.AddValue(IncludeCustomLayouts);
        hash.AddValue(Ids);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
