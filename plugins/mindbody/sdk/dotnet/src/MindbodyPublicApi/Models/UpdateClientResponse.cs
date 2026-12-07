using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UpdateClientResponse
{
    /// <summary>
    /// A Client DTO with Suspension Information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Client")]
    public ClientWithSuspensionInfo? Client { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
