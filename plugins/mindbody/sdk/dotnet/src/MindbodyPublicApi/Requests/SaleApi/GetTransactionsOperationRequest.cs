using System;

namespace MindbodyPublicApi.Requests.SaleApi;

/// <summary>
/// The inputs of the GetTransactions operation.
/// </summary>
public sealed record GetTransactionsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// Filters results to the requested client ID.
    /// </summary>
    public long? RequestClientId { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Filters the transaction results with the ID number associated with the location of the sale.
    /// </summary>
    public int? RequestLocationId { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// Filters the transaction results with the ID number associated with the sale.
    /// </summary>
    public long? RequestSaleId { get; init; }

    /// <summary>
    /// Filters the transaction results by the estimated transaction status.
    /// </summary>
    public string? RequestStatus { get; init; }

    /// <summary>
    /// Filters the transaction results that happpened before this date and time.
    /// Default: <b>today’s date</b>
    /// </summary>
    public DateTimeOffset? RequestTransactionEndDateTime { get; init; }

    /// <summary>
    /// Filters the transaction results with the ID number generated when the sale is processed.
    /// </summary>
    public int? RequestTransactionId { get; init; }

    /// <summary>
    /// Filters the transaction results that happpened after this date and time.
    /// Default: <b>today’s date</b>
    /// </summary>
    public DateTimeOffset? RequestTransactionStartDateTime { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
