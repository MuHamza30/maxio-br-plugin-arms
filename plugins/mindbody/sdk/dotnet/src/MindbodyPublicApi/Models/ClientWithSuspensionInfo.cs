using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A Client DTO with Suspension Information
/// </summary>
public record ClientWithSuspensionInfo
{
    /// <summary>
    /// A Client DTO with Suspension Information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuspensionInfo")]
    public ClientSuspensionInfo? SuspensionInfo { get; init; }

    /// <summary>
    /// The gender of staff member with whom the client prefers to book appointments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentGenderPreference")]
    public AppointmentGenderPreferenceVariantHlpdqb? AppointmentGenderPreference { get; init; }

    /// <summary>
    /// The client’s date of birth.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthDate")]
    public DateTimeOffset? BirthDate { get; init; }

    /// <summary>
    /// The client’s country.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Country")]
    public string? Country { get; init; }

    /// <summary>
    /// The date the client’s profile was created and added to the business, either by the client from the online store, or by a staff member. This value always returns in the format <c>yyyy-mm-ddThh:mm:ss:ms</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// Contains information about the custom fields used for clients in the business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomClientFields")]
    public IReadOnlyList<CustomClientFieldValue>? CustomClientFields { get; init; }

    /// <summary>
    /// A client credit card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientCreditCard")]
    public ClientCreditCard? ClientCreditCard { get; init; }

    /// <summary>
    /// Contains the IDs of the client’s assigned ClientIndexes and ClientIndexValues.
    ///
    /// If an index is already assigned to the client, it is overwritten with the passed index value. You cannot currently remove client indexes using the Public API. Only the indexes passed in the request are returned in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientIndexes")]
    public IReadOnlyList<AssignedClientIndex>? ClientIndexes { get; init; }

    /// <summary>
    /// Contains information about the relationship between two clients.
    ///
    /// This parameter does not include all of the relationships assigned to the client, only the ones passed in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRelationships")]
    public IReadOnlyList<ClientRelationship>? ClientRelationships { get; init; }

    /// <summary>
    /// The date of the client’s first booked appointment at the business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstAppointmentDate")]
    public DateTimeOffset? FirstAppointmentDate { get; init; }

    /// <summary>
    /// The date of the clients first booked class at the business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstClassDate")]
    public DateTimeOffset? FirstClassDate { get; init; }

    /// <summary>
    /// The client’s first name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The client’s ID, as configured by the business owner. This is the client’s barcode ID if the business owner assigns barcodes to clients. This ID is used throughout the Public API for client-related Public API calls. When used in a POST <c>UpdateClient</c> request, the <c>Id</c> is used to identify the client for the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client should be marked as a company at the business.&lt;br /&gt;
    /// When <c>false</c>, indicates the client is an individual and does not represent a company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsCompany")]
    public bool? IsCompany { get; init; }

    /// <summary>
    /// This value is set only if the business owner allows individuals to be prospects.&lt;br /&gt;
    /// When <c>true</c>, indicates that the client should be marked as a prospect for the business.&lt;br /&gt;
    /// When <c>false</c>, indicates that the client should not be marked as a prospect for the business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsProspect")]
    public bool? IsProspect { get; init; }

    /// <summary>
    /// The client’s last name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Liability")]
    public Liability? Liability { get; init; }

    /// <summary>
    /// Passing <c>true</c> sets the client’s liability information as follows:
    /// * <c>IsReleased</c> is set to <c>true</c>.
    /// * <c>AgreementDate</c> is set to the time zone of the business when the call was processed.
    /// * <c>ReleasedBy</c> is set to <c>null</c> if the call is made by the client, <c>0</c> if the call was made by the business owner, or to a specific staff member’s ID if a staff member made the call.
    /// Passing <c>false</c> sets the client’s liability information as follows:
    /// * <c>IsReleased</c> is set to <c>false</c>.
    /// * <c>AgreementDate</c> is set to <c>null</c>.
    /// * <c>ReleasedBy</c> is set to <c>null</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LiabilityRelease")]
    public bool? LiabilityRelease { get; init; }

    /// <summary>
    /// The ID of the <see href="https://support.mindbodyonline.com/s/article/203259703-Membership-Setup-screen?language=en_US">membership icon</see> displayed next to the client’s name, if the client has a membership on their account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MembershipIcon")]
    public int? MembershipIcon { get; init; }

    /// <summary>
    /// The client’s mobile provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MobileProvider")]
    public int? MobileProvider { get; init; }

    /// <summary>
    /// Any notes entered on the client’s account by staff members. This value should never be shown to clients unless the business owner has a specific reason for showing them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// The client’s state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The client’s system-generated ID at the business. This value cannot be changed by business owners and is always unique across all clients at the business. This ID is not widely used in the Public API, but can be used by your application to uniquely identify clients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueId")]
    public long? UniqueId { get; init; }

    /// <summary>
    /// The UTC date and time when the client’s information was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDateTime")]
    public DateTimeOffset? LastModifiedDateTime { get; init; }

    /// <summary>
    /// Contains any red alert information entered by the business owner for the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedAlert")]
    public string? RedAlert { get; init; }

    /// <summary>
    /// Contains any yellow alert information entered by the business owner for the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YellowAlert")]
    public string? YellowAlert { get; init; }

    /// <summary>
    /// The client’s middle name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MiddleName")]
    public string? MiddleName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProspectStage")]
    public ProspectStage? ProspectStage { get; init; }

    /// <summary>
    /// The client’s email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Email")]
    public string? Email { get; init; }

    /// <summary>
    /// The client’s mobile phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MobilePhone")]
    public string? MobilePhone { get; init; }

    /// <summary>
    /// The client’s home phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePhone")]
    public string? HomePhone { get; init; }

    /// <summary>
    /// The client’s work phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkPhone")]
    public string? WorkPhone { get; init; }

    /// <summary>
    /// The client’s current <see href="https://mindbody-online-support.force.com/support/s/article/203262013-Adding-account-payments-video-tutorial?language=en_US">account balance</see>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountBalance")]
    public double? AccountBalance { get; init; }

    /// <summary>
    /// The first line of the client’s street address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressLine1")]
    public string? AddressLine1 { get; init; }

    /// <summary>
    /// The second line of the client’s street address, if needed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressLine2")]
    public string? AddressLine2 { get; init; }

    /// <summary>
    /// The client’s city.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The client’s postal code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostalCode")]
    public string? PostalCode { get; init; }

    /// <summary>
    /// The client’s work phone extension number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkExtension")]
    public string? WorkExtension { get; init; }

    /// <summary>
    /// Specifies how the client was referred to the business. You can get a list of possible strings using the <c>GetClientReferralTypes</c> endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferredBy")]
    public string? ReferredBy { get; init; }

    /// <summary>
    /// The URL of the client’s photo for the client profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhotoUrl")]
    public string? PhotoUrl { get; init; }

    /// <summary>
    /// The name of the client’s emergency contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmergencyContactInfoName")]
    public string? EmergencyContactInfoName { get; init; }

    /// <summary>
    /// The email address of the client’s emergency contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmergencyContactInfoEmail")]
    public string? EmergencyContactInfoEmail { get; init; }

    /// <summary>
    /// The phone number of the client’s emergency contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmergencyContactInfoPhone")]
    public string? EmergencyContactInfoPhone { get; init; }

    /// <summary>
    /// The client’s relationship with the emergency contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmergencyContactInfoRelationship")]
    public string? EmergencyContactInfoRelationship { get; init; }

    /// <summary>
    /// The gender of the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gender")]
    public string? Gender { get; init; }

    /// <summary>
    /// The last <see href="https://support.mindbodyonline.com/s/article/203259903-Appointments-Formula-notes?language=en_US">formula note</see> entered for the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastFormulaNotes")]
    public string? LastFormulaNotes { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client’s profile is marked as active on the site.&lt;br /&gt;
    /// When <c>false</c>, the client’s profile is inactive.
    /// Defaults to <c>true</c> based on the assumption that if a client is currently inactive OR is to be marked inactive, this property will explicitly be mapped/set to <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// A list of sales representatives.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalesReps")]
    public IReadOnlyList<SalesRep>? SalesReps { get; init; }

    /// <summary>
    /// The status of the client in the business. Possible values are:
    /// * Declined
    /// * Non-Member
    /// * Active
    /// * Expired
    /// * Suspended
    /// * Terminated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The action taken.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionVariantHxzhiv? Action { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client has opted to receive general account notifications by email. This property is editable.
    /// &lt;br /&gt;Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendAccountEmails")]
    public bool? SendAccountEmails { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client has opted to receive general account notifications by text message. This parameter cannot be updated by developers. If included in a request, it is ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendAccountTexts")]
    public bool? SendAccountTexts { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client has opted to receive promotional notifications by email. This property is editable.
    /// &lt;br /&gt;Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendPromotionalEmails")]
    public bool? SendPromotionalEmails { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client has opted to receive promotional notifications by text message. This parameter cannot be updated by developers. If included in a request, it is ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendPromotionalTexts")]
    public bool? SendPromotionalTexts { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client has opted to receive schedule notifications by email. This property is editable.
    /// &lt;br /&gt;Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendScheduleEmails")]
    public bool? SendScheduleEmails { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client has opted to receive schedule notifications by text message. This parameter cannot be updated by developers. If included in a request, it is ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendScheduleTexts")]
    public bool? SendScheduleTexts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeLocation")]
    public Location? HomeLocation { get; init; }

    /// <summary>
    /// The clients locker number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LockerNumber")]
    public string? LockerNumber { get; init; }

    /// <summary>
    /// Represents a client's type classification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientType")]
    public ClientType? ClientType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClientWithSuspensionInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuspensionInfo.ValueEquals(other.SuspensionInfo)
            && AppointmentGenderPreference.ValueEquals(other.AppointmentGenderPreference)
            && BirthDate.ValueEquals(other.BirthDate)
            && Country.ValueEquals(other.Country)
            && CreationDate.ValueEquals(other.CreationDate)
            && CustomClientFields.ValueEquals(other.CustomClientFields)
            && ClientCreditCard.ValueEquals(other.ClientCreditCard)
            && ClientIndexes.ValueEquals(other.ClientIndexes)
            && ClientRelationships.ValueEquals(other.ClientRelationships)
            && FirstAppointmentDate.ValueEquals(other.FirstAppointmentDate)
            && FirstClassDate.ValueEquals(other.FirstClassDate)
            && FirstName.ValueEquals(other.FirstName)
            && Id.ValueEquals(other.Id)
            && IsCompany.ValueEquals(other.IsCompany)
            && IsProspect.ValueEquals(other.IsProspect)
            && LastName.ValueEquals(other.LastName)
            && Liability.ValueEquals(other.Liability)
            && LiabilityRelease.ValueEquals(other.LiabilityRelease)
            && MembershipIcon.ValueEquals(other.MembershipIcon)
            && MobileProvider.ValueEquals(other.MobileProvider)
            && Notes.ValueEquals(other.Notes)
            && State.ValueEquals(other.State)
            && UniqueId.ValueEquals(other.UniqueId)
            && LastModifiedDateTime.ValueEquals(other.LastModifiedDateTime)
            && RedAlert.ValueEquals(other.RedAlert)
            && YellowAlert.ValueEquals(other.YellowAlert)
            && MiddleName.ValueEquals(other.MiddleName)
            && ProspectStage.ValueEquals(other.ProspectStage)
            && Email.ValueEquals(other.Email)
            && MobilePhone.ValueEquals(other.MobilePhone)
            && HomePhone.ValueEquals(other.HomePhone)
            && WorkPhone.ValueEquals(other.WorkPhone)
            && AccountBalance.ValueEquals(other.AccountBalance)
            && AddressLine1.ValueEquals(other.AddressLine1)
            && AddressLine2.ValueEquals(other.AddressLine2)
            && City.ValueEquals(other.City)
            && PostalCode.ValueEquals(other.PostalCode)
            && WorkExtension.ValueEquals(other.WorkExtension)
            && ReferredBy.ValueEquals(other.ReferredBy)
            && PhotoUrl.ValueEquals(other.PhotoUrl)
            && EmergencyContactInfoName.ValueEquals(other.EmergencyContactInfoName)
            && EmergencyContactInfoEmail.ValueEquals(other.EmergencyContactInfoEmail)
            && EmergencyContactInfoPhone.ValueEquals(other.EmergencyContactInfoPhone)
            && EmergencyContactInfoRelationship.ValueEquals(other.EmergencyContactInfoRelationship)
            && Gender.ValueEquals(other.Gender)
            && LastFormulaNotes.ValueEquals(other.LastFormulaNotes)
            && Active.ValueEquals(other.Active)
            && SalesReps.ValueEquals(other.SalesReps)
            && Status.ValueEquals(other.Status)
            && Action.ValueEquals(other.Action)
            && SendAccountEmails.ValueEquals(other.SendAccountEmails)
            && SendAccountTexts.ValueEquals(other.SendAccountTexts)
            && SendPromotionalEmails.ValueEquals(other.SendPromotionalEmails)
            && SendPromotionalTexts.ValueEquals(other.SendPromotionalTexts)
            && SendScheduleEmails.ValueEquals(other.SendScheduleEmails)
            && SendScheduleTexts.ValueEquals(other.SendScheduleTexts)
            && HomeLocation.ValueEquals(other.HomeLocation)
            && LockerNumber.ValueEquals(other.LockerNumber)
            && ClientType.ValueEquals(other.ClientType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuspensionInfo);
        hash.AddValue(AppointmentGenderPreference);
        hash.AddValue(BirthDate);
        hash.AddValue(Country);
        hash.AddValue(CreationDate);
        hash.AddValue(CustomClientFields);
        hash.AddValue(ClientCreditCard);
        hash.AddValue(ClientIndexes);
        hash.AddValue(ClientRelationships);
        hash.AddValue(FirstAppointmentDate);
        hash.AddValue(FirstClassDate);
        hash.AddValue(FirstName);
        hash.AddValue(Id);
        hash.AddValue(IsCompany);
        hash.AddValue(IsProspect);
        hash.AddValue(LastName);
        hash.AddValue(Liability);
        hash.AddValue(LiabilityRelease);
        hash.AddValue(MembershipIcon);
        hash.AddValue(MobileProvider);
        hash.AddValue(Notes);
        hash.AddValue(State);
        hash.AddValue(UniqueId);
        hash.AddValue(LastModifiedDateTime);
        hash.AddValue(RedAlert);
        hash.AddValue(YellowAlert);
        hash.AddValue(MiddleName);
        hash.AddValue(ProspectStage);
        hash.AddValue(Email);
        hash.AddValue(MobilePhone);
        hash.AddValue(HomePhone);
        hash.AddValue(WorkPhone);
        hash.AddValue(AccountBalance);
        hash.AddValue(AddressLine1);
        hash.AddValue(AddressLine2);
        hash.AddValue(City);
        hash.AddValue(PostalCode);
        hash.AddValue(WorkExtension);
        hash.AddValue(ReferredBy);
        hash.AddValue(PhotoUrl);
        hash.AddValue(EmergencyContactInfoName);
        hash.AddValue(EmergencyContactInfoEmail);
        hash.AddValue(EmergencyContactInfoPhone);
        hash.AddValue(EmergencyContactInfoRelationship);
        hash.AddValue(Gender);
        hash.AddValue(LastFormulaNotes);
        hash.AddValue(Active);
        hash.AddValue(SalesReps);
        hash.AddValue(Status);
        hash.AddValue(Action);
        hash.AddValue(SendAccountEmails);
        hash.AddValue(SendAccountTexts);
        hash.AddValue(SendPromotionalEmails);
        hash.AddValue(SendPromotionalTexts);
        hash.AddValue(SendScheduleEmails);
        hash.AddValue(SendScheduleTexts);
        hash.AddValue(HomeLocation);
        hash.AddValue(LockerNumber);
        hash.AddValue(ClientType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
