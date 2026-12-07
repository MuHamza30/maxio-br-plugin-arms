using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record AcceptLiabilityWaiverRequest
{
    /// <summary>
    /// The ID of the client who accepted the liability waiver.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The <c>ModifiedDateTime</c> (UTC) returned by <c>GET site/liabilitywaiver</c> for the waiver text the client accepted.
    /// When the waiver changed after this date, the request fails with <c>409 WaiverVersionOutdated</c> and the client is not released.
    /// When omitted, or when the business has no recorded modification date, the version is not checked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WaiverVersionDateTime")]
    public DateTimeOffset? WaiverVersionDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
