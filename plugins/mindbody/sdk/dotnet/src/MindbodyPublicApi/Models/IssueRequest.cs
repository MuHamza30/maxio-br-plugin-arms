using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// POST UserToken/Issue request
/// </summary>
public record IssueRequest
{
    /// <summary>
    /// The staff member’s username. The user must exist as staff, owner, or admin on the site in the SiteId header.
    /// If authentication succeeds but no matching staff record is found on that site, IssueToken returns HTTP 403 with error code StaffMemberNotFound.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    /// <summary>
    /// The staff member’s password for the username on the requested site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Password")]
    public string? Password { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
