namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the GetClientReferralTypes operation.
/// </summary>
public sealed record GetClientReferralTypesOperationRequest
{
    /// <summary>
    /// version of the api.
    /// </summary>
    public string Version { get; init; } = "6";

    /// <summary>
    /// When <c>true</c>, filters the results to include subtypes and inactive referral types.&lt;br /&gt;
    /// When <c>false</c>, includes no subtypes and only active types.
    /// Default:<b>false</b>
    /// </summary>
    public bool? RequestIncludeInactive { get; init; }

    /// <summary>
    /// ID of the site from which to pull data.
    /// </summary>
    public string SiteId { get; init; } = "-99";

    /// <summary>
    /// A staff user authorization token.
    /// </summary>
    public string Authorization { get; init; } = "";
}
