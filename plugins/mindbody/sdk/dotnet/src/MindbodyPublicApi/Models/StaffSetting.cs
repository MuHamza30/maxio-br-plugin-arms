using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// contains the information about the staff settings.
/// </summary>
public record StaffSetting
{
    /// <summary>
    /// When <c>true</c>, <c>DisplayName</c> of the staff will be displayed.
    /// When <c>false</c>, <c>DisplayName</c> will be displayed as null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseStaffNicknames")]
    public bool? UseStaffNicknames { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the Name contains both the <c>FirstName</c> and <c>LastName</c> of the staff.
    /// When <c>false</c>, indicates that the Name contains only the <c>FirstName</c> of the staff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShowStaffLastNamesOnSchedules")]
    public bool? ShowStaffLastNamesOnSchedules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
