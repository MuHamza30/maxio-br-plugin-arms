using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// The type of the scheduled service; i.e, a class, appointment, or enrollment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScheduledServiceType>))]
public sealed class ScheduledServiceType : OpenStringEnum<ScheduledServiceType>
{
    private ScheduledServiceType(string value) : base(value)
    {
    }

    public static readonly ScheduledServiceType Class = new("Class");

    public static readonly ScheduledServiceType Appointment = new("Appointment");

    public static readonly ScheduledServiceType Enrollment = new("Enrollment");

    public static readonly ScheduledServiceType All = new("All");

    public TResult Match<TResult>(Func<TResult> onClass,
        Func<TResult> onAppointment,
        Func<TResult> onEnrollment,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Class => onClass(),
            _ when this == Appointment => onAppointment(),
            _ when this == Enrollment => onEnrollment(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onClass, Action onAppointment, Action onEnrollment, Action onAll, Action<string> otherwise)
    {
        if (this == Class) onClass();
        else if (this == Appointment) onAppointment();
        else if (this == Enrollment) onEnrollment();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
