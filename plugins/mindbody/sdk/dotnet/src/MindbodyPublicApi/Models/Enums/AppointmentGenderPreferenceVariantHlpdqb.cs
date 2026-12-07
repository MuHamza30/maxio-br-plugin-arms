using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The gender of staff member with whom the client prefers to book appointments.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AppointmentGenderPreferenceVariantHlpdqb>))]
public sealed class AppointmentGenderPreferenceVariantHlpdqb : OpenStringEnum<AppointmentGenderPreferenceVariantHlpdqb>
{
    private AppointmentGenderPreferenceVariantHlpdqb(string value) : base(value)
    {
    }

    public static readonly AppointmentGenderPreferenceVariantHlpdqb None = new("None");

    public static readonly AppointmentGenderPreferenceVariantHlpdqb Female = new("Female");

    public static readonly AppointmentGenderPreferenceVariantHlpdqb Male = new("Male");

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
