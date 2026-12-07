using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientServices operation.
/// </summary>
public sealed record GetClientServicesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// Filters results to only those pricing options that can be used to pay for this class.
    /// </summary>
    public int? RequestClassId { get; init; }

    /// <summary>
    /// Filters results to pricing options which are associated with one of the ClassScheduleIDs
    /// </summary>
    public IReadOnlyList<int>? RequestClassScheduleId { get; init; }

    /// <summary>
    /// Used by scalar cross-regional requests when a client is associated with more than ten sites. To change which ten sites are searched, change this offset value. Collection cross-regional requests require a value of 0. A value of 0 means that no sites are skipped and the first ten sites are returned. You can use the <c>CrossRegionalClientAssociations</c> value from <c>GET CrossRegionalClientAssociations</c> to determine how many sites the client is associated with. Note that you must always have <c>CrossRegionalLookup</c> set to <c>true</c> to use this parameter.&lt;br /&gt;
    /// Default: <b>0</b>
    ///
    /// For example, if a client is associated with 25 sites, you need to call <c>GetClientServices</c> three times, as follows:
    /// * Use <c>GET CrossRegionalClientAssociations</c> to determine how many sites a client is associated with, which tells you how many additional calls you need to make.
    /// * Either omit <c>ClientAssociatedSitesOffset</c> or set it to 0 to return the client’s services (pricing options) from sites 1-10.
    /// * Set <c>ClientAssociatedSitesOffset</c> to 10 to return the client pricing options from sites 11-20
    /// * Set <c>ClientAssociatedSitesOffset</c> to 20 to return the client pricing options from sites 21-25
    /// </summary>
    public int? RequestClientAssociatedSitesOffset { get; init; }

    /// <summary>
    /// The ID of the client to query. The results are a list of pricing options that the client has purchased. Note that “service” and “pricing option” are synonymous in this section of the documentation.
    /// </summary>
    public string? RequestClientId { get; init; }

    /// <summary>
    /// The IDs of the clients to query. The results are a list of pricing options that the clients have purchased.
    /// ClientId parameter takes priority over ClientIds due to backward compatibility.
    /// So if you want to use ClientIds, then ClientId needs to be empty.
    /// Either of ClientId or ClientIds need to be specified
    /// </summary>
    public IReadOnlyList<string>? RequestClientIds { get; init; }

    /// <summary>
    /// Used to retrieve client pricing options from multiple sites within an organization. Scalar requests search a maximum of ten associated sites unless <c>IgnoreCrossRegionalSiteLimit</c> is <c>true</c>, and can use <c>ClientAssociatedSitesOffset</c> to search additional sites. Collection requests fail when they resolve to more than ten sites and require an offset of 0; <c>IgnoreCrossRegionalSiteLimit</c> does not bypass that collection cap. Callers whose collection resolves to more than ten sites must retain or retry the scalar flow with <c>IgnoreCrossRegionalSiteLimit=true</c>. You can use <c>CrossRegionalClientAssociations</c> from <c>GET CrossRegionalClientAssociations</c> to determine how many sites a scalar client is associated with. A <c>SiteID</c> is returned in <c>ClientServices</c> when <c>CrossRegionalLookup</c> is <c>true</c>.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestCrossRegionalLookup { get; init; }

    /// <summary>
    /// Filters results to pricing options that are purchased on or before this date.
    ///  Default: <b>today’s date</b>
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// When this flag is set to <c>true</c>, will exclude inactive sites from the response.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestExcludeInactiveSites { get; init; }

    /// <summary>
    /// For scalar requests, specifies whether the cross-regional site limit should be ignored. Collection requests fail when they resolve to more than ten sites; this value never bypasses that cap. Callers that need more than ten resolved sites must retain or retry the scalar flow with this value set to <c>true</c>.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestIgnoreCrossRegionalSiteLimit { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Filters results to pricing options that can be used at the listed location IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestLocationIds { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// Filters results to pricing options that belong to one of the given program IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestProgramIds { get; init; }

    /// <summary>
    /// Filters results to pricing options that will pay for the given session type ID. Use this to find pricing options that will pay for a specific appointment type.
    /// </summary>
    public int? RequestSessionTypeId { get; init; }

    /// <summary>
    /// When <c>true</c>, includes active services only.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestShowActiveOnly { get; init; }

    /// <summary>
    /// Filters results to pricing options that are purchased on or after this date.
    /// Default: <b>today’s date</b>
    /// </summary>
    public DateTimeOffset? RequestStartDate { get; init; }

    /// <summary>
    /// The unique ID of the client to query. Note that UniqueClientId takes precedence over ClientId.
    /// </summary>
    public long? RequestUniqueClientId { get; init; }

    /// <summary>
    /// The Unique IDs of the clients to query. Note that UniqueClientIds collection takes precedence over ClientIds collection.
    /// </summary>
    public IReadOnlyList<long>? RequestUniqueClientIds { get; init; }

    /// <summary>
    /// When this flag is set to <c>true</c>, the date filtering will use activate date to filter the pricing options.
    /// When this flag is set to <c>false</c>, the date filtering will use purchase date to filter the pricing options.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestUseActivateDate { get; init; }

    /// <summary>
    /// A filter on the minimum number of visits a service can pay for.
    /// </summary>
    public int? RequestVisitCount { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
