using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The prefered gender of the appointment provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GenderPreferenceItineraryEvent>))]
public sealed class GenderPreferenceItineraryEvent : OpenStringEnum<GenderPreferenceItineraryEvent>
{
    private GenderPreferenceItineraryEvent(string value) : base(value)
    {
    }

    public static readonly GenderPreferenceItineraryEvent None = new("None");

    public static readonly GenderPreferenceItineraryEvent Female = new("Female");

    public static readonly GenderPreferenceItineraryEvent Male = new("Male");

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
