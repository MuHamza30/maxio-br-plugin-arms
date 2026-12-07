using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Core.Validation.Attributes;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Request object for using the API to Earn or Redeem reward points
/// </summary>
public record UpdateClientRewardsRequest
{
    /// <summary>
    /// The ID of the client that is getting rewards earned or redeemed.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The amount of points the client is getting earned or redeemed, must be a positive number.
    /// </summary>
    [JsonPropertyName("Points")]
    [Minimum(1)]
    public required long Points { get; init; }

    /// <summary>
    /// If Action passed as <b>Earned</b>,
    ///
    /// possible values are:
    /// * Appointment Booking
    /// * Class Booking
    /// * Referral
    /// * Sale
    ///
    /// &lt;br /&gt;Omit if Action passed as <b>Redeemed</b>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public string? Source { get; init; }

    /// <summary>
    /// The unique identifier in the MINDBODY system for the <b>Source</b>. If Action is <b>Earned</b>, and an optional SourceID is provided, it is validated as follows:
    ///
    /// * If Source is Appointment Booking, then a provided SourceID must be a valid Visit.AppointmentId for the indicated Client.
    /// * If Source is <b>Class Booking</b>, then a provided SourceID must be a valid Visit.Id for the indicated client.
    /// * If Source is <b>Sale</b>, then a provided SourceID must be a valid Sale.Id for the indicated client.
    /// * If Source is <b>Referral</b>, then a provided SourceID must be a valid Client.Id (RelatedClientId) and have been referred by the indicated client (ClientRelationship.Id = -1).
    /// If Action is <b>Redeemed</b>, and an optional SourceID is provided, then SourceID must be a valid Sale.Id for the indicated client, and refers to the sale where the indicated points were redeemed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceId")]
    public long? SourceId { get; init; }

    /// <summary>
    /// Indicates if rewards are getting earned or redeemed.
    ///
    /// Possible values are:
    /// *Earned
    /// *Redeemed
    /// </summary>
    [JsonPropertyName("Action")]
    public required string Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the points were earned or redeemed in UTC format. This date may be in the past, however it may not be in the future.
    /// Default: <b>current date/time</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionDateTime")]
    public DateTimeOffset? ActionDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
