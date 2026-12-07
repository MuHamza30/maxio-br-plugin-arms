using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// An appointment
/// </summary>
public record AppointmentWithoutStaff
{
    /// <summary>
    /// Prefered gender of appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GenderPreference")]
    public string? GenderPreference { get; init; }

    /// <summary>
    /// Duration of appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// If a user has Complementary and Alternative Medicine features enabled,
    /// this will allow a Provider ID to be assigned to an appointment.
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
    public StatusAppointment? Status { get; init; }

    /// <summary>
    /// The date and time the appointment will start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The date and time the appointment will end.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// The appointment notes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// Optional external key for api partners.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartnerExternalId")]
    public string? PartnerExternalId { get; init; }

    /// <summary>
    /// Whether the staff member was requested specifically by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffRequested")]
    public bool? StaffRequested { get; init; }

    /// <summary>
    /// The ID of the program this appointment belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramId")]
    public int? ProgramId { get; init; }

    /// <summary>
    /// The ID of the appointment waitlist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WaitlistEntryId")]
    public long? WaitlistEntryId { get; init; }

    /// <summary>
    /// The ID of the session type of this appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeId")]
    public int? SessionTypeId { get; init; }

    /// <summary>
    /// The ID of the location where this appointment will take place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// The ID of the staff member instructing this appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// The RSSID of the client booked for this appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// Whether this is the client's first appointment at the site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstAppointment")]
    public bool? FirstAppointment { get; init; }

    /// <summary>
    /// The ID of the pass on the client's account that is paying for this appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientServiceId")]
    public long? ClientServiceId { get; init; }

    /// <summary>
    /// The resources this appointment is using.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<Resource>? Resources { get; init; }

    /// <summary>
    /// The Add-Ons Associated with this appointment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddOns")]
    public IReadOnlyList<AddOnSmallAppointment>? AddOns { get; init; }

    /// <summary>
    /// Whether to add appointment to waitlist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsWaitlist")]
    public bool? IsWaitlist { get; init; }

    /// <summary>
    /// Online Description associated with the appointment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnlineDescription")]
    public string? OnlineDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppointmentWithoutStaff? other)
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
            && PartnerExternalId.ValueEquals(other.PartnerExternalId)
            && StaffRequested.ValueEquals(other.StaffRequested)
            && ProgramId.ValueEquals(other.ProgramId)
            && WaitlistEntryId.ValueEquals(other.WaitlistEntryId)
            && SessionTypeId.ValueEquals(other.SessionTypeId)
            && LocationId.ValueEquals(other.LocationId)
            && StaffId.ValueEquals(other.StaffId)
            && ClientId.ValueEquals(other.ClientId)
            && FirstAppointment.ValueEquals(other.FirstAppointment)
            && ClientServiceId.ValueEquals(other.ClientServiceId)
            && Resources.ValueEquals(other.Resources)
            && AddOns.ValueEquals(other.AddOns)
            && IsWaitlist.ValueEquals(other.IsWaitlist)
            && OnlineDescription.ValueEquals(other.OnlineDescription)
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
        hash.AddValue(PartnerExternalId);
        hash.AddValue(StaffRequested);
        hash.AddValue(ProgramId);
        hash.AddValue(WaitlistEntryId);
        hash.AddValue(SessionTypeId);
        hash.AddValue(LocationId);
        hash.AddValue(StaffId);
        hash.AddValue(ClientId);
        hash.AddValue(FirstAppointment);
        hash.AddValue(ClientServiceId);
        hash.AddValue(Resources);
        hash.AddValue(AddOns);
        hash.AddValue(IsWaitlist);
        hash.AddValue(OnlineDescription);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
