using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record ApiErrorModel
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Code")]
    public string? Code { get; init; }

    /// <summary>
    /// An optional reason code that provides additional context for the error.
    /// For example, when Code is "ClassRequiresPayment", ReasonCode may be "UnpaidLimitExceeded"
    /// to indicate the booking failed because the client exceeded their unpaid booking limit.
    /// This field is only present for specific error scenarios.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReasonCode")]
    public string? ReasonCode { get; init; }

    /// <summary>
    /// The date and time, in UTC, when the business's liability waiver was last modified.
    /// Only present when Code is "WaiverVersionOutdated", and omitted from every other error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModifiedDateTime")]
    public DateTimeOffset? ModifiedDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
