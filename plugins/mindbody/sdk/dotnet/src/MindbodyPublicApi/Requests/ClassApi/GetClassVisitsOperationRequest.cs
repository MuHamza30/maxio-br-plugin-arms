using System;

namespace MindbodyPublicApi.Requests.ClassApi;

/// <summary>
/// The inputs of the GetClassVisits operation.
/// </summary>
public sealed record GetClassVisitsOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The class ID.
    /// </summary>
    public required long RequestClassId { get; init; }

    /// <summary>
    /// When included in the request, only records modified on or after the <c>LastModifiedDate</c> specified are included in the response.
    /// </summary>
    public DateTimeOffset? RequestLastModifiedDate { get; init; }

    /// <summary>
    /// When <c>true</c>, the staff DisplayName will be populated based on site-level settings.
    /// When <c>false</c> or omitted, the staff DisplayName will contain only the FirstName.
    /// </summary>
    public bool? RequestUseSiteSettingsStaffName { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
