using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A relation between two clients.
/// </summary>
public record ClientRelationship
{
    /// <summary>
    /// The RSSID of the related client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedClientId")]
    public string? RelatedClientId { get; init; }

    /// <summary>
    /// The UniqueId of the related client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedUniqueId")]
    public long? RelatedUniqueId { get; init; }

    /// <summary>
    /// Jim is a RelationshipName1 of John. John is a RelationshipName2 of Jim.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Relationship")]
    public Relationship? Relationship { get; init; }

    /// <summary>
    /// The name of the relationship of the related client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelationshipName")]
    public string? RelationshipName { get; init; }

    /// <summary>
    /// When true, the associated relationship is removed from the client’s list of relationships.
    /// This property is ignored in all other use cases.
    /// Default: *false*
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Delete")]
    public bool? Delete { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
