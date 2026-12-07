using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record ApiErrorAddAvailabilitiesResponse
{
    /// <summary>
    /// The text of the message. Each message is specific to the error that caused it.
    /// For example, if the the error type is <c>InvalidFileFormat</c>,
    /// the message could say "The photo you attempted to upload is not a supported file type."
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    /// <summary>
    /// The type of error that occurred, for example, <c>ClientNotFound</c> or <c>InvalidClassId</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Code")]
    public string? Code { get; init; }

    /// <summary>
    /// An optional reason code that provides additional context for the error.
    /// For example, when Code is "ClassRequiresPayment", ReasonCode may be "UnpaidLimitExceeded"
    /// to indicate the booking failed because the client exceeded their unpaid booking limit.
    /// This field is only present for specific error scenarios and should be safely ignored
    /// if not recognized by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReasonCode")]
    public string? ReasonCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
