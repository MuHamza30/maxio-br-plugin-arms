using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record Membership
{
    /// <summary>
    /// The membership id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MembershipId")]
    public int? MembershipId { get; init; }

    /// <summary>
    /// The membership name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MembershipName")]
    public string? MembershipName { get; init; }

    /// <summary>
    /// The priority/sort order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// The membership discount for retail as a percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberRetailDiscount")]
    public double? MemberRetailDiscount { get; init; }

    /// <summary>
    /// The membership discount for services as a percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberServiceDiscount")]
    public double? MemberServiceDiscount { get; init; }

    /// <summary>
    /// Allow clients in this membership to schedule unpaid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowClientsToScheduleUnpaid")]
    public bool? AllowClientsToScheduleUnpaid { get; init; }

    /// <summary>
    /// List of programs that are restricted to clients in this membership only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnlineBookingRestrictedToMembersOnly")]
    public IReadOnlyList<ProgramMembership>? OnlineBookingRestrictedToMembersOnly { get; init; }

    /// <summary>
    /// Day of month scheduling opens for next month.  Unrestricted is a null value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DayOfMonthSchedulingOpensForNextMonth")]
    public int? DayOfMonthSchedulingOpensForNextMonth { get; init; }

    /// <summary>
    /// Restrict self sign in to members only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RestrictSelfSignInToMembersOnly")]
    public bool? RestrictSelfSignInToMembersOnly { get; init; }

    /// <summary>
    /// Allow members to book appointments without paying.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowMembersToBookAppointmentsWithoutPaying")]
    public bool? AllowMembersToBookAppointmentsWithoutPaying { get; init; }

    /// <summary>
    /// Allow members to purchase non-members services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowMembersToPurchaseNonMembersServices")]
    public bool? AllowMembersToPurchaseNonMembersServices { get; init; }

    /// <summary>
    /// Allow members to purchase non-members products.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowMembersToPurchaseNonMembersProducts")]
    public bool? AllowMembersToPurchaseNonMembersProducts { get; init; }

    /// <summary>
    /// Indicates if the membership is active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsActive")]
    public bool? IsActive { get; init; }

    /// <summary>
    /// Number of days before the scheduling window that members with this membership get early access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EarlyAccessDaysBeforeSchedulingWindow")]
    public int? EarlyAccessDaysBeforeSchedulingWindow { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Membership? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MembershipId.ValueEquals(other.MembershipId)
            && MembershipName.ValueEquals(other.MembershipName)
            && Priority.ValueEquals(other.Priority)
            && MemberRetailDiscount.ValueEquals(other.MemberRetailDiscount)
            && MemberServiceDiscount.ValueEquals(other.MemberServiceDiscount)
            && AllowClientsToScheduleUnpaid.ValueEquals(other.AllowClientsToScheduleUnpaid)
            && OnlineBookingRestrictedToMembersOnly.ValueEquals(other.OnlineBookingRestrictedToMembersOnly)
            && DayOfMonthSchedulingOpensForNextMonth.ValueEquals(other.DayOfMonthSchedulingOpensForNextMonth)
            && RestrictSelfSignInToMembersOnly.ValueEquals(other.RestrictSelfSignInToMembersOnly)
            && AllowMembersToBookAppointmentsWithoutPaying.ValueEquals(
                other.AllowMembersToBookAppointmentsWithoutPaying)
            && AllowMembersToPurchaseNonMembersServices.ValueEquals(other.AllowMembersToPurchaseNonMembersServices)
            && AllowMembersToPurchaseNonMembersProducts.ValueEquals(other.AllowMembersToPurchaseNonMembersProducts)
            && IsActive.ValueEquals(other.IsActive)
            && EarlyAccessDaysBeforeSchedulingWindow.ValueEquals(other.EarlyAccessDaysBeforeSchedulingWindow)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MembershipId);
        hash.AddValue(MembershipName);
        hash.AddValue(Priority);
        hash.AddValue(MemberRetailDiscount);
        hash.AddValue(MemberServiceDiscount);
        hash.AddValue(AllowClientsToScheduleUnpaid);
        hash.AddValue(OnlineBookingRestrictedToMembersOnly);
        hash.AddValue(DayOfMonthSchedulingOpensForNextMonth);
        hash.AddValue(RestrictSelfSignInToMembersOnly);
        hash.AddValue(AllowMembersToBookAppointmentsWithoutPaying);
        hash.AddValue(AllowMembersToPurchaseNonMembersServices);
        hash.AddValue(AllowMembersToPurchaseNonMembersProducts);
        hash.AddValue(IsActive);
        hash.AddValue(EarlyAccessDaysBeforeSchedulingWindow);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
