using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record Transaction
{
    /// <summary>
    /// The transaction ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionId")]
    public int? TransactionId { get; init; }

    /// <summary>
    /// The sale ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaleId")]
    public long? SaleId { get; init; }

    /// <summary>
    /// The ID of the client who made the purchase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public long? ClientId { get; init; }

    /// <summary>
    /// The amount charged on the card
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Amount")]
    public double? Amount { get; init; }

    /// <summary>
    /// Whether it is settled or not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Settled")]
    public bool? Settled { get; init; }

    /// <summary>
    /// Status of the transaction
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// Time of card swiped
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionTime")]
    public DateTimeOffset? TransactionTime { get; init; }

    /// <summary>
    /// Time of card authorized
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthTime")]
    public DateTimeOffset? AuthTime { get; init; }

    /// <summary>
    /// The ID of the location where the sale takes place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// Merchant ID of the studio
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MerchantId")]
    public string? MerchantId { get; init; }

    /// <summary>
    /// Terminal ID used for payment. Not applicable for CNP/Bank
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminalId")]
    public string? TerminalId { get; init; }

    /// <summary>
    /// Expiry month of the card
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CardExpirationMonth")]
    public string? CardExpirationMonth { get; init; }

    /// <summary>
    /// Expiry year of the card
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CardExpirationYear")]
    public string? CardExpirationYear { get; init; }

    /// <summary>
    /// Last 4 digits of CC
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CCLastFour")]
    public string? CcLastFour { get; init; }

    /// <summary>
    /// Type of the card
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CardType")]
    public string? CardType { get; init; }

    /// <summary>
    /// Whether card is swiped or not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CCSwiped")]
    public bool? CcSwiped { get; init; }

    /// <summary>
    /// Customer’s ACH last 4 digits
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ACHLastFour")]
    public string? AchLastFour { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
