using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UpdateStaffResponse
{
    /// <summary>
    /// The Staff
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Staff")]
    public Staff? Staff { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
