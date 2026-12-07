using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetStaffPermissionsRequest
{
    /// <summary>
    /// The ID of the staff member whose permissions you want to return.
    /// </summary>
    [JsonPropertyName("StaffId")]
    public required long StaffId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
