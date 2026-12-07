using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Contains information about an itinerary appointment.
/// </summary>
public record ItineraryEvent
{
    /// <summary>
    /// The prefered gender of the appointment provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GenderPreference")]
    public GenderPreferenceItineraryEvent? GenderPreference { get; init; }

    /// <summary>
    /// The duration of the appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// If a user has Complementary and Alternative Medicine features enabled, this property indicates the provider assigned to the appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderId")]
    public string? ProviderId { get; init; }

    /// <summary>
    /// The unique ID of the appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// The status of this appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusItineraryEvent? Status { get; init; }

    /// <summary>
    /// The date and time the appointment is to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The date and time the appointment is to end.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// Any notes associated with the appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member was requested specifically by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffRequested")]
    public bool? StaffRequested { get; init; }

    /// <summary>
    /// The ID of the program to which this appointment belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramId")]
    public int? ProgramId { get; init; }

    /// <summary>
    /// The ID of the session type of this appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeId")]
    public int? SessionTypeId { get; init; }

    /// <summary>
    /// The ID of the location where this appointment is to take place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The ID of the staff member providing the service for this appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Staff")]
    public AppointmentStaff? Staff { get; init; }

    /// <summary>
    /// The RSSID of the client who is booked for this appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this is the client's first appointment at this site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstAppointment")]
    public bool? FirstAppointment { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client should be added to a specific appointment waiting list.
    /// When <c>false</c>, the client should not be added to the waiting list.
    /// Default: *false*
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsWaitlist")]
    public bool? IsWaitlist { get; init; }

    /// <summary>
    /// The unique ID of the appointment waitlist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WaitlistEntryId")]
    public long? WaitlistEntryId { get; init; }

    /// <summary>
    /// The ID of the pass on the client's account that is to pay for this appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientServiceId")]
    public long? ClientServiceId { get; init; }

    /// <summary>
    /// The resources this appointment is to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<ResourceSlim>? Resources { get; init; }

    /// <summary>
    /// Any AddOns associated with the appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddOns")]
    public IReadOnlyList<AddOnSmall>? AddOns { get; init; }

    /// <summary>
    /// Online Description associated with the appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnlineDescription")]
    public string? OnlineDescription { get; init; }

    /// <summary>
    /// The preparation time in minutes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreparationTime")]
    public int? PreparationTime { get; init; }

    /// <summary>
    /// The finish time in minutes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FinishTime")]
    public int? FinishTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ItineraryEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GenderPreference.ValueEquals(other.GenderPreference)
            && Duration.ValueEquals(other.Duration)
            && ProviderId.ValueEquals(other.ProviderId)
            && Id.ValueEquals(other.Id)
            && Status.ValueEquals(other.Status)
            && StartDateTime.ValueEquals(other.StartDateTime)
            && EndDateTime.ValueEquals(other.EndDateTime)
            && Notes.ValueEquals(other.Notes)
            && StaffRequested.ValueEquals(other.StaffRequested)
            && ProgramId.ValueEquals(other.ProgramId)
            && SessionTypeId.ValueEquals(other.SessionTypeId)
            && LocationId.ValueEquals(other.LocationId)
            && StaffId.ValueEquals(other.StaffId)
            && Staff.ValueEquals(other.Staff)
            && ClientId.ValueEquals(other.ClientId)
            && FirstAppointment.ValueEquals(other.FirstAppointment)
            && IsWaitlist.ValueEquals(other.IsWaitlist)
            && WaitlistEntryId.ValueEquals(other.WaitlistEntryId)
            && ClientServiceId.ValueEquals(other.ClientServiceId)
            && Resources.ValueEquals(other.Resources)
            && AddOns.ValueEquals(other.AddOns)
            && OnlineDescription.ValueEquals(other.OnlineDescription)
            && PreparationTime.ValueEquals(other.PreparationTime)
            && FinishTime.ValueEquals(other.FinishTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GenderPreference);
        hash.AddValue(Duration);
        hash.AddValue(ProviderId);
        hash.AddValue(Id);
        hash.AddValue(Status);
        hash.AddValue(StartDateTime);
        hash.AddValue(EndDateTime);
        hash.AddValue(Notes);
        hash.AddValue(StaffRequested);
        hash.AddValue(ProgramId);
        hash.AddValue(SessionTypeId);
        hash.AddValue(LocationId);
        hash.AddValue(StaffId);
        hash.AddValue(Staff);
        hash.AddValue(ClientId);
        hash.AddValue(FirstAppointment);
        hash.AddValue(IsWaitlist);
        hash.AddValue(WaitlistEntryId);
        hash.AddValue(ClientServiceId);
        hash.AddValue(Resources);
        hash.AddValue(AddOns);
        hash.AddValue(OnlineDescription);
        hash.AddValue(PreparationTime);
        hash.AddValue(FinishTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
