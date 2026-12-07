using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Gift card layout
/// </summary>
public record GiftCardLayout
{
    /// <summary>
    /// The ID of the layout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LayoutId")]
    public int? LayoutId { get; init; }

    /// <summary>
    /// The name of the layout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LayoutName")]
    public string? LayoutName { get; init; }

    /// <summary>
    /// The URL of the layout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LayoutUrl")]
    public string? LayoutUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
