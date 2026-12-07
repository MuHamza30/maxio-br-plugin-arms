using MindbodyPublicApi.Models;

namespace MindbodyPublicApi.Requests.ClassApi;

/// <summary>
/// The inputs of the SubstituteClassTeacher operation.
/// </summary>
public sealed record SubstituteClassTeacherOperationRequest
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

    public required SubstituteClassTeacherRequest Body { get; init; }
}
