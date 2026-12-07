using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeSessionTypeAvailability>))]
public sealed class TypeSessionTypeAvailability : OpenStringEnum<TypeSessionTypeAvailability>
{
    private TypeSessionTypeAvailability(string value) : base(value)
    {
    }

    public static readonly TypeSessionTypeAvailability All = new("All");

    public static readonly TypeSessionTypeAvailability DropIn = new("DropIn");

    public static readonly TypeSessionTypeAvailability Enrollment = new("Enrollment");

    public static readonly TypeSessionTypeAvailability Appointment = new("Appointment");

    public static readonly TypeSessionTypeAvailability Resource = new("Resource");

    public static readonly TypeSessionTypeAvailability Media = new("Media");

    public static readonly TypeSessionTypeAvailability Arrival = new("Arrival");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onDropIn,
        Func<TResult> onEnrollment,
        Func<TResult> onAppointment,
        Func<TResult> onResource,
        Func<TResult> onMedia,
        Func<TResult> onArrival,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == DropIn => onDropIn(),
            _ when this == Enrollment => onEnrollment(),
            _ when this == Appointment => onAppointment(),
            _ when this == Resource => onResource(),
            _ when this == Media => onMedia(),
            _ when this == Arrival => onArrival(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onDropIn,
        Action onEnrollment,
        Action onAppointment,
        Action onResource,
        Action onMedia,
        Action onArrival,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == DropIn) onDropIn();
        else if (this == Enrollment) onEnrollment();
        else if (this == Appointment) onAppointment();
        else if (this == Resource) onResource();
        else if (this == Media) onMedia();
        else if (this == Arrival) onArrival();
        else otherwise(Value);
    }
}
