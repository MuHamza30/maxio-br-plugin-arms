using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Represents a request to add a new appointment, including details such as client information, appointment timing, location, and additional preferences.
/// Supports two models: the legacy model (using SessionTypeId, StaffId, StartDateTime at the root level) or the itinerary model (using ItineraryEvents).
/// Only one model can be used per request.
/// </summary>
public record AddAppointmentRequest
{
    /// <summary>
    /// A list of events (services) to be booked as part of an itinerary.
    /// When provided, the legacy parameters (SessionTypeId, StaffId, StartDateTime) at the root level should not be used.
    /// Each event can have its own add-ons attached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ItineraryEvents")]
    public IReadOnlyList<ItineraryEventRequest>? ItineraryEvents { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that a payment should be applied to the appointment.
    /// &lt;br /&gt;Default: <b>true</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplyPayment")]
    public bool? ApplyPayment { get; init; }

    /// <summary>
    /// The RRSID of the client for whom the new appointment is being made.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The duration of the appointment. This parameter is used to change the default duration of an appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The end date and time of the new appointment. &lt;br /&gt;
    /// Default: <b>StartDateTime</b>, offset by the staff member’s default appointment duration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// The client’s service provider gender preference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GenderPreference")]
    public string? GenderPreference { get; init; }

    /// <summary>
    /// The ID of the location where the new appointment is to take place.
    /// </summary>
    [JsonPropertyName("LocationId")]
    public required int LocationId { get; init; }

    /// <summary>
    /// Any general notes about this appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// If a user has Complementary and Alternative Medicine features enabled, this parameter assigns a provider ID to the appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderId")]
    public string? ProviderId { get; init; }

    /// <summary>
    /// A list of resource IDs to associate with the new appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIds")]
    public IReadOnlyList<int>? ResourceIds { get; init; }

    /// <summary>
    /// Whether to send client an email for cancellations. An email is sent only if the client has an email address and automatic emails have been set up.
    /// &lt;br /&gt;Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendEmail")]
    public bool? SendEmail { get; init; }

    /// <summary>
    /// The session type associated with the new appointment.
    /// Required when using the legacy model (without ItineraryEvents).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeId")]
    public int? SessionTypeId { get; init; }

    /// <summary>
    /// The ID of the staff member who is adding the new appointment.
    /// Required when using the legacy model (without ItineraryEvents), unless IsWaitlist is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member was requested specifically by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffRequested")]
    public bool? StaffRequested { get; init; }

    /// <summary>
    /// The start date and time of the new appointment.
    /// Required when using the legacy model (without ItineraryEvents).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// When true, indicates that the method is to be validated, but no new appointment data is added.
    /// &lt;br /&gt;Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client should be added to a specific appointment waiting list.
    /// When <c>false</c>, the client should not be added to the waiting list.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsWaitlist")]
    public bool? IsWaitlist { get; init; }

    /// <summary>
    /// Optional external key for api partners.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartnerExternalId")]
    public string? PartnerExternalId { get; init; }

    /// <summary>
    /// A unique identifier for tracking the AddAppointmentRequest. This ID is not stored and is used to match each request with its corresponding response.
    /// The request object will also be returned in the response, with the same ID value.
    /// - For single requests, this value will be ignored.
    /// - For multiple requests, if no value is provided, the system will generate an identifier ranging from 0 to (number of requests - 1).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddAppointmentRequestId")]
    public int? AddAppointmentRequestId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddAppointmentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ItineraryEvents.ValueEquals(other.ItineraryEvents)
            && ApplyPayment.ValueEquals(other.ApplyPayment)
            && ClientId.ValueEquals(other.ClientId)
            && Duration.ValueEquals(other.Duration)
            && EndDateTime.ValueEquals(other.EndDateTime)
            && GenderPreference.ValueEquals(other.GenderPreference)
            && LocationId.ValueEquals(other.LocationId)
            && Notes.ValueEquals(other.Notes)
            && ProviderId.ValueEquals(other.ProviderId)
            && ResourceIds.ValueEquals(other.ResourceIds)
            && SendEmail.ValueEquals(other.SendEmail)
            && SessionTypeId.ValueEquals(other.SessionTypeId)
            && StaffId.ValueEquals(other.StaffId)
            && StaffRequested.ValueEquals(other.StaffRequested)
            && StartDateTime.ValueEquals(other.StartDateTime)
            && Test.ValueEquals(other.Test)
            && IsWaitlist.ValueEquals(other.IsWaitlist)
            && PartnerExternalId.ValueEquals(other.PartnerExternalId)
            && AddAppointmentRequestId.ValueEquals(other.AddAppointmentRequestId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ItineraryEvents);
        hash.AddValue(ApplyPayment);
        hash.AddValue(ClientId);
        hash.AddValue(Duration);
        hash.AddValue(EndDateTime);
        hash.AddValue(GenderPreference);
        hash.AddValue(LocationId);
        hash.AddValue(Notes);
        hash.AddValue(ProviderId);
        hash.AddValue(ResourceIds);
        hash.AddValue(SendEmail);
        hash.AddValue(SessionTypeId);
        hash.AddValue(StaffId);
        hash.AddValue(StaffRequested);
        hash.AddValue(StartDateTime);
        hash.AddValue(Test);
        hash.AddValue(IsWaitlist);
        hash.AddValue(PartnerExternalId);
        hash.AddValue(AddAppointmentRequestId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
