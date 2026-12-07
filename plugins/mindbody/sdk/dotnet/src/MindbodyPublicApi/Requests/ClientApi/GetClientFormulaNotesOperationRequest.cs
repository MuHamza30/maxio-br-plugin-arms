namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientFormulaNotes operation.
/// </summary>
public sealed record GetClientFormulaNotesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The appointment ID of an appointment in the studio specified in the header of the request.
    /// </summary>
    public long? RequestAppointmentId { get; init; }

    /// <summary>
    /// The client ID of the client whose formula notes are being requested.
    /// </summary>
    public string? RequestClientId { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    public int? RequestLimit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    public int? RequestOffset { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
