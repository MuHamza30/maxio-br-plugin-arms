using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UpdateClientRequest
{
    /// <summary>
    /// A Client DTO with Suspension Information
    /// </summary>
    [JsonPropertyName("Client")]
    public required ClientWithSuspensionInfo Client
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When <c>true</c>, indicates that test mode is enabled. The method is validated, but no client data is added or updated.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// When <c>true</c>, the updated information is propagated to all of the region’s sites where the client has a profile, provided the subscriber's region is enabled for cross-regional client updates. If the subscriber belongs to a region that is not enabled for cross-regional client updates, the request is handled as a local update. If the subscriber does not belong to a region, the request returns a validation error instructing the caller to set <c>CrossRegionalUpdate</c> to <c>false</c> for a local update.&lt;br /&gt;
    /// When <c>false</c>, only the local client is updated.&lt;br /&gt;
    /// Default: <b>true</b>&lt;br /&gt;
    /// Important: When the subscriber's region is eligible for cross-regional client updates, the fields below automatically propagate cross-regionally when updated through the UpdateClient endpoint, regardless of whether CrossRegionalUpdate is <c>true</c> or <c>false</c>.
    ///  * <c>RSSID</c>
    ///  * <c>Prefix</c>
    ///  * <c>Name (First, Middle, Last, Nickname)</c>
    ///  * <c>Email</c>
    ///  * <c>Birthday</c>
    ///  * <c>Phone (Home, Mobile, Work, Extension)</c>
    ///  * <c>Address</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossRegionalUpdate")]
    public bool? CrossRegionalUpdate { get; init; }

    /// <summary>
    /// The new RSSID to be used for the client. Use <c>NewId</c> to assign a specific number to be a client’s ID. If that number is not available, the call returns an error. This RSSID must be unique within the subscriber’s site. If this is a cross-regional update, the RSSID must be unique across the region. If the requested number is already in use, an error is returned.
    /// Note: NewId value cannot fall within the reserved default ID range (100000000 -&amp;gt; 101000000)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewId")]
    public string? NewId { get; init; }

    /// <summary>
    /// The ID of the Lead Channel ID from lead management. If this is supplied then it will map lead channel on the lead management.
    /// If this is not supplied then it will have Publicapi LeadChannelId.
    /// This parameters required to track the lead channel if new client added to the location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LeadChannelId")]
    public int? LeadChannelId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
