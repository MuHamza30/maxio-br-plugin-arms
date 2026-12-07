using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about the reservation.
/// </summary>
public record Reservation
{
    /// <summary>
    /// The unique reservation ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationId")]
    public string? ReservationId { get; init; }

    /// <summary>
    /// The unique reservation external ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationExternalId")]
    public string? ReservationExternalId { get; init; }

    /// <summary>
    /// The unique class ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassId")]
    public string? ClassId { get; init; }

    /// <summary>
    /// The unique class external ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassExternalId")]
    public string? ClassExternalId { get; init; }

    /// <summary>
    /// The unique member external ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberExternalId")]
    public string? MemberExternalId { get; init; }

    /// <summary>
    /// Contains information about the reservation type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationType")]
    public string? ReservationType { get; init; }

    /// <summary>
    /// Contains information about the spot details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Spots")]
    public Spot? Spots { get; init; }

    /// <summary>
    /// Boolean value whether it is confirmed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsConfirmed")]
    public bool? IsConfirmed { get; init; }

    /// <summary>
    /// Contains information about the confirmation date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfirmationDate")]
    public DateTimeOffset? ConfirmationDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
