using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Core.Validation.Attributes;

namespace MindbodyPublicApi.Models;

public record AssignStaffSessionTypeRequest
{
    /// <summary>
    /// The ID of the staff member session type is getting assigned to. The staff member must be assignable to appointments or already be assigned to the session type in the request.
    /// </summary>
    [JsonPropertyName("StaffId")]
    [Minimum(1)]
    public required long StaffId { get; init; }

    /// <summary>
    /// The ID of the session type that is getting assigned to the staff member. The session type must be an appointment.
    /// </summary>
    [JsonPropertyName("SessionTypeId")]
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int SessionTypeId { get; init; }

    /// <summary>
    /// Indicates if assignment is active. Passing <c>false</c> is equivalent to deleting the assignment.
    /// </summary>
    [JsonPropertyName("Active")]
    public required bool Active { get; init; }

    /// <summary>
    /// The staff specific amount of time that a session of this type typically lasts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeLength")]
    public int? TimeLength { get; init; }

    /// <summary>
    /// Prep time in minutes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrepTime")]
    public int? PrepTime { get; init; }

    /// <summary>
    /// Finish time in minutes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FinishTime")]
    public int? FinishTime { get; init; }

    /// <summary>
    /// The pay rate type. Can be one of the following (case insensitive):
    ///    Percent
    ///    Flat
    ///    No Pay
    ///    If PayRateType is not provided in the request and the request is creating a completely new assignment (not editing an existing active or inactive assignment), then the staff member default pay rate and pay rate amount are used to create the assignment. Otherwise, the existing assignment values are used for any optional request parameters not included in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayRateType")]
    public string? PayRateType { get; init; }

    /// <summary>
    /// The pay rate amount for the specific staff member. It is parsed according to the PayRateType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayRateAmount")]
    public double? PayRateAmount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
