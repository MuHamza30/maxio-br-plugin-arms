using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A client contract.
/// </summary>
public record ClientContract
{
    /// <summary>
    /// The ID of the client who holds the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayerClientId")]
    public long? PayerClientId { get; init; }

    /// <summary>
    /// The date on which the contract was signed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgreementDate")]
    public DateTimeOffset? AgreementDate { get; init; }

    /// <summary>
    /// The status of the client’s autopay.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutopayStatus")]
    public AutopayStatus? AutopayStatus { get; init; }

    /// <summary>
    /// Determines if the contract is auto-renewing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoRenewing")]
    public bool? AutoRenewing { get; init; }

    /// <summary>
    /// The amount of the first autopay transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstAutoPay")]
    public double? FirstAutoPay { get; init; }

    /// <summary>
    /// The amount of the last autopay transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastAutoPay")]
    public double? LastAutoPay { get; init; }

    /// <summary>
    /// The amount of the normal recurring autopay transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NormalAutoPay")]
    public double? NormalAutoPay { get; init; }

    /// <summary>
    /// Indicates if the contract renews on a month-to-month basis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsMonthToMonth")]
    public bool? IsMonthToMonth { get; init; }

    /// <summary>
    /// The ID of the contract that this one auto-renews from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoRenewClientContractID")]
    public int? AutoRenewClientContractId { get; init; }

    /// <summary>
    /// The full text of the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContractText")]
    public string? ContractText { get; init; }

    /// <summary>
    /// Indicates whether the contract was auto-renewed from a previous one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContractAutoRenewed")]
    public bool? ContractAutoRenewed { get; init; }

    /// <summary>
    /// The name of the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContractName")]
    public string? ContractName { get; init; }

    /// <summary>
    /// The date that the contract expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// The unique ID of the sale of the contract. Each time a contract is sold, this ID increases sequentially.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The ID of the location where the contract was issued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginationLocationId")]
    public int? OriginationLocationId { get; init; }

    /// <summary>
    /// The date that the contract became active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The ID of the site where the contract was issued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public int? SiteId { get; init; }

    /// <summary>
    /// Contains details of the autopay events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpcomingAutopayEvents")]
    public IReadOnlyList<UpcomingAutopayEvent>? UpcomingAutopayEvents { get; init; }

    /// <summary>
    /// The ID of the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContractID")]
    public int? ContractId { get; init; }

    /// <summary>
    /// The date that the contract was terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationDate")]
    public DateTimeOffset? TerminationDate { get; init; }

    /// <summary>
    /// Minimum commitment value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumCommitmentValue")]
    public int? MinimumCommitmentValue { get; init; }

    /// <summary>
    /// Minimum commitment unit type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumCommitmentUnit")]
    public MinimumCommitmentUnit? MinimumCommitmentUnit { get; init; }

    /// <summary>
    /// The earliest date a contract termination can take effect if a minimum commitment applies.
    /// This represents the last day the client is obligated to remain on the contract.
    /// Returned even if the commitment has already been fulfilled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumCommitmentEndDate")]
    public DateTimeOffset? MinimumCommitmentEndDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClientContract? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PayerClientId.ValueEquals(other.PayerClientId)
            && AgreementDate.ValueEquals(other.AgreementDate)
            && AutopayStatus.ValueEquals(other.AutopayStatus)
            && AutoRenewing.ValueEquals(other.AutoRenewing)
            && FirstAutoPay.ValueEquals(other.FirstAutoPay)
            && LastAutoPay.ValueEquals(other.LastAutoPay)
            && NormalAutoPay.ValueEquals(other.NormalAutoPay)
            && IsMonthToMonth.ValueEquals(other.IsMonthToMonth)
            && AutoRenewClientContractId.ValueEquals(other.AutoRenewClientContractId)
            && ContractText.ValueEquals(other.ContractText)
            && ContractAutoRenewed.ValueEquals(other.ContractAutoRenewed)
            && ContractName.ValueEquals(other.ContractName)
            && EndDate.ValueEquals(other.EndDate)
            && Id.ValueEquals(other.Id)
            && OriginationLocationId.ValueEquals(other.OriginationLocationId)
            && StartDate.ValueEquals(other.StartDate)
            && SiteId.ValueEquals(other.SiteId)
            && UpcomingAutopayEvents.ValueEquals(other.UpcomingAutopayEvents)
            && ContractId.ValueEquals(other.ContractId)
            && TerminationDate.ValueEquals(other.TerminationDate)
            && MinimumCommitmentValue.ValueEquals(other.MinimumCommitmentValue)
            && MinimumCommitmentUnit.ValueEquals(other.MinimumCommitmentUnit)
            && MinimumCommitmentEndDate.ValueEquals(other.MinimumCommitmentEndDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PayerClientId);
        hash.AddValue(AgreementDate);
        hash.AddValue(AutopayStatus);
        hash.AddValue(AutoRenewing);
        hash.AddValue(FirstAutoPay);
        hash.AddValue(LastAutoPay);
        hash.AddValue(NormalAutoPay);
        hash.AddValue(IsMonthToMonth);
        hash.AddValue(AutoRenewClientContractId);
        hash.AddValue(ContractText);
        hash.AddValue(ContractAutoRenewed);
        hash.AddValue(ContractName);
        hash.AddValue(EndDate);
        hash.AddValue(Id);
        hash.AddValue(OriginationLocationId);
        hash.AddValue(StartDate);
        hash.AddValue(SiteId);
        hash.AddValue(UpcomingAutopayEvents);
        hash.AddValue(ContractId);
        hash.AddValue(TerminationDate);
        hash.AddValue(MinimumCommitmentValue);
        hash.AddValue(MinimumCommitmentUnit);
        hash.AddValue(MinimumCommitmentEndDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
