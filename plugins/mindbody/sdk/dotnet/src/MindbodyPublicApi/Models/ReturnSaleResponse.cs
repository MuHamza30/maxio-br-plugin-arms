using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// ReturnSaleResponse
/// </summary>
public record ReturnSaleResponse
{
    /// <summary>
    /// The returned sale ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnSaleID")]
    public long? ReturnSaleId { get; init; }

    /// <summary>
    /// The trainer ID who returned the sale
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrainerID")]
    public long? TrainerId { get; init; }

    /// <summary>
    /// The returned amount
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Amount")]
    public double? Amount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
