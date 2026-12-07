using System.Collections.Generic;

namespace MindbodyPublicApi.Requests.SaleApi;

/// <summary>
/// The inputs of the GetServices operation.
/// </summary>
public sealed record GetServicesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// Filters to the pricing options for the specified class ID.
    /// </summary>
    public int? RequestClassId { get; init; }

    /// <summary>
    /// Filters to the pricing options for the specified class schedule ID.
    /// </summary>
    public int? RequestClassScheduleId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that pricing options of related programs are omitted from the response.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestHideRelatedPrograms { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the filtered pricing option list includes discontinued pricing options.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestIncludeDiscontinued { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the filtered pricing option list includes sale in contract only pricing options.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    public bool? RequestIncludeSaleInContractOnly { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// When specified, for each returned pricing option, <c>TaxRate</c> and <c>TaxIncluded</c> are calculated according to the specified location. Note that this does not filter results to only services provided at the given location, and for locations where Value-Added Tax (VAT) rules apply, the <c>TaxRate</c> is set to zero.
    /// </summary>
    public int? RequestLocationId { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// Filters to pricing options with the specified program IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestProgramIds { get; init; }

    /// <summary>
    /// When <c>true</c>, filters the pricing options to display only those available for online purchase.
    /// This parameter is only applicable in Business Mode (when a staff authentication header is included) and ignored in Consumer Mode (when no authentication header is passed).
    /// &lt;br /&gt;Default: <c>false</c> (for staff users)
    /// &lt;br /&gt;Business Mode: This parameter controls the filtering behavior. Staff users can set this to <c>true</c>
    /// to show only pricing options that can be sold online, or <c>false</c> to show all available pricing options.
    /// &lt;br /&gt;Consumer Mode: This value is automatically set to <c>true</c> and cannot be overridden,
    /// ensuring consumers only see pricing options available for online purchase.
    /// </summary>
    public bool? RequestSellOnline { get; init; }

    /// <summary>
    /// Filters to the pricing options with the specified IDs. In this context, service and pricing option are used interchangeably. These are the <c>PurchasedItems[].Id</c> returned from GET Sales.
    /// </summary>
    public IReadOnlyList<string>? RequestServiceIds { get; init; }

    /// <summary>
    /// Filters to the pricing options with the specified session types IDs.
    /// </summary>
    public IReadOnlyList<int>? RequestSessionTypeIds { get; init; }

    /// <summary>
    /// Sets <c>Price</c> and <c>OnlinePrice</c> to the particular pricing of a specific staff member, if allowed by the business.
    /// </summary>
    public long? RequestStaffId { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
