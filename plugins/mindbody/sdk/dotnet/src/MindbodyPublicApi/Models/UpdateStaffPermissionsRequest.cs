using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UpdateStaffPermissionsRequest
{
    /// <summary>
    /// The ID of the staff member whose permission you want to change. Staff member must have a login.
    /// </summary>
    [JsonPropertyName("StaffId")]
    public required long StaffId { get; init; }

    /// <summary>
    /// The name of the permission group.
    /// </summary>
    [JsonPropertyName("PermissionGroupName")]
    public required string PermissionGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
