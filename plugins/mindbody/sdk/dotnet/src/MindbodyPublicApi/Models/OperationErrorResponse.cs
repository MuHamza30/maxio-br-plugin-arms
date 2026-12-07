using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents an error that occurred during a non-critical operation.
/// </summary>
public record OperationErrorResponse
{
    /// <summary>
    /// The name of the operation that failed (e.g., "CreditCardStorage", "WelcomeEmail", "MailingList", "ContactManagement", "ClientIndexes", "ClientRelationships").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operation")]
    public string? Operation { get; init; }

    /// <summary>
    /// A description of the error that occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
