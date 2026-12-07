using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Get Payment Types Request Model
/// </summary>
public record GetPaymentTypesRequest
{
    /// <summary>
    /// When <c>true</c>, the response only contains payment types which are activated.
    /// When <c>false</c>, only deactivated payment types are returned.
    /// Default: <b>All Payment Types</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
