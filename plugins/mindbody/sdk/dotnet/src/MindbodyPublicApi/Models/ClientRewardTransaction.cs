using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about the transaction details.
/// </summary>
public record ClientRewardTransaction
{
    /// <summary>
    /// The date and time when the points were earned or redeemed in the site local time zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionDateTime")]
    public DateTimeOffset? ActionDateTime { get; init; }

    /// <summary>
    /// Indicates if rewards were earned or redeemed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionClientRewardTransaction? Action { get; init; }

    /// <summary>
    /// The source of the reward transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public string? Source { get; init; }

    /// <summary>
    /// The unique identifier in the MINDBODY system for the <b>Source</b>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceID")]
    public long? SourceId { get; init; }

    /// <summary>
    /// The date and time when earned points expire. This is calculated based on site and client rewards settings. This date will be in the site local time zone and may be <b>null</b>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationDateTime")]
    public DateTimeOffset? ExpirationDateTime { get; init; }

    /// <summary>
    /// The amount of points the client earned or redeemed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Points")]
    public long? Points { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
