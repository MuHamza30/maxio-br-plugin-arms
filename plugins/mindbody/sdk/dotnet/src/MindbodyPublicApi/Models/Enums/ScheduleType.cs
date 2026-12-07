using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The service category’s schedule type. Possible values are:
/// * All
/// * Class
/// * Enrollment
/// * Appointment
/// * Resource
/// * Arrival
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScheduleType>))]
public sealed class ScheduleType : OpenStringEnum<ScheduleType>
{
    private ScheduleType(string value) : base(value)
    {
    }

    public static readonly ScheduleType All = new("All");

    public static readonly ScheduleType Class = new("Class");

    public static readonly ScheduleType Enrollment = new("Enrollment");

    public static readonly ScheduleType Appointment = new("Appointment");

    public static readonly ScheduleType Resource = new("Resource");

    public static readonly ScheduleType Media = new("Media");

    public static readonly ScheduleType Arrival = new("Arrival");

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
