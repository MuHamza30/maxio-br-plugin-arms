using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A client index.
/// </summary>
public record ClientIndex
{
    /// <summary>
    /// The unique ID of the client index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The name of the client index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the index is required when creating profiles in business mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequiredBusinessMode")]
    public bool? RequiredBusinessMode { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the index is required when creating profiles in consumer mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequiredConsumerMode")]
    public bool? RequiredConsumerMode { get; init; }

    /// <summary>
    /// Contains a list with a single object representing the index value assigned to the client index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Values")]
    public IReadOnlyList<ClientIndexValue>? Values { get; init; }

    /// <summary>
    /// The action performed on this object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionClientIndex? Action { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClientIndex? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && RequiredBusinessMode.ValueEquals(other.RequiredBusinessMode)
            && RequiredConsumerMode.ValueEquals(other.RequiredConsumerMode)
            && Values.ValueEquals(other.Values)
            && Action.ValueEquals(other.Action)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(RequiredBusinessMode);
        hash.AddValue(RequiredConsumerMode);
        hash.AddValue(Values);
        hash.AddValue(Action);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
