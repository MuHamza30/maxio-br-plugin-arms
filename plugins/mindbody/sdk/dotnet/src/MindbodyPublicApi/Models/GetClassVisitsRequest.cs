using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Get class visit request.
/// </summary>
public record GetClassVisitsRequest
{
    /// <summary>
    /// The class ID.
    /// </summary>
    [JsonPropertyName("ClassID")]
    public required long ClassId { get; init; }

    /// <summary>
    /// When included in the request, only records modified on or after the <c>LastModifiedDate</c> specified are included in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// When <c>true</c>, the staff DisplayName will be populated based on site-level settings.
    /// When <c>false</c> or omitted, the staff DisplayName will contain only the FirstName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseSiteSettingsStaffName")]
    public bool? UseSiteSettingsStaffName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
