using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record SubstituteClassTeacherRequest
{
    /// <summary>
    /// The ID of the class to which a substitute teacher needs to be assigned.
    /// </summary>
    [JsonPropertyName("ClassId")]
    public required int ClassId { get; init; }

    /// <summary>
    /// The staff ID of the teacher to substitute.
    /// </summary>
    [JsonPropertyName("StaffId")]
    public required long StaffId { get; init; }

    /// <summary>
    /// When <c>true</c>, overrides any conflicts in the schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverrideConflicts")]
    public bool? OverrideConflicts { get; init; }

    /// <summary>
    /// When <c>true</c>, sends the client an automatic email about the substitution, if the client has opted to receive email.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendClientEmail")]
    public bool? SendClientEmail { get; init; }

    /// <summary>
    /// When <c>true</c>, sends the originally scheduled teacher an automatic email about the substitution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendOriginalTeacherEmail")]
    public bool? SendOriginalTeacherEmail { get; init; }

    /// <summary>
    /// When <c>true</c>, sends the substituted teacher an automatic email about the substitution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendSubstituteTeacherEmail")]
    public bool? SendSubstituteTeacherEmail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
