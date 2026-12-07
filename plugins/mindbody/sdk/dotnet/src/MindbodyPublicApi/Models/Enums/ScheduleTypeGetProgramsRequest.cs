using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

/// <summary>
/// A schedule type used to filter the returned results. Possible values are:
/// * All
/// * Class
/// * Enrollment
/// * Appointment
/// * Resource
/// * Media
/// * Arrival
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScheduleTypeGetProgramsRequest>))]
public sealed class ScheduleTypeGetProgramsRequest : OpenStringEnum<ScheduleTypeGetProgramsRequest>
{
    private ScheduleTypeGetProgramsRequest(string value) : base(value)
    {
    }

    public static readonly ScheduleTypeGetProgramsRequest All = new("All");

    public static readonly ScheduleTypeGetProgramsRequest Class = new("Class");

    public static readonly ScheduleTypeGetProgramsRequest Enrollment = new("Enrollment");

    public static readonly ScheduleTypeGetProgramsRequest Appointment = new("Appointment");

    public static readonly ScheduleTypeGetProgramsRequest Resource = new("Resource");

    public static readonly ScheduleTypeGetProgramsRequest Media = new("Media");

    public static readonly ScheduleTypeGetProgramsRequest Arrival = new("Arrival");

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
