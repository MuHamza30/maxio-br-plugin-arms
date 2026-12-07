using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record SalePayment
{
    /// <summary>
    /// A unique identifier for this payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// The total amount of sales that were made on the sale date, including all payment methods that were used and taxes that were collected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Amount")]
    public double? Amount { get; init; }

    /// <summary>
    /// The method used to make this payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Method")]
    public int? Method { get; init; }

    /// <summary>
    /// The payment method type used for the client’s purchase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// Payment notes that are entered under the selected payment method in the Retail screen before completing the sale.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// The ID of transaction. Use this ID when calling the GET Transactions endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionId")]
    public int? TransactionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
