using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record SuspendContractRequest
{
    /// <summary>
    /// The ID of the client.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID of the sale of the contract.
    /// </summary>
    [JsonPropertyName("ClientContractId")]
    public required int ClientContractId { get; init; }

    /// <summary>
    /// ex. Illness, Injury, Vacation. (Note this can be customized by each studio).
    /// If provided, then Duration, DurationUnit, and SuspensionFee (if applicable) are automatically applied. Restrict Days are not supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspensionType")]
    public string? SuspensionType { get; init; }

    /// <summary>
    /// The contract suspension start date.
    /// Default: *today’s date*
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspensionStart")]
    public DateTimeOffset? SuspensionStart { get; init; }

    /// <summary>
    /// The number of (DurationUnit) the suspension lasts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The unit applied to Duration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DurationUnit")]
    public int? DurationUnit { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that suspension is open ended. Also, when <c>true</c>, then Duration and DurationUnit are ignored.
    /// Default: *false*
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenEnded")]
    public bool? OpenEnded { get; init; }

    /// <summary>
    /// The comments for suspending a contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspensionNotes")]
    public string? SuspensionNotes { get; init; }

    /// <summary>
    /// An optional charge that clients who wish to pause a contract for a set period of time can be charged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspensionFee")]
    public double? SuspensionFee { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
