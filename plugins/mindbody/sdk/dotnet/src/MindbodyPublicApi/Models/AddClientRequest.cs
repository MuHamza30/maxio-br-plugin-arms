using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

public record AddClientRequest
{
    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountBalance")]
    public double? AccountBalance { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionAddClientRequest? Action { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// The first line of the client’s street address.
    /// Used for the client’s primary address on file.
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
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApptGenderPrefMale")]
    public bool? ApptGenderPrefMale { get; init; }

    /// <summary>
    /// The client’s date of birth.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthDate")]
    public DateTimeOffset? BirthDate { get; init; }

    /// <summary>
    /// The client’s city for the primary address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// A client credit card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientCreditCard")]
    public ClientCreditCard? ClientCreditCard { get; init; }

    /// <summary>
    /// Contains a list of the indexes and client index values to be assigned to the client.
    /// If an index is already assigned to the client, it is overwritten with the passed index value. You cannot currently remove client indexes using the Public API.
    /// This operation is performed after the client is created and may fail independently, resulting in a <c>PartialSuccess</c> response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientIndexes")]
    public IReadOnlyList<AssignedClientIndex>? ClientIndexes { get; init; }

    /// <summary>
    /// Contains information about client relationships that were added or updated for the client. This parameter does not include all of the relationships assigned to the client, only the ones passed in the request.
    /// This operation is performed after the client is created and may fail independently, resulting in a <c>PartialSuccess</c> response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRelationships")]
    public IReadOnlyList<ClientRelationship>? ClientRelationships { get; init; }

    /// <summary>
    /// The country for the client’s primary address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Country")]
    public string? Country { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// Contains information about the custom fields used for clients in the business.
    /// Only the fields passed in the request are set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomClientFields")]
    public IReadOnlyList<CustomClientFieldValue>? CustomClientFields { get; init; }

    /// <summary>
    /// The client’s email address.
    /// This value is used for communications and duplicate detection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Email")]
    public string? Email { get; init; }

    /// <summary>
    /// The email address of the client’s emergency contact.&lt;br /&gt;
    /// For more information, see <see href="https://support.mindbodyonline.com/s/article/203259283-Children-s-program-features-emergency-contact-information?language=en_US">Children’s program features(emergency contact information)</see>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmergencyContactInfoEmail")]
    public string? EmergencyContactInfoEmail { get; init; }

    /// <summary>
    /// The name of the client’s emergency contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmergencyContactInfoName")]
    public string? EmergencyContactInfoName { get; init; }

    /// <summary>
    /// The phone number of the client’s emergency contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmergencyContactInfoPhone")]
    public string? EmergencyContactInfoPhone { get; init; }

    /// <summary>
    /// The client’s relationship with the emergency contact, for example, mother or spouse.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmergencyContactInfoRelationship")]
    public string? EmergencyContactInfoRelationship { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstAppointmentDate")]
    public DateTimeOffset? FirstAppointmentDate { get; init; }

    /// <summary>
    /// The client’s first name. You must specify a first name when you add a client.
    /// </summary>
    [JsonPropertyName("FirstName")]
    public required string FirstName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The client’s gender. This value is matched against the site’s gender options and mapped to <c>GenderOptionId</c>.
    /// If the gender does not exist, a new option is created when the caller has the ManageClientGender permission; otherwise, an error is returned.
    /// If the gender exists but is inactive, an error is returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gender")]
    public string? Gender { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeLocation")]
    public Location? HomeLocation { get; init; }

    /// <summary>
    /// The client’s home phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePhone")]
    public string? HomePhone { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client should be marked as a company at the business.&lt;br /&gt;
    /// When <c>false</c>, indicates the client is an individual and does not represent a company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsCompany")]
    public bool? IsCompany { get; init; }

    /// <summary>
    /// This value is set only if the business owner allows individuals to be prospects.&lt;br /&gt;
    /// If the business owner has enabled the setting to default new client as a Prospect, the isProspect value will always be true. Otherwise,&lt;br /&gt;
    /// When <c>true</c>, indicates that the client should be marked as a prospect for the business.&lt;br /&gt;
    /// When <c>false</c>, indicates that the client should not be marked as a prospect for the business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsProspect")]
    public bool? IsProspect { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastFormulaNotes")]
    public string? LastFormulaNotes { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDateTime")]
    public DateTimeOffset? LastModifiedDateTime { get; init; }

    /// <summary>
    /// The client’s last name. You must specify a last name when you add a client.
    /// </summary>
    [JsonPropertyName("LastName")]
    public required string LastName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Liability")]
    public Liability? Liability { get; init; }

    /// <summary>
    /// When <c>true</c>, sets the client’s liability information as follows:
    /// * <c>IsReleased</c> is set to true.
    /// * <c>AgreementDate</c> is set to the time zone of the business when the call was processed.
    /// * <c>ReleasedBy</c> is set to <c>null</c> if the call is made by the client, <c>0</c> if the call was made by the business owner, or to a specific staff member’s ID if a staff member made the call.
    /// When <c>false</c>, sets the client’s liability information as follows:
    /// * <c>IsReleased</c> is set to <c>false</c>.
    /// * <c>AgreementDate</c> is set to <c>null</c>.
    /// * <c>ReleasedBy</c> is set to <c>null</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LiabilityRelease")]
    public bool? LiabilityRelease { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MembershipIcon")]
    public int? MembershipIcon { get; init; }

    /// <summary>
    /// The client’s middle name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MiddleName")]
    public string? MiddleName { get; init; }

    /// <summary>
    /// The client’s mobile phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MobilePhone")]
    public string? MobilePhone { get; init; }

    /// <summary>
    /// The client's mobile provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MobileProvider")]
    public int? MobileProvider { get; init; }

    /// <summary>
    /// The new RSSID to be used for the client. Use <c>NewId</c> to assign a specific alphanumeric value to be a client’s ID. This RSSID must be unique within the subscriber’s site. If this is a cross-regional update, the RSSID must be unique across the region. If the requested value is already in use, the call returns an error.
    /// Note: NewId value cannot fall within the reserved default ID range (100000000 -&amp;gt; 101000000)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewId")]
    public string? NewId { get; init; }

    /// <summary>
    /// Any notes entered on the client’s account by staff members. This value should never be shown to clients unless the business owner has a specific reason for showing them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// If you need to set a client photo URL, you can update it later using the <c>UpdateClient</c> endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhotoUrl")]
    public string? PhotoUrl { get; init; }

    /// <summary>
    /// The client’s postal code for the primary address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostalCode")]
    public string? PostalCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProspectStage")]
    public ProspectStage? ProspectStage { get; init; }

    /// <summary>
    /// Contains any red alert information entered by the business owner for the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedAlert")]
    public string? RedAlert { get; init; }

    /// <summary>
    /// Specifies how the client was referred to the business. You can get a list of possible strings using the <c>GET ClientReferralTypes</c> endpoint.&lt;br /&gt;
    /// For more information, see <see href="https://support.mindbodyonline.com/s/article/203259393-Referral-types-and-referral-subtypes?language=en_US">Referral types and referral subtypes</see>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferredBy")]
    public string? ReferredBy { get; init; }

    /// <summary>
    /// Contains information about the sales representatives to be assigned to the new client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalesReps")]
    public IReadOnlyList<SalesRep>? SalesReps { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public int? SiteId { get; init; }

    /// <summary>
    /// The client’s state or region for the primary address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but will return an error for this endpoint.
    /// If passed as <c>true</c>, the request will fail to prevent unintended client creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// Deprecated. This parameter is accepted for backward compatibility but is ignored by this endpoint and will be removed in a future API version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueId")]
    public long? UniqueId { get; init; }

    /// <summary>
    /// The client’s work phone extension number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkExtension")]
    public string? WorkExtension { get; init; }

    /// <summary>
    /// The client’s work phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkPhone")]
    public string? WorkPhone { get; init; }

    /// <summary>
    /// Contains any yellow alert information entered by the business owner for the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YellowAlert")]
    public string? YellowAlert { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client opts to receive schedule emails.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendScheduleEmails")]
    public bool? SendScheduleEmails { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client opts to receive account emails.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendAccountEmails")]
    public bool? SendAccountEmails { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client opts to receive promotional emails.
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendPromotionalEmails")]
    public bool? SendPromotionalEmails { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client opts to receive schedule texts.
    /// This value is applied only when the caller is permitted to set SMS preferences; otherwise it is ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendScheduleTexts")]
    public bool? SendScheduleTexts { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client opts to receive account texts.
    /// This value is applied only when the caller is permitted to set SMS preferences; otherwise it is ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendAccountTexts")]
    public bool? SendAccountTexts { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client opts to receive promotional texts.
    /// This value is applied only when the caller is permitted to set SMS preferences; otherwise it is ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendPromotionalTexts")]
    public bool? SendPromotionalTexts { get; init; }

    /// <summary>
    /// The client’s locker number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LockerNumber")]
    public string? LockerNumber { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the request should reactivate an existing inactive client if a duplicate is found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReactivateInactiveClient")]
    public bool? ReactivateInactiveClient { get; init; }

    /// <summary>
    /// The ID of the LeadChannel from Lead Management. This parameter is required by Lead Management to track the lead source for the new client.
    /// If not supplied, Lead Management tracking is not applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LeadChannelId")]
    public int? LeadChannelId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddClientRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountBalance.ValueEquals(other.AccountBalance)
            && Action.ValueEquals(other.Action)
            && Active.ValueEquals(other.Active)
            && AddressLine1.ValueEquals(other.AddressLine1)
            && AddressLine2.ValueEquals(other.AddressLine2)
            && ApptGenderPrefMale.ValueEquals(other.ApptGenderPrefMale)
            && BirthDate.ValueEquals(other.BirthDate)
            && City.ValueEquals(other.City)
            && ClientCreditCard.ValueEquals(other.ClientCreditCard)
            && ClientIndexes.ValueEquals(other.ClientIndexes)
            && ClientRelationships.ValueEquals(other.ClientRelationships)
            && Country.ValueEquals(other.Country)
            && CreationDate.ValueEquals(other.CreationDate)
            && CustomClientFields.ValueEquals(other.CustomClientFields)
            && Email.ValueEquals(other.Email)
            && EmergencyContactInfoEmail.ValueEquals(other.EmergencyContactInfoEmail)
            && EmergencyContactInfoName.ValueEquals(other.EmergencyContactInfoName)
            && EmergencyContactInfoPhone.ValueEquals(other.EmergencyContactInfoPhone)
            && EmergencyContactInfoRelationship.ValueEquals(other.EmergencyContactInfoRelationship)
            && FirstAppointmentDate.ValueEquals(other.FirstAppointmentDate)
            && FirstName.ValueEquals(other.FirstName)
            && Gender.ValueEquals(other.Gender)
            && HomeLocation.ValueEquals(other.HomeLocation)
            && HomePhone.ValueEquals(other.HomePhone)
            && IsCompany.ValueEquals(other.IsCompany)
            && IsProspect.ValueEquals(other.IsProspect)
            && LastFormulaNotes.ValueEquals(other.LastFormulaNotes)
            && LastModifiedDateTime.ValueEquals(other.LastModifiedDateTime)
            && LastName.ValueEquals(other.LastName)
            && Liability.ValueEquals(other.Liability)
            && LiabilityRelease.ValueEquals(other.LiabilityRelease)
            && MembershipIcon.ValueEquals(other.MembershipIcon)
            && MiddleName.ValueEquals(other.MiddleName)
            && MobilePhone.ValueEquals(other.MobilePhone)
            && MobileProvider.ValueEquals(other.MobileProvider)
            && NewId.ValueEquals(other.NewId)
            && Notes.ValueEquals(other.Notes)
            && PhotoUrl.ValueEquals(other.PhotoUrl)
            && PostalCode.ValueEquals(other.PostalCode)
            && ProspectStage.ValueEquals(other.ProspectStage)
            && RedAlert.ValueEquals(other.RedAlert)
            && ReferredBy.ValueEquals(other.ReferredBy)
            && SalesReps.ValueEquals(other.SalesReps)
            && SiteId.ValueEquals(other.SiteId)
            && State.ValueEquals(other.State)
            && Status.ValueEquals(other.Status)
            && Test.ValueEquals(other.Test)
            && UniqueId.ValueEquals(other.UniqueId)
            && WorkExtension.ValueEquals(other.WorkExtension)
            && WorkPhone.ValueEquals(other.WorkPhone)
            && YellowAlert.ValueEquals(other.YellowAlert)
            && SendScheduleEmails.ValueEquals(other.SendScheduleEmails)
            && SendAccountEmails.ValueEquals(other.SendAccountEmails)
            && SendPromotionalEmails.ValueEquals(other.SendPromotionalEmails)
            && SendScheduleTexts.ValueEquals(other.SendScheduleTexts)
            && SendAccountTexts.ValueEquals(other.SendAccountTexts)
            && SendPromotionalTexts.ValueEquals(other.SendPromotionalTexts)
            && LockerNumber.ValueEquals(other.LockerNumber)
            && ReactivateInactiveClient.ValueEquals(other.ReactivateInactiveClient)
            && LeadChannelId.ValueEquals(other.LeadChannelId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountBalance);
        hash.AddValue(Action);
        hash.AddValue(Active);
        hash.AddValue(AddressLine1);
        hash.AddValue(AddressLine2);
        hash.AddValue(ApptGenderPrefMale);
        hash.AddValue(BirthDate);
        hash.AddValue(City);
        hash.AddValue(ClientCreditCard);
        hash.AddValue(ClientIndexes);
        hash.AddValue(ClientRelationships);
        hash.AddValue(Country);
        hash.AddValue(CreationDate);
        hash.AddValue(CustomClientFields);
        hash.AddValue(Email);
        hash.AddValue(EmergencyContactInfoEmail);
        hash.AddValue(EmergencyContactInfoName);
        hash.AddValue(EmergencyContactInfoPhone);
        hash.AddValue(EmergencyContactInfoRelationship);
        hash.AddValue(FirstAppointmentDate);
        hash.AddValue(FirstName);
        hash.AddValue(Gender);
        hash.AddValue(HomeLocation);
        hash.AddValue(HomePhone);
        hash.AddValue(IsCompany);
        hash.AddValue(IsProspect);
        hash.AddValue(LastFormulaNotes);
        hash.AddValue(LastModifiedDateTime);
        hash.AddValue(LastName);
        hash.AddValue(Liability);
        hash.AddValue(LiabilityRelease);
        hash.AddValue(MembershipIcon);
        hash.AddValue(MiddleName);
        hash.AddValue(MobilePhone);
        hash.AddValue(MobileProvider);
        hash.AddValue(NewId);
        hash.AddValue(Notes);
        hash.AddValue(PhotoUrl);
        hash.AddValue(PostalCode);
        hash.AddValue(ProspectStage);
        hash.AddValue(RedAlert);
        hash.AddValue(ReferredBy);
        hash.AddValue(SalesReps);
        hash.AddValue(SiteId);
        hash.AddValue(State);
        hash.AddValue(Status);
        hash.AddValue(Test);
        hash.AddValue(UniqueId);
        hash.AddValue(WorkExtension);
        hash.AddValue(WorkPhone);
        hash.AddValue(YellowAlert);
        hash.AddValue(SendScheduleEmails);
        hash.AddValue(SendAccountEmails);
        hash.AddValue(SendPromotionalEmails);
        hash.AddValue(SendScheduleTexts);
        hash.AddValue(SendAccountTexts);
        hash.AddValue(SendPromotionalTexts);
        hash.AddValue(LockerNumber);
        hash.AddValue(ReactivateInactiveClient);
        hash.AddValue(LeadChannelId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
