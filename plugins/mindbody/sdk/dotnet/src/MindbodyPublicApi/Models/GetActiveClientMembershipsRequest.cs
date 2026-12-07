using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetActiveClientMembershipsRequest
{
    /// <summary>
    /// The ID of the client for whom memberships are returned.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Unique ID of the client for whom memberships are returned. Note that UniqueClientId takes precedence over ClientId if both are provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueClientId")]
    public long? UniqueClientId { get; init; }

    /// <summary>
    /// Filters results to memberships that can be used to pay for scheduled services at that location. This parameter can not be passed when <c>CrossRegionalLookup</c> is <c>true</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// Used to retrieve a client’s memberships from multiple sites within an organization. When included and set to <c>true</c>, it searches a maximum of ten sites with which this client is associated. When a client is associated with more than ten sites, use <c>ClientAssociatedSitesOffset</c> as many times as needed to search the additional sites with which the client is associated. You can use the <c>CrossRegionalClientAssociations</c> value from <c>GET CrossRegionalClientAssociations</c> to determine how many sites the client is associated with. Note that a <c>SiteID</c> is returned and populated in the <c>ClientServices</c> response when <c>CrossRegionalLookup</c> is set to <c>true</c>.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossRegionalLookup")]
    public bool? CrossRegionalLookup { get; init; }

    /// <summary>
    /// Used to retrieve a client’s memberships from multiple sites within an organization when the client is associated with more than ten sites. To change which ten sites are searched, change this offset value. A value of 0 means that no sites are skipped and the first ten sites are returned. You can use the <c>CrossRegionalClientAssociations</c> value from <c>GET CrossRegionalClientAssociations</c> to determine how many sites the client is associated with. Note that you must always have <c>CrossRegionalLookup</c> set to <c>true</c> to use this parameter.&lt;br /&gt;
    /// Default: <b>0</b>
    ///
    /// For example, if a client is associated with 25 sites, you need to call GET <c>ActiveClientMemberships</c> three times, as follows:
    /// * Use GET <c>CrossRegionalClientAssociations</c> to determine how many sites a client is associated with, which tells you how many additional calls you need to make.
    /// * Either omit <c>ClientAssociatedSitesOffset</c> or set it to 0 to return the client’s memberships from sites 1-10
    /// * Set <c>ClientAssociatedSitesOffset</c> to 10 to return the client’s memberships from sites 11-20
    /// * Set <c>ClientAssociatedSitesOffset</c> to 20 to return the client’s memberships from sites 21-25
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientAssociatedSitesOffset")]
    public int? ClientAssociatedSitesOffset { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Limit")]
    public int? Limit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Offset")]
    public int? Offset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
