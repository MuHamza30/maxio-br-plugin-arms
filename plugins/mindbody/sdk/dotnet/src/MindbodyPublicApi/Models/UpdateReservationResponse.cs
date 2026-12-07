using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about the update reservation response.
/// </summary>
public record UpdateReservationResponse
{
    /// <summary>
    /// Contains information about the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reservation")]
    public Reservation? Reservation { get; init; }

    /// <summary>
    /// Contains information about the response message detail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResponseDetails")]
    public ResponseDetails? ResponseDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
