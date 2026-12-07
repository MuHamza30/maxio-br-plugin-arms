using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Class Client Detail Object
/// </summary>
public record ClassClientDetail
{
    /// <summary>
    /// The RSSID of the clients to remove from the specified classes.
    /// </summary>
    [JsonPropertyName("ClientIds")]
    public required IReadOnlyList<string> ClientIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the classes that you want to remove the clients from.
    /// </summary>
    [JsonPropertyName("ClassId")]
    public required int ClassId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClassClientDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientIds.ValueEquals(other.ClientIds)
            && ClassId.ValueEquals(other.ClassId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientIds);
        hash.AddValue(ClassId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
