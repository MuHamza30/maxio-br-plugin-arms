using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The gender of staff member with whom the client prefers to book appointments.
///
/// Possible values are:
/// * Female - Indicates that the client prefers to book appointments with female staff members.
/// * Male - Indicates that the client prefers to book appointments with male staff members.
/// * None - Indicates that the client does not have a staff member gender preference.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AppointmentGenderPreference>))]
public sealed class AppointmentGenderPreference : OpenStringEnum<AppointmentGenderPreference>
{
    private AppointmentGenderPreference(string value) : base(value)
    {
    }

    public static readonly AppointmentGenderPreference None = new("None");

    public static readonly AppointmentGenderPreference Female = new("Female");

    public static readonly AppointmentGenderPreference Male = new("Male");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onFemale,
        Func<TResult> onMale,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Female => onFemale(),
            _ when this == Male => onMale(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onFemale, Action onMale, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Female) onFemale();
        else if (this == Male) onMale();
        else otherwise(Value);
    }
}
