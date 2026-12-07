using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// request object for the GetAlternativePaymentMethods method.
/// </summary>
public record GetAlternativePaymentMethodsRequest
{
    /// <summary>
    /// The location ID
    /// Default: <b>null</b> (Online store location)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The client ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
