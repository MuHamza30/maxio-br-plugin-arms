namespace MindbodyPublicApi.Requests.StaffApi;

/// <summary>
/// The inputs of the GetStaffImageUrl operation.
/// </summary>
public sealed record GetStaffImageUrlOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// The ID of the staff member whose image URL details you want to retrieve.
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
