using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetClientIndexesRequest
{
    /// <summary>
    /// When <c>true</c>, filters the results to only indexes that are required on creation.&lt;br /&gt;
    /// When <c>false</c> or omitted, returns all of the client indexes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequiredOnly")]
    public bool? RequiredOnly { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
