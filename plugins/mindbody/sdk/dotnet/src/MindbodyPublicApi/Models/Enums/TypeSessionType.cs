using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// Contains the class description session type. Possible values are:
/// * All
/// * Class
/// * Enrollment
/// * Appointment
/// * Resource
/// * Media
/// * Arrival
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeSessionType>))]
public sealed class TypeSessionType : OpenStringEnum<TypeSessionType>
{
    private TypeSessionType(string value) : base(value)
    {
    }

    public static readonly TypeSessionType All = new("All");

    public static readonly TypeSessionType Class = new("Class");

    public static readonly TypeSessionType Enrollment = new("Enrollment");

    public static readonly TypeSessionType Appointment = new("Appointment");

    public static readonly TypeSessionType Resource = new("Resource");

    public static readonly TypeSessionType Media = new("Media");

    public static readonly TypeSessionType Arrival = new("Arrival");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onClass,
        Func<TResult> onEnrollment,
        Func<TResult> onAppointment,
        Func<TResult> onResource,
        Func<TResult> onMedia,
        Func<TResult> onArrival,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Class => onClass(),
            _ when this == Enrollment => onEnrollment(),
            _ when this == Appointment => onAppointment(),
            _ when this == Resource => onResource(),
            _ when this == Media => onMedia(),
            _ when this == Arrival => onArrival(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onClass,
        Action onEnrollment,
        Action onAppointment,
        Action onResource,
        Action onMedia,
        Action onArrival,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Class) onClass();
        else if (this == Enrollment) onEnrollment();
        else if (this == Appointment) onAppointment();
        else if (this == Resource) onResource();
        else if (this == Media) onMedia();
        else if (this == Arrival) onArrival();
        else otherwise(Value);
    }
}
