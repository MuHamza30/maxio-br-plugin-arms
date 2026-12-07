using System;
using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientCompleteInfo operation.
/// </summary>
public sealed record GetClientCompleteInfoOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// Filters results to client with these ID.
    /// </summary>
    public required string RequestClientId { get; init; }

    /// <summary>
    /// Used to retrieve a client’s pricing options from multiple sites within an organization when the client is associated with more than ten sites. To change which ten sites are searched, change this offset value. A value of 0 means that no sites are skipped and the first ten sites are returned. You can use the <c>CrossRegionalClientAssociations</c> value from <c>GET CrossRegionalClientAssociations</c> to determine how many sites the client is associated with. Note that you must always have <c>CrossRegionalLookup</c> set to <c>true</c> to use this parameter.&lt;br /&gt;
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
    /// Used to retrieve a clients pricing options from multiple sites within an organization.When included and set to <c>true</c>,
    /// it searches a maximum of ten sites with which this client is associated.When a client is associated with more than ten sites, use <c>ClientAssociatedSitesOffset</c> as many times as needed to search the additional sites with which the client is associated.
    /// You can use the <c>CrossRegionalClientAssociations</c> value from <c>GET CrossRegionalClientAssociations</c> to determine how many sites the client is associated with.
    /// Note that a <c>SiteID</c> is returned and populated in the <c>ClientServices</c> response when <c>CrossRegionalLookup</c> is set to <c>true</c>.
    ///  Default: <b>false</b>
    /// </summary>
    public bool? RequestCrossRegionalLookup { get; init; }

    /// <summary>
    /// Filters results to pricing options that are purchased on or before this date.
    /// Default: <b>today’s date</b>.
    /// </summary>
    public DateTimeOffset? RequestEndDate { get; init; }

    /// <summary>
    /// When this flag is set to <c>true</c>, will exclude inactive sites from the response
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestExcludeInactiveSites { get; init; }

    /// <summary>
    /// Used to retrieve list of purchased services, contract details, membership details and arrival programs for a specific client.
    /// Default <c>ClientServices</c>, <c>ClientContracts</c>, <c>ClientMemberships</c> and <c>ClientArrivals</c> will be returned when <c>RequiredClientDatais</c> not set.
    /// When <c>RequiredClientData</c> is set to <c>Contracts</c> then only <c>ClientContracts</c> will be returned in the response.
    /// When <c>RequiredClientData</c> is set to Services then only <c>ClientServices</c> will be returned in the response.
    /// When <c>RequiredClientData</c> is set to <c>Memberships</c> then only <c>ClientMemberships</c> will be returned in the response.
    /// When <c>RequiredClientData</c> is set to <c>ArrivalPrograms</c> then only <c>ClientArrivals</c> will be returned in the response.
    /// </summary>
    public IReadOnlyList<string>? RequestRequiredClientData { get; init; }

    /// <summary>
    /// When <c>true</c>, includes active services only. Set this field to <c>true</c> when trying to determine if a client has a
    /// service that can pay for a class or appointment.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestShowActiveOnly { get; init; }

    /// <summary>
    /// Filters results to pricing options that are purchased on or after this date.
    /// Default: <b>today’s date</b>.
    /// </summary>
    public DateTimeOffset? RequestStartDate { get; init; }

    /// <summary>
    /// The unique ID of the client who is viewing this class list.
    /// </summary>
    public long? RequestUniqueClientId { get; init; }

    /// <summary>
    /// When this flag is set to <c>true</c>, the date filtering will use activate date to filter the pricing options.
    /// When this flag is set to <c>false</c>, the date filtering will use purchase date to filter the pricing options.
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestUseActivateDate { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";

    /// <summary>
    /// A consumers authorization token to replace the need of clientId in the request.
    /// </summary>
    public string ConsumerIdentityToken { get; init; } = "";
}
