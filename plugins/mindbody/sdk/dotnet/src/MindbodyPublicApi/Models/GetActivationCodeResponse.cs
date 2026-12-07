using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetActivationCodeResponse
{
    /// <summary>
    /// An activation code used to provide access to a site’s business data through MINDBODY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActivationCode")]
    public string? ActivationCode { get; init; }

    /// <summary>
    /// A link to the Manage Credentials screen.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActivationLink")]
    public string? ActivationLink { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
