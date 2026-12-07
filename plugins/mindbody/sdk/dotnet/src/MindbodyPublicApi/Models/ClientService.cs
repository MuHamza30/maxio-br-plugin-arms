using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models.Enums;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A service that is on a client's account.
/// </summary>
public record ClientService
{
    /// <summary>
    /// The date that this pricing option became active and could be used to pay for services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveDate")]
    public DateTimeOffset? ActiveDate { get; init; }

    /// <summary>
    /// The number of service sessions this pricing option contained when first purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    /// <summary>
    /// When <c>true</c>, there are service sessions remaining on the pricing option that can be used pay for the current session.&lt;br /&gt;
    /// When <c>false</c>, the client cannot use this pricing option to pay for other services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Current")]
    public bool? Current { get; init; }

    /// <summary>
    /// The date when the pricing option expires and can no longer be used to pay for services, even if unused service sessions remain on the option; expressed as UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationDate")]
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>
    /// The unique ID assigned to this pricing option, specific to when it was purchased by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public long? Id { get; init; }

    /// <summary>
    /// The unique ID of this pricing option, not specific to any client's purchase of it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductId")]
    public int? ProductId { get; init; }

    /// <summary>
    /// The name of this pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The date on which the client paid for this pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentDate")]
    public DateTimeOffset? PaymentDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Program")]
    public Program? Program { get; init; }

    /// <summary>
    /// The number of service sessions remaining in the pricing option that can still be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Remaining")]
    public int? Remaining { get; init; }

    /// <summary>
    /// The ID of the subscriber site associated with this pricing option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public int? SiteId { get; init; }

    /// <summary>
    /// The action taken.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionVariantHxzhiv? Action { get; init; }

    /// <summary>
    /// The Client ID assigned to this pricing option, specific to when it was purchased by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientID")]
    public string? ClientId { get; init; }

    /// <summary>
    /// Identification for purchased service is returned or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Returned")]
    public bool? Returned { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
