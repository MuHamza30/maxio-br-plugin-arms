using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record UpdateStaffRequest
{
    /// <summary>
    /// The unique ID of the staff member.
    /// </summary>
    [JsonPropertyName("ID")]
    public required long Id { get; init; }

    /// <summary>
    /// The staff member first name. You must specify a first name when you add a staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The staff member last name. You must specify a last name when you add a staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// The staff member’s email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Email")]
    public string? Email { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member is male.
    /// When <c>false</c>, indicates that the staff member is female.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsMale")]
    public bool? IsMale { get; init; }

    /// <summary>
    /// The staff member’s home phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePhone")]
    public string? HomePhone { get; init; }

    /// <summary>
    /// The staff member’s work phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkPhone")]
    public string? WorkPhone { get; init; }

    /// <summary>
    /// The staff member’s mobile phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MobilePhone")]
    public string? MobilePhone { get; init; }

    /// <summary>
    /// The staff member’s biography. This string contains HTML.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bio")]
    public string? Bio { get; init; }

    /// <summary>
    /// The first line of the staff member street address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public string? Address { get; init; }

    /// <summary>
    /// The second line of the staff member street address, if needed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address2")]
    public string? Address2 { get; init; }

    /// <summary>
    /// The staff member’s city.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The staff member’s state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The staff member’s country.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Country")]
    public string? Country { get; init; }

    /// <summary>
    /// The staff member’s postal code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostalCode")]
    public string? PostalCode { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member can be a class assistant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassAssistant")]
    public bool? ClassAssistant { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member can be a class assistant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassAssistant2")]
    public bool? ClassAssistant2 { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member is an independent contractor.
    /// When <c>false</c>, indicates that the staff member is not an independent contractor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndependentContractor")]
    public bool? IndependentContractor { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member offers appointments.&lt;br /&gt;
    /// When <c>false</c>, indicates that the staff member does not offer appointments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentInstructor")]
    public bool? AppointmentInstructor { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member can be scheduled for overlapping services.&lt;br /&gt;
    /// When <c>false</c>, indicates that the staff member does not offer appointments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlwaysAllowDoubleBooking")]
    public bool? AlwaysAllowDoubleBooking { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member can teach classes.
    /// When <c>false</c>, indicates that the staff member cannot teach classes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassTeacher")]
    public bool? ClassTeacher { get; init; }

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
    /// If configured by the business owner, this field determines a staff member’s weight when sorting. Use this field to sort staff members on your interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SortOrder")]
    public int? SortOrder { get; init; }

    /// <summary>
    /// A list of providerIDs for the staff.  In the US it is one per staff and is numeric, otherwise it can be a list and is alpha-numeric
    /// for more information see &lt;a href=" https://support.mindbodyonline.com/s/article/204075743-Provider-IDs?language=en_US" target="blank"&gt;Provider IDs&lt;/a&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderIDs")]
    public IReadOnlyList<string>? ProviderIDs { get; init; }

    /// <summary>
    /// Indicates if the staff member is active. Staff member cannot be deactivated if they have future classes or appointments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// Staff Member Private Notes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// The custom staff ID assigned to the staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmpID")]
    public string? EmpId { get; init; }

    /// <summary>
    /// Default class pay rate (payscale) ID between 1 and 21. Omit or leave null to leave unchanged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultClassPayRate")]
    public int? DefaultClassPayRate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateStaffRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Email.ValueEquals(other.Email)
            && IsMale.ValueEquals(other.IsMale)
            && HomePhone.ValueEquals(other.HomePhone)
            && WorkPhone.ValueEquals(other.WorkPhone)
            && MobilePhone.ValueEquals(other.MobilePhone)
            && Bio.ValueEquals(other.Bio)
            && Address.ValueEquals(other.Address)
            && Address2.ValueEquals(other.Address2)
            && City.ValueEquals(other.City)
            && State.ValueEquals(other.State)
            && Country.ValueEquals(other.Country)
            && PostalCode.ValueEquals(other.PostalCode)
            && ClassAssistant.ValueEquals(other.ClassAssistant)
            && ClassAssistant2.ValueEquals(other.ClassAssistant2)
            && IndependentContractor.ValueEquals(other.IndependentContractor)
            && AppointmentInstructor.ValueEquals(other.AppointmentInstructor)
            && AlwaysAllowDoubleBooking.ValueEquals(other.AlwaysAllowDoubleBooking)
            && ClassTeacher.ValueEquals(other.ClassTeacher)
            && EmploymentStart.ValueEquals(other.EmploymentStart)
            && EmploymentEnd.ValueEquals(other.EmploymentEnd)
            && SortOrder.ValueEquals(other.SortOrder)
            && ProviderIDs.ValueEquals(other.ProviderIDs)
            && Active.ValueEquals(other.Active)
            && Notes.ValueEquals(other.Notes)
            && EmpId.ValueEquals(other.EmpId)
            && DefaultClassPayRate.ValueEquals(other.DefaultClassPayRate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Email);
        hash.AddValue(IsMale);
        hash.AddValue(HomePhone);
        hash.AddValue(WorkPhone);
        hash.AddValue(MobilePhone);
        hash.AddValue(Bio);
        hash.AddValue(Address);
        hash.AddValue(Address2);
        hash.AddValue(City);
        hash.AddValue(State);
        hash.AddValue(Country);
        hash.AddValue(PostalCode);
        hash.AddValue(ClassAssistant);
        hash.AddValue(ClassAssistant2);
        hash.AddValue(IndependentContractor);
        hash.AddValue(AppointmentInstructor);
        hash.AddValue(AlwaysAllowDoubleBooking);
        hash.AddValue(ClassTeacher);
        hash.AddValue(EmploymentStart);
        hash.AddValue(EmploymentEnd);
        hash.AddValue(SortOrder);
        hash.AddValue(ProviderIDs);
        hash.AddValue(Active);
        hash.AddValue(Notes);
        hash.AddValue(EmpId);
        hash.AddValue(DefaultClassPayRate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
