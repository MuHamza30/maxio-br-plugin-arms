using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Get Prospect Stages Request Model
/// </summary>
public record GetProspectStagesRequest
{
    /// <summary>
    /// When <c>true</c>, the response only contains prospect stages which are activated.
    /// When <c>false</c>, only deactivated prospect stages are returned.
    /// Default: <b>All Prospect Stages</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
