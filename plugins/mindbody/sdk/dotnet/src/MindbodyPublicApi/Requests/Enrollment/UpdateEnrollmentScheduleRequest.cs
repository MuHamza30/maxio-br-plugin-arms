using MindbodyPublicApi.Models;

namespace MindbodyPublicApi.Requests.Enrollment;

/// <summary>
/// The inputs of the UpdateEnrollmentSchedule operation.
/// </summary>
public sealed record UpdateEnrollmentScheduleRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";

    public required UpdateClassEnrollmentScheduleRequest Body { get; init; }
}
