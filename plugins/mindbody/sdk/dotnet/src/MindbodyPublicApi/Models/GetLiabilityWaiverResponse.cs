using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

public record GetLiabilityWaiverResponse
{
    /// <summary>
    /// Contains Liability Waiver text for a site
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LiabilityWaiver")]
    public string? LiabilityWaiver { get; init; }

    /// <summary>
    /// When <c>true</c>, the site requires clients to accept the liability waiver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShowLiability")]
    public bool? ShowLiability { get; init; }

    /// <summary>
    /// The date and time, in UTC, when the liability waiver was last modified.
    /// Null when the site has no recorded modification date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModifiedDateTime")]
    public DateTimeOffset? ModifiedDateTime { get; init; }

    /// <summary>
    /// The number of <c>ExpireAfterUnit</c> units after which a client's acceptance of the waiver expires.
    /// Null when acceptances never expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpireAfter")]
    public int? ExpireAfter { get; init; }

    /// <summary>
    /// The unit of <c>ExpireAfter</c>.
    /// Possible values are:
    /// * Day
    /// * Month
    /// * Year
    ///
    /// Null when acceptances never expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpireAfterUnit")]
    public ExpireAfterUnit? ExpireAfterUnit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
