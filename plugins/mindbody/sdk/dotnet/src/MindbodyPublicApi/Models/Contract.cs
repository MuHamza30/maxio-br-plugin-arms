using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record Contract
{
    /// <summary>
    /// The contract’s ID at the subscriber’s business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public int? Id { get; init; }

    /// <summary>
    /// The name of the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description of the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the membership that was assigned to the client when the client signed up for a contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignsMembershipId")]
    public int? AssignsMembershipId { get; init; }

    /// <summary>
    /// The name of the membership that was assigned to the client when the client signed up for this contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignsMembershipName")]
    public string? AssignsMembershipName { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that this membership is intended to be shown to clients in client experiences.&lt;br /&gt;
    /// When <c>false</c>, this contract should only be shown to staff members.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoldOnline")]
    public bool? SoldOnline { get; init; }

    /// <summary>
    /// Contains information about the items in the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContractItems")]
    public IReadOnlyList<ContractItem>? ContractItems { get; init; }

    /// <summary>
    /// Defines whether this contract is treated as an introductory offer. If this is an introductory offer, then clients are always charged a set number of times rather than month to month, using their AutoPays. Possible values are:
    /// * None
    /// * NewConsumer
    /// * NewAndReturningConsumer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntroOffer")]
    public string? IntroOffer { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutopaySchedule")]
    public AutopaySchedule? AutopaySchedule { get; init; }

    /// <summary>
    /// The number of times that the AutoPay is to be run. This value is null if <c>FrequencyType</c> is <c>MonthToMonth</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfAutopays")]
    public int? NumberOfAutopays { get; init; }

    /// <summary>
    /// Defines whether the AutoPay, if applicable to this contract, runs on a set schedule or when the pricing option runs out or expires. Possible values are:
    /// * OnSetSchedule
    /// * PricingOptionRunsOutOrExpires
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutopayTriggerType")]
    public string? AutopayTriggerType { get; init; }

    /// <summary>
    /// The renewal action to be taken when this AutoPay is completed. Possible values are:
    /// * ContractExpires
    /// * ContractAutomaticallyRenews
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionUponCompletionOfAutopays")]
    public string? ActionUponCompletionOfAutopays { get; init; }

    /// <summary>
    /// The value that indicates when clients are charged. Possible values are:
    /// * OnSaleDate
    /// * FirstOfTheMonth
    /// * FifteenthOfTheMonth
    /// * LastDayOfTheMonth
    /// * FirstOrFifteenthOfTheMonth
    /// * FirstOrSixteenthOfTheMonth
    /// * FifteenthOrEndOfTheMonth
    /// * SpecificDate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientsChargedOn")]
    public string? ClientsChargedOn { get; init; }

    /// <summary>
    /// If <c>ClientsChargedOn</c> is defined as a specific date, this property holds the value of that date. Otherwise, this property is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientsChargedOnSpecificDate")]
    public DateTimeOffset? ClientsChargedOnSpecificDate { get; init; }

    /// <summary>
    /// The calculated discount applied to the items in this contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiscountAmount")]
    public double? DiscountAmount { get; init; }

    /// <summary>
    /// The amount of the deposit required for this contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DepositAmount")]
    public double? DepositAmount { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the first payment for the AutoPay is free.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstAutopayFree")]
    public bool? FirstAutopayFree { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the last payment for the AutoPay is free.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastAutopayFree")]
    public bool? LastAutopayFree { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client can terminate this contract on the Internet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientTerminateOnline")]
    public bool? ClientTerminateOnline { get; init; }

    /// <summary>
    /// Contains information about the memberships that can purchase this contract. If null, then no membership restrictions exist, and anyone can purchase the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MembershipTypeRestrictions")]
    public IReadOnlyList<MembershipTypeRestriction>? MembershipTypeRestrictions { get; init; }

    /// <summary>
    /// The IDs of the locations where this contract may be sold. If there are no restrictions, this value is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationPurchaseRestrictionIds")]
    public IReadOnlyList<int>? LocationPurchaseRestrictionIds { get; init; }

    /// <summary>
    /// Location names where the contract may be purchased. If this value is null, there are no restrictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationPurchaseRestrictionNames")]
    public IReadOnlyList<string>? LocationPurchaseRestrictionNames { get; init; }

    /// <summary>
    /// Business-defined terms and conditions for the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgreementTerms")]
    public string? AgreementTerms { get; init; }

    /// <summary>
    /// When <c>true</c>, clients who purchase the contract are prompted to agree to the terms of the contract the next time that they log in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequiresElectronicConfirmation")]
    public bool? RequiresElectronicConfirmation { get; init; }

    /// <summary>
    /// When <c>true</c>, this contract establishes an AutoPay on the client’s account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutopayEnabled")]
    public bool? AutopayEnabled { get; init; }

    /// <summary>
    /// The subtotal of the amount that the client is to be charged when signing up for the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstPaymentAmountSubtotal")]
    public double? FirstPaymentAmountSubtotal { get; init; }

    /// <summary>
    /// The amount of tax that the client is to be charged when signing up for the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstPaymentAmountTax")]
    public double? FirstPaymentAmountTax { get; init; }

    /// <summary>
    /// The total amount that the client is to be charged when signing up for the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstPaymentAmountTotal")]
    public double? FirstPaymentAmountTotal { get; init; }

    /// <summary>
    /// The subtotal amount that the client is to be charged on an ongoing basis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringPaymentAmountSubtotal")]
    public double? RecurringPaymentAmountSubtotal { get; init; }

    /// <summary>
    /// The amount of tax the client is to be charged on an ongoing basis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringPaymentAmountTax")]
    public double? RecurringPaymentAmountTax { get; init; }

    /// <summary>
    /// The total amount that the client is to be charged on an ongoing basis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringPaymentAmountTotal")]
    public double? RecurringPaymentAmountTotal { get; init; }

    /// <summary>
    /// The subtotal amount that the client is to be charged over the lifespan of the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalContractAmountSubtotal")]
    public double? TotalContractAmountSubtotal { get; init; }

    /// <summary>
    /// The total amount of tax the client is to be charged over the lifespan of the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalContractAmountTax")]
    public double? TotalContractAmountTax { get; init; }

    /// <summary>
    /// The total amount the client is to be charged over the lifespan of the contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalContractAmountTotal")]
    public double? TotalContractAmountTotal { get; init; }

    /// <summary>
    /// Subtotal promotional period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromoPaymentAmountSubtotal")]
    public double? PromoPaymentAmountSubtotal { get; init; }

    /// <summary>
    /// Taxes of promotional period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromoPaymentAmountTax")]
    public double? PromoPaymentAmountTax { get; init; }

    /// <summary>
    /// Total of promotional period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PromoPaymentAmountTotal")]
    public double? PromoPaymentAmountTotal { get; init; }

    /// <summary>
    /// Number of times that the AutoPay runs under the promotional period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfPromoAutopays")]
    public int? NumberOfPromoAutopays { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Contract? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && AssignsMembershipId.ValueEquals(other.AssignsMembershipId)
            && AssignsMembershipName.ValueEquals(other.AssignsMembershipName)
            && SoldOnline.ValueEquals(other.SoldOnline)
            && ContractItems.ValueEquals(other.ContractItems)
            && IntroOffer.ValueEquals(other.IntroOffer)
            && AutopaySchedule.ValueEquals(other.AutopaySchedule)
            && NumberOfAutopays.ValueEquals(other.NumberOfAutopays)
            && AutopayTriggerType.ValueEquals(other.AutopayTriggerType)
            && ActionUponCompletionOfAutopays.ValueEquals(other.ActionUponCompletionOfAutopays)
            && ClientsChargedOn.ValueEquals(other.ClientsChargedOn)
            && ClientsChargedOnSpecificDate.ValueEquals(other.ClientsChargedOnSpecificDate)
            && DiscountAmount.ValueEquals(other.DiscountAmount)
            && DepositAmount.ValueEquals(other.DepositAmount)
            && FirstAutopayFree.ValueEquals(other.FirstAutopayFree)
            && LastAutopayFree.ValueEquals(other.LastAutopayFree)
            && ClientTerminateOnline.ValueEquals(other.ClientTerminateOnline)
            && MembershipTypeRestrictions.ValueEquals(other.MembershipTypeRestrictions)
            && LocationPurchaseRestrictionIds.ValueEquals(other.LocationPurchaseRestrictionIds)
            && LocationPurchaseRestrictionNames.ValueEquals(other.LocationPurchaseRestrictionNames)
            && AgreementTerms.ValueEquals(other.AgreementTerms)
            && RequiresElectronicConfirmation.ValueEquals(other.RequiresElectronicConfirmation)
            && AutopayEnabled.ValueEquals(other.AutopayEnabled)
            && FirstPaymentAmountSubtotal.ValueEquals(other.FirstPaymentAmountSubtotal)
            && FirstPaymentAmountTax.ValueEquals(other.FirstPaymentAmountTax)
            && FirstPaymentAmountTotal.ValueEquals(other.FirstPaymentAmountTotal)
            && RecurringPaymentAmountSubtotal.ValueEquals(other.RecurringPaymentAmountSubtotal)
            && RecurringPaymentAmountTax.ValueEquals(other.RecurringPaymentAmountTax)
            && RecurringPaymentAmountTotal.ValueEquals(other.RecurringPaymentAmountTotal)
            && TotalContractAmountSubtotal.ValueEquals(other.TotalContractAmountSubtotal)
            && TotalContractAmountTax.ValueEquals(other.TotalContractAmountTax)
            && TotalContractAmountTotal.ValueEquals(other.TotalContractAmountTotal)
            && PromoPaymentAmountSubtotal.ValueEquals(other.PromoPaymentAmountSubtotal)
            && PromoPaymentAmountTax.ValueEquals(other.PromoPaymentAmountTax)
            && PromoPaymentAmountTotal.ValueEquals(other.PromoPaymentAmountTotal)
            && NumberOfPromoAutopays.ValueEquals(other.NumberOfPromoAutopays)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(AssignsMembershipId);
        hash.AddValue(AssignsMembershipName);
        hash.AddValue(SoldOnline);
        hash.AddValue(ContractItems);
        hash.AddValue(IntroOffer);
        hash.AddValue(AutopaySchedule);
        hash.AddValue(NumberOfAutopays);
        hash.AddValue(AutopayTriggerType);
        hash.AddValue(ActionUponCompletionOfAutopays);
        hash.AddValue(ClientsChargedOn);
        hash.AddValue(ClientsChargedOnSpecificDate);
        hash.AddValue(DiscountAmount);
        hash.AddValue(DepositAmount);
        hash.AddValue(FirstAutopayFree);
        hash.AddValue(LastAutopayFree);
        hash.AddValue(ClientTerminateOnline);
        hash.AddValue(MembershipTypeRestrictions);
        hash.AddValue(LocationPurchaseRestrictionIds);
        hash.AddValue(LocationPurchaseRestrictionNames);
        hash.AddValue(AgreementTerms);
        hash.AddValue(RequiresElectronicConfirmation);
        hash.AddValue(AutopayEnabled);
        hash.AddValue(FirstPaymentAmountSubtotal);
        hash.AddValue(FirstPaymentAmountTax);
        hash.AddValue(FirstPaymentAmountTotal);
        hash.AddValue(RecurringPaymentAmountSubtotal);
        hash.AddValue(RecurringPaymentAmountTax);
        hash.AddValue(RecurringPaymentAmountTotal);
        hash.AddValue(TotalContractAmountSubtotal);
        hash.AddValue(TotalContractAmountTax);
        hash.AddValue(TotalContractAmountTotal);
        hash.AddValue(PromoPaymentAmountSubtotal);
        hash.AddValue(PromoPaymentAmountTax);
        hash.AddValue(PromoPaymentAmountTotal);
        hash.AddValue(NumberOfPromoAutopays);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
