using System;

namespace MindbodyPublicApi.Requests.SaleApi;

/// <summary>
/// The inputs of the GetSales operation.
/// </summary>
public sealed record GetSalesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// Filters results to sales that happened before this date and time.
    /// </summary>
    public DateTimeOffset? RequestEndSaleDateTime { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// Filters results to sales paid for by the given payment method ID which indicates payment method(s) (i.e. cash, VISA, AMEX, Check, etc.).
    /// </summary>
    public int? RequestPaymentMethodId { get; init; }

    /// <summary>
    /// The sale ID associated with the particular item. It Filters results to the requested sale ID.
    /// </summary>
    public long? RequestSaleId { get; init; }

    /// <summary>
    /// Filters results to sales that happened after this date and time.
    /// </summary>
    public DateTimeOffset? RequestStartSaleDateTime { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
