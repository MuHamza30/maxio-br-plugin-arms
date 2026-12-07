using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UpdateAppointmentRequest
{
    /// <summary>
    /// A unique ID for the appointment.
    /// </summary>
    [JsonPropertyName("AppointmentId")]
    public required long AppointmentId { get; init; }

    /// <summary>
    /// The end date and time of the new appointment.
    /// &lt;br /&gt;Default: <b>StartDateTime</b>, offset by the staff member’s default appointment duration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// The action taken to add this appointment. Possible values are: confirm, unconfirm, arrive, unarrive, cancel, latecancel, complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Execute")]
    public string? Execute { get; init; }

    /// <summary>
    /// The client’s service provider gender preference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GenderPreference")]
    public string? GenderPreference { get; init; }

    /// <summary>
    /// Any general notes about this appointment.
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
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTypeId")]
    public int? SessionTypeId { get; init; }

    /// <summary>
    /// The ID of the staff member who is adding the new appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// The start date and time of the new appointment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// When <c>true</c>, appointment will be updated with a current applicable client service from the clients account.
    /// &lt;br /&gt;Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplyPayment")]
    public bool? ApplyPayment { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the method is to be validated, but no new appointment data is added.
    /// &lt;br /&gt;Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateAppointmentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppointmentId.ValueEquals(other.AppointmentId)
            && EndDateTime.ValueEquals(other.EndDateTime)
            && Execute.ValueEquals(other.Execute)
            && GenderPreference.ValueEquals(other.GenderPreference)
            && Notes.ValueEquals(other.Notes)
            && PartnerExternalId.ValueEquals(other.PartnerExternalId)
            && ProviderId.ValueEquals(other.ProviderId)
            && ResourceIds.ValueEquals(other.ResourceIds)
            && SendEmail.ValueEquals(other.SendEmail)
            && SessionTypeId.ValueEquals(other.SessionTypeId)
            && StaffId.ValueEquals(other.StaffId)
            && StartDateTime.ValueEquals(other.StartDateTime)
            && ApplyPayment.ValueEquals(other.ApplyPayment)
            && Test.ValueEquals(other.Test)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AppointmentId);
        hash.AddValue(EndDateTime);
        hash.AddValue(Execute);
        hash.AddValue(GenderPreference);
        hash.AddValue(Notes);
        hash.AddValue(PartnerExternalId);
        hash.AddValue(ProviderId);
        hash.AddValue(ResourceIds);
        hash.AddValue(SendEmail);
        hash.AddValue(SessionTypeId);
        hash.AddValue(StaffId);
        hash.AddValue(StartDateTime);
        hash.AddValue(ApplyPayment);
        hash.AddValue(Test);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
