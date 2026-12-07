using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record AddAppointmentAddOnResponse
{
    /// <summary>
    /// This is the id of the main appointment we added on to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentId")]
    public long? AppointmentId { get; init; }

    /// <summary>
    /// This is the id for the newly created add-on appointment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddOnAppointmentId")]
    public long? AddOnAppointmentId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
