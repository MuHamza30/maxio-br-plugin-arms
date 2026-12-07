using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// The Staff
/// </summary>
public record Staff
{
    /// <summary>
    /// When <c>true</c>, indicates that the staff member is active.&lt;br /&gt;
    /// When <c>false</c>, indicates that the staff member is inactive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// The address of the staff member who is teaching the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public string? Address { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member offers appointments.&lt;br /&gt;
    /// When <c>false</c>, indicates that the staff member does not offer appointments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentInstructor")]
    public bool? AppointmentInstructor { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member can be scheduled for overlapping services.&lt;br /&gt;
    /// When <c>false</c>, indicates that the staff can only be scheduled for one service at a time in any given time-frame.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlwaysAllowDoubleBooking")]
    public bool? AlwaysAllowDoubleBooking { get; init; }

    /// <summary>
    /// The staff member’s biography. This string contains HTML.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bio")]
    public string? Bio { get; init; }

    /// <summary>
    /// The staff member’s city.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The staff member’s country.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Country")]
    public string? Country { get; init; }

    /// <summary>
    /// The staff member’s email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Email")]
    public string? Email { get; init; }

    /// <summary>
    /// The staff member’s first name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The staff member’s Nickname.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The staff member’s home phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePhone")]
    public string? HomePhone { get; init; }

    /// <summary>
    /// The ID assigned to the staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member is an independent contractor.
    /// When <c>false</c>, indicates that the staff member is not an independent contractor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndependentContractor")]
    public bool? IndependentContractor { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member is male.
    /// When <c>false</c>, indicates that the staff member is female.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsMale")]
    public bool? IsMale { get; init; }

    /// <summary>
    /// The staff member’s last name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// The staff member’s mobile phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MobilePhone")]
    public string? MobilePhone { get; init; }

    /// <summary>
    /// The staff member’s name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The staff member’s postal code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostalCode")]
    public string? PostalCode { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member can teach classes.
    /// When <c>false</c>, indicates that the staff member cannot teach classes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassTeacher")]
    public bool? ClassTeacher { get; init; }

    /// <summary>
    /// If configured by the business owner, this field determines a staff member’s weight when sorting. Use this field to sort staff members on your interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SortOrder")]
    public int? SortOrder { get; init; }

    /// <summary>
    /// The staff member’s state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The staff member’s work phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkPhone")]
    public string? WorkPhone { get; init; }

    /// <summary>
    /// The URL of the staff member’s image, if one has been uploaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageUrl")]
    public string? ImageUrl { get; init; }

    /// <summary>
    /// Is the staff an assistant
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassAssistant")]
    public bool? ClassAssistant { get; init; }

    /// <summary>
    /// Is the staff an assistant2
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassAssistant2")]
    public bool? ClassAssistant2 { get; init; }

    /// <summary>
    /// The start date of employment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmploymentStart")]
    public DateTimeOffset? EmploymentStart { get; init; }

    /// <summary>
    /// The end date of employment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmploymentEnd")]
    public DateTimeOffset? EmploymentEnd { get; init; }

    /// <summary>
    /// A list of ProviderIds for the staff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderIDs")]
    public IReadOnlyList<string>? ProviderIDs { get; init; }

    /// <summary>
    /// return true if staff is sales Rep 1 else false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep")]
    public bool? Rep { get; init; }

    /// <summary>
    /// return true if staff is sales Rep 2 else false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep2")]
    public bool? Rep2 { get; init; }

    /// <summary>
    /// return true if staff is sales Rep 3 else false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep3")]
    public bool? Rep3 { get; init; }

    /// <summary>
    /// return true if staff is sales Rep 4 else false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep4")]
    public bool? Rep4 { get; init; }

    /// <summary>
    /// return true if staff is sales Rep 5 else false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep5")]
    public bool? Rep5 { get; init; }

    /// <summary>
    /// return true if staff is sales Rep 6 else false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep6")]
    public bool? Rep6 { get; init; }

    /// <summary>
    /// contains the information about the staff settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffSettings")]
    public StaffSetting? StaffSettings { get; init; }

    /// <summary>
    /// A list of appointments for the staff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Appointments")]
    public IReadOnlyList<Appointment>? Appointments { get; init; }

    /// <summary>
    /// A list of unavailabilities for the staff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unavailabilities")]
    public IReadOnlyList<Unavailability>? Unavailabilities { get; init; }

    /// <summary>
    /// A list of availabilities for the staff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Availabilities")]
    public IReadOnlyList<Availability>? Availabilities { get; init; }

    /// <summary>
    /// The EmpID assigned to the staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmpID")]
    public string? EmpId { get; init; }

    /// <summary>
    /// The staff member’s default class pay rate (payscale) ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultClassPayRate")]
    public int? DefaultClassPayRate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Staff? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Active.ValueEquals(other.Active)
            && Address.ValueEquals(other.Address)
            && AppointmentInstructor.ValueEquals(other.AppointmentInstructor)
            && AlwaysAllowDoubleBooking.ValueEquals(other.AlwaysAllowDoubleBooking)
            && Bio.ValueEquals(other.Bio)
            && City.ValueEquals(other.City)
            && Country.ValueEquals(other.Country)
            && Email.ValueEquals(other.Email)
            && FirstName.ValueEquals(other.FirstName)
            && DisplayName.ValueEquals(other.DisplayName)
            && HomePhone.ValueEquals(other.HomePhone)
            && Id.ValueEquals(other.Id)
            && IndependentContractor.ValueEquals(other.IndependentContractor)
            && IsMale.ValueEquals(other.IsMale)
            && LastName.ValueEquals(other.LastName)
            && MobilePhone.ValueEquals(other.MobilePhone)
            && Name.ValueEquals(other.Name)
            && PostalCode.ValueEquals(other.PostalCode)
            && ClassTeacher.ValueEquals(other.ClassTeacher)
            && SortOrder.ValueEquals(other.SortOrder)
            && State.ValueEquals(other.State)
            && WorkPhone.ValueEquals(other.WorkPhone)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && ClassAssistant.ValueEquals(other.ClassAssistant)
            && ClassAssistant2.ValueEquals(other.ClassAssistant2)
            && EmploymentStart.ValueEquals(other.EmploymentStart)
            && EmploymentEnd.ValueEquals(other.EmploymentEnd)
            && ProviderIDs.ValueEquals(other.ProviderIDs)
            && Rep.ValueEquals(other.Rep)
            && Rep2.ValueEquals(other.Rep2)
            && Rep3.ValueEquals(other.Rep3)
            && Rep4.ValueEquals(other.Rep4)
            && Rep5.ValueEquals(other.Rep5)
            && Rep6.ValueEquals(other.Rep6)
            && StaffSettings.ValueEquals(other.StaffSettings)
            && Appointments.ValueEquals(other.Appointments)
            && Unavailabilities.ValueEquals(other.Unavailabilities)
            && Availabilities.ValueEquals(other.Availabilities)
            && EmpId.ValueEquals(other.EmpId)
            && DefaultClassPayRate.ValueEquals(other.DefaultClassPayRate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Active);
        hash.AddValue(Address);
        hash.AddValue(AppointmentInstructor);
        hash.AddValue(AlwaysAllowDoubleBooking);
        hash.AddValue(Bio);
        hash.AddValue(City);
        hash.AddValue(Country);
        hash.AddValue(Email);
        hash.AddValue(FirstName);
        hash.AddValue(DisplayName);
        hash.AddValue(HomePhone);
        hash.AddValue(Id);
        hash.AddValue(IndependentContractor);
        hash.AddValue(IsMale);
        hash.AddValue(LastName);
        hash.AddValue(MobilePhone);
        hash.AddValue(Name);
        hash.AddValue(PostalCode);
        hash.AddValue(ClassTeacher);
        hash.AddValue(SortOrder);
        hash.AddValue(State);
        hash.AddValue(WorkPhone);
        hash.AddValue(ImageUrl);
        hash.AddValue(ClassAssistant);
        hash.AddValue(ClassAssistant2);
        hash.AddValue(EmploymentStart);
        hash.AddValue(EmploymentEnd);
        hash.AddValue(ProviderIDs);
        hash.AddValue(Rep);
        hash.AddValue(Rep2);
        hash.AddValue(Rep3);
        hash.AddValue(Rep4);
        hash.AddValue(Rep5);
        hash.AddValue(Rep6);
        hash.AddValue(StaffSettings);
        hash.AddValue(Appointments);
        hash.AddValue(Unavailabilities);
        hash.AddValue(Availabilities);
        hash.AddValue(EmpId);
        hash.AddValue(DefaultClassPayRate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
