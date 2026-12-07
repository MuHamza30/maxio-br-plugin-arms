using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record AutopaySchedule
{
    /// <summary>
    /// Defines how often clients are charged. Possible values are:
    /// * SetNumberOfAutopays
    /// * MonthToMonth
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrequencyType")]
    public string? FrequencyType { get; init; }

    /// <summary>
    /// The interval of AutoPay frequency, combined with <c>FrequencyTimeUnit</c>. This value is null if <c>FrequencyType</c> is <c>MonthToMonth</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrequencyValue")]
    public int? FrequencyValue { get; init; }

    /// <summary>
    /// Defines the time unit that sets how often to run the AutoPay, combined with <c>FrequencyValue</c>. This value is null if <c>FrequencyType</c> is <c>MonthToMonth</c>. Possible values are:
    /// * Weekly
    /// * Monthly
    /// * Yearly
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FrequencyTimeUnit")]
    public string? FrequencyTimeUnit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
