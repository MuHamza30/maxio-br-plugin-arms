using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

public record UpcomingAutopayEvent
{
    /// <summary>
    /// The ID of the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientContractId")]
    public int? ClientContractId { get; init; }

    /// <summary>
    /// The amount charged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChargeAmount")]
    public double? ChargeAmount { get; init; }

    /// <summary>
    /// Subtotal before tax.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subtotal")]
    public double? Subtotal { get; init; }

    /// <summary>
    /// Tax amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tax")]
    public double? Tax { get; init; }

    /// <summary>
    /// The payment method.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentMethod")]
    public PaymentMethod? PaymentMethod { get; init; }

    /// <summary>
    /// The date and time of the next payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduleDate")]
    public DateTimeOffset? ScheduleDate { get; init; }

    /// <summary>
    /// The product id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductId")]
    public int? ProductId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
