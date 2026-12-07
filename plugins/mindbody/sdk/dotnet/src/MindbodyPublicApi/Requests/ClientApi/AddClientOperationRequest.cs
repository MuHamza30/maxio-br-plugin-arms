using MindbodyPublicApi.Models;

namespace MindbodyPublicApi.Requests.ClientApi;

/// <summary>
/// The inputs of the AddClient operation.
/// </summary>
public sealed record AddClientOperationRequest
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

    /// <summary>
    /// The <c>FirstName</c> and <c>LastName</c> parameters are always required in this request.
    ///             All other parameters are optional, but note that any of the optional parameters could be required by a particular business,
    ///             depending on how the business has configured the site settings. If <c>GetRequiredClientFields</c> returns <c>EmergContact</c> in the list of required fields,
    ///             then all emergency contact parameters are required, which includes <c>EmergencyContactInfoEmail</c>, <c>EmergencyContactInfoName</c>, <c>EmergencyContactInfoPhone</c>, and <c>EmergencyContactInfoRelationship</c>.
    /// </summary>
    public required AddClientRequest Body { get; init; }
}
