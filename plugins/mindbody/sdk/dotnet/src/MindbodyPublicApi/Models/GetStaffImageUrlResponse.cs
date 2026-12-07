using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A response object returned from the GetStaffImgURL API.
/// </summary>
public record GetStaffImageUrlResponse
{
    /// <summary>
    /// A staff member's image URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageURL")]
    public string? ImageUrl { get; init; }

    /// <summary>
    /// A staff member's mobile image URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MobileImageURL")]
    public string? MobileImageUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
