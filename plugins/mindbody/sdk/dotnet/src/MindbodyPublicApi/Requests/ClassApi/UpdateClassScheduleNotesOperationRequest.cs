using MindbodyPublicApi.Models;

namespace MindbodyPublicApi.Requests.ClassApi;

/// <summary>
/// The inputs of the UpdateClassScheduleNotes operation.
/// </summary>
public sealed record UpdateClassScheduleNotesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    public required int ClassScheduleId { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";

    public required UpdateClassScheduleNotesRequest Body { get; init; }
}
