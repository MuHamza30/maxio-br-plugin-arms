using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Creates an add-on for an appointment
/// </summary>
public record AddAppointmentAddOnRequest
{
    /// <summary>
    /// When <c>true</c>, indicates that a payment should be applied to the appointment. Currently only ApplyPayment=false is implemented.
    /// Default: <b>true</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplyPayment")]
    public bool? ApplyPayment { get; init; }

    /// <summary>
    /// The appointment ID the add-on is getting added to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentId")]
    public long? AppointmentId { get; init; }

    /// <summary>
    /// The session type associated with the new appointment add-on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeId")]
    public int? SessionTypeId { get; init; }

    /// <summary>
    /// The ID of the staff member who is adding the new appointment add-on.
    /// Default: staff member performing the appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the method is to be validated, but no new appointment add-on data is added.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
