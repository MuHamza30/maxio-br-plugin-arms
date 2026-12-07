using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record StaffAddAvailabilitiesResponse
{
    /// <summary>
    /// The ID assigned to the staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// The staff member’s first name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The staff member’s last name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// The display name of the staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The staff member’s email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Email")]
    public string? Email { get; init; }

    /// <summary>
    /// The staff member’s biography. This string contains HTML.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bio")]
    public string? Bio { get; init; }

    /// <summary>
    /// The address of the staff member who is teaching the class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public string? Address { get; init; }

    /// <summary>
    /// The address2 of the staff member who is teaching the class.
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
    /// The staff member’s postal code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostalCode")]
    public string? PostalCode { get; init; }

    /// <summary>
    /// The staff member’s Foreign Zip code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForeignZip")]
    public string? ForeignZip { get; init; }

    /// <summary>
    /// The staff member’s country.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Country")]
    public string? Country { get; init; }

    /// <summary>
    /// The staff member’s work phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkPhone")]
    public string? WorkPhone { get; init; }

    /// <summary>
    /// The staff member’s home phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomePhone")]
    public string? HomePhone { get; init; }

    /// <summary>
    /// The staff member’s mobile phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CellPhone")]
    public string? CellPhone { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member is Active.
    /// When <c>false</c>, indicates that the staff member is not Active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member is a system .
    /// When <c>false</c>, indicates that the staff member is not system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsSystem")]
    public bool? IsSystem { get; init; }

    /// <summary>
    /// The Staff's Smode Id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SmodeId")]
    public int? SmodeId { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member offers appointments.
    /// When <c>false</c>, indicates that the staff member does not offer appointments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppointmentTrn")]
    public bool? AppointmentTrn { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member can be scheduled for overlapping services.
    /// When <c>false</c>, indicates that the staff can only be scheduled for one service at a time in any given time-frame.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlwaysAllowDoubleBooking")]
    public bool? AlwaysAllowDoubleBooking { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member is an independent contractor.
    /// When <c>false</c>, indicates that the staff member is not an independent contractor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndependentContractor")]
    public bool? IndependentContractor { get; init; }

    /// <summary>
    /// The URL of the staff member’s image, if one has been uploaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageUrl")]
    public string? ImageUrl { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member is male.
    /// When <c>false</c>, indicates that the staff member is female.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsMale")]
    public bool? IsMale { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member offers Reservation.
    /// When <c>false</c>, indicates that the staff member does not offer Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationTrn")]
    public bool? ReservationTrn { get; init; }

    /// <summary>
    /// If configured by the business owner, this field determines a staff member’s weight when sorting. Use this field to sort staff members on your interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SortOrder")]
    public int? SortOrder { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff member has Multi Location Permission.
    /// When <c>false</c>, indicates that the staff member does not has Multi Location Permission.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiLocationPermission")]
    public bool? MultiLocationPermission { get; init; }

    /// <summary>
    /// The staff member’s name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A list of ProviderIds for the staff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderIDs")]
    public IReadOnlyList<string>? ProviderIDs { get; init; }

    /// <summary>
    /// contains the information about the staff settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffSettings")]
    public StaffSetting? StaffSettings { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff is sales Rep 1 else <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep")]
    public bool? Rep { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff is sales Rep 2 else <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep2")]
    public bool? Rep2 { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff is sales Rep 3 else <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep3")]
    public bool? Rep3 { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff is sales Rep 4 else <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep4")]
    public bool? Rep4 { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff is sales Rep 5 else <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep5")]
    public bool? Rep5 { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff is sales Rep 6 else <c>false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rep6")]
    public bool? Rep6 { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff is assistant.
    /// When <c>false</c>, indicates that the staff is not assistant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Assistant")]
    public bool? Assistant { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the staff is assistant2.
    /// When <c>false</c>, indicates that the staff is not assistant2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Assistant2")]
    public bool? Assistant2 { get; init; }

    /// <summary>
    /// The start date of employment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmploymentStart")]
    public DateTimeOffset? EmploymentStart { get; init; }

    /// <summary>
    /// The end date of employment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmploymentEnd")]
    public DateTimeOffset? EmploymentEnd { get; init; }

    /// <summary>
    /// The custom staff ID assigned to the staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmpID")]
    public string? EmpId { get; init; }

    /// <summary>
    /// The staff member’s default class pay rate (payscale) ID from tblPayRates.InstructorDefault1Rate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultClassPayRate")]
    public int? DefaultClassPayRate { get; init; }

    /// <summary>
    /// A list of appointments for the staff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Appointments")]
    public IReadOnlyList<AppointmentWithoutStaff>? Appointments { get; init; }

    /// <summary>
    /// A list of unavailabilities for the staff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unavailabilities")]
    public IReadOnlyList<UnavailabilityStaff>? Unavailabilities { get; init; }

    /// <summary>
    /// A list of availabilities for the staff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Availabilities")]
    public IReadOnlyList<AvailabilityStaff>? Availabilities { get; init; }

    /// <summary>
    /// A list of LoginLocations for the staff
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoginLocations")]
    public IReadOnlyList<LocationWithBusinessId>? LoginLocations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StaffAddAvailabilitiesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && DisplayName.ValueEquals(other.DisplayName)
            && Email.ValueEquals(other.Email)
            && Bio.ValueEquals(other.Bio)
            && Address.ValueEquals(other.Address)
            && Address2.ValueEquals(other.Address2)
            && City.ValueEquals(other.City)
            && State.ValueEquals(other.State)
            && PostalCode.ValueEquals(other.PostalCode)
            && ForeignZip.ValueEquals(other.ForeignZip)
            && Country.ValueEquals(other.Country)
            && WorkPhone.ValueEquals(other.WorkPhone)
            && HomePhone.ValueEquals(other.HomePhone)
            && CellPhone.ValueEquals(other.CellPhone)
            && Active.ValueEquals(other.Active)
            && IsSystem.ValueEquals(other.IsSystem)
            && SmodeId.ValueEquals(other.SmodeId)
            && AppointmentTrn.ValueEquals(other.AppointmentTrn)
            && AlwaysAllowDoubleBooking.ValueEquals(other.AlwaysAllowDoubleBooking)
            && IndependentContractor.ValueEquals(other.IndependentContractor)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && IsMale.ValueEquals(other.IsMale)
            && ReservationTrn.ValueEquals(other.ReservationTrn)
            && SortOrder.ValueEquals(other.SortOrder)
            && MultiLocationPermission.ValueEquals(other.MultiLocationPermission)
            && Name.ValueEquals(other.Name)
            && ProviderIDs.ValueEquals(other.ProviderIDs)
            && StaffSettings.ValueEquals(other.StaffSettings)
            && Rep.ValueEquals(other.Rep)
            && Rep2.ValueEquals(other.Rep2)
            && Rep3.ValueEquals(other.Rep3)
            && Rep4.ValueEquals(other.Rep4)
            && Rep5.ValueEquals(other.Rep5)
            && Rep6.ValueEquals(other.Rep6)
            && Assistant.ValueEquals(other.Assistant)
            && Assistant2.ValueEquals(other.Assistant2)
            && EmploymentStart.ValueEquals(other.EmploymentStart)
            && EmploymentEnd.ValueEquals(other.EmploymentEnd)
            && EmpId.ValueEquals(other.EmpId)
            && DefaultClassPayRate.ValueEquals(other.DefaultClassPayRate)
            && Appointments.ValueEquals(other.Appointments)
            && Unavailabilities.ValueEquals(other.Unavailabilities)
            && Availabilities.ValueEquals(other.Availabilities)
            && LoginLocations.ValueEquals(other.LoginLocations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(DisplayName);
        hash.AddValue(Email);
        hash.AddValue(Bio);
        hash.AddValue(Address);
        hash.AddValue(Address2);
        hash.AddValue(City);
        hash.AddValue(State);
        hash.AddValue(PostalCode);
        hash.AddValue(ForeignZip);
        hash.AddValue(Country);
        hash.AddValue(WorkPhone);
        hash.AddValue(HomePhone);
        hash.AddValue(CellPhone);
        hash.AddValue(Active);
        hash.AddValue(IsSystem);
        hash.AddValue(SmodeId);
        hash.AddValue(AppointmentTrn);
        hash.AddValue(AlwaysAllowDoubleBooking);
        hash.AddValue(IndependentContractor);
        hash.AddValue(ImageUrl);
        hash.AddValue(IsMale);
        hash.AddValue(ReservationTrn);
        hash.AddValue(SortOrder);
        hash.AddValue(MultiLocationPermission);
        hash.AddValue(Name);
        hash.AddValue(ProviderIDs);
        hash.AddValue(StaffSettings);
        hash.AddValue(Rep);
        hash.AddValue(Rep2);
        hash.AddValue(Rep3);
        hash.AddValue(Rep4);
        hash.AddValue(Rep5);
        hash.AddValue(Rep6);
        hash.AddValue(Assistant);
        hash.AddValue(Assistant2);
        hash.AddValue(EmploymentStart);
        hash.AddValue(EmploymentEnd);
        hash.AddValue(EmpId);
        hash.AddValue(DefaultClassPayRate);
        hash.AddValue(Appointments);
        hash.AddValue(Unavailabilities);
        hash.AddValue(Availabilities);
        hash.AddValue(LoginLocations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
