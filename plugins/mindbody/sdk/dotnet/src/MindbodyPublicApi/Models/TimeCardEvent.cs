using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record TimeCardEvent
{
    /// <summary>
    /// The ID of the requested staff member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// The staff member’s job title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Task")]
    public string? Task { get; init; }

    /// <summary>
    /// The time that the staff member started the job task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeIn")]
    public DateTimeOffset? TimeIn { get; init; }

    /// <summary>
    /// The time that the staff member stopped doing the job task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeOut")]
    public DateTimeOffset? TimeOut { get; init; }

    /// <summary>
    /// The number of hours on this time card, rounded to the nearest fourth decimal place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hours")]
    public double? Hours { get; init; }

    /// <summary>
    /// The hourly rate the business pays this staff for this <c>Task</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HourlyRate")]
    public double? HourlyRate { get; init; }

    /// <summary>
    /// The total amount earned by the staff member for this time card entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Earnings")]
    public double? Earnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
