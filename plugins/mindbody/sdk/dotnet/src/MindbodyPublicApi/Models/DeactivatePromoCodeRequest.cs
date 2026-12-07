using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record DeactivatePromoCodeRequest
{
    /// <summary>
    /// The promocodeID
    /// </summary>
    [JsonPropertyName("PromotionId")]
    public required int PromotionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
