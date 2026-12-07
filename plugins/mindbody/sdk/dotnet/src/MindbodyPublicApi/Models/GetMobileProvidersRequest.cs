using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Get Mobile Providers Request Object
/// </summary>
public record GetMobileProvidersRequest
{
    /// <summary>
    /// When <c>true</c>, the response only contains mobile providers which are activated.
    /// When <c>false</c>, only deactivated mobile providers are returned.
    /// Default: <b>All Mobile Providers</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
