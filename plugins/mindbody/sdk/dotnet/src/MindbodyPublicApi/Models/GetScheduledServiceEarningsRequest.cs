using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record GetScheduledServiceEarningsRequest
{
    /// <summary>
    /// Filters the results to schedule service earnings for specific types of services. Possible values:
    /// * Class
    /// * Appointment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduledServiceType")]
    public string? ScheduledServiceType { get; init; }

    /// <summary>
    /// Filters the results to a single scheduled service. This parameter must be used with a single ScheduledServiceType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduledServiceId")]
    public long? ScheduledServiceId { get; init; }

    /// <summary>
    /// A list of staff IDs that you want to retrieve payroll information for. If you do not supply a <c>StaffId</c>, all active staff members return, ordered by staff ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaffId")]
    public long? StaffId { get; init; }

    /// <summary>
    /// The beginning of the date range for the payroll information to be returned. The maximum allowed date range is 14 days.
    /// * If you do not supply a <c>StartDateTime</c>, data returns for the seven days prior to the <c>EndDateTime</c> that you supply.
    /// * If you do not supply either a <c>StartDateTime</c> or an <c>EndDateTime</c>, the data returns for seven days prior to today’s date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The end of the date range for the payroll information to be returned. The maximum allowed date range is 14 days.&lt;br /&gt;
    /// Default: <b>Today’s date</b>
    /// * If you do not supply an <c>EndDateTime</c>, the data returns for the period from the <c>StartDateTime</c> that you supply to today’s date.
    /// * If you do not supply an <c>EndDateTime</c> or a <c>StartDateTime</c>, data returns for the seven days prior to today’s date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// A LocationId that you want to retrieve payroll information for. If you do not supply a <c>LocationId</c>, data from all locations is returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationId")]
    public int? LocationId { get; init; }

    /// <summary>
    /// Number of results to include, defaults to 100
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Limit")]
    public int? Limit { get; init; }

    /// <summary>
    /// Page offset, defaults to 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Offset")]
    public int? Offset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
