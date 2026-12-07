using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// A client credit card.
/// </summary>
public record ClientCreditCard
{
    /// <summary>
    /// The billing address for the credit card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public string? Address { get; init; }

    /// <summary>
    /// The ID of a card that is already stored in Mindbody's payment vault, as returned when the
    /// card was collected. Supported on <c>UpdateClient</c> only (<c>AddClient</c> rejects a request that
    /// supplies it), and only when the feature is enabled for your business or integration.
    /// &lt;br /&gt;
    /// When <c>CardId</c> is supplied, the card it identifies becomes the client's card on file, and the
    /// expiration date, last four digits and card type stored against the client are taken from that
    /// card. Because the card is already stored, the raw card fields must be omitted: supplying
    /// <c>CardId</c> together with any of <c>CardHolder</c>, <c>CardNumber</c>, <c>ExpMonth</c>, <c>ExpYear</c>, <c>LastFour</c>,
    /// <c>PostalCode</c> or <c>CardType</c> returns an error naming the conflicting fields, and nothing is
    /// written. <c>Address</c>, <c>City</c> and <c>State</c> may be supplied alongside <c>CardId</c> and are applied to
    /// the stored card.
    /// &lt;br /&gt;
    /// <c>CardId</c> is only supported on local (single-site) updates, so <c>CrossRegionalUpdate</c> must be
    /// set to <c>false</c>; it is one of the fields that cannot be updated for a client across a region.
    /// It also cannot be used to remove a card: a request that supplies <c>CardId</c> without a
    /// <c>CardNumber</c> attaches the identified card instead of deleting the card on file.
    /// &lt;br /&gt;
    /// Request-only: <c>CardId</c> is never returned on responses. The response card describes the card
    /// on file (masked number, last four, expiry, brand, billing address) without echoing the
    /// caller's vault id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CardId")]
    public string? CardId { get; init; }

    /// <summary>
    /// The name of the card holder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CardHolder")]
    public string? CardHolder { get; init; }

    /// <summary>
    /// The credit card number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CardNumber")]
    public string? CardNumber { get; init; }

    /// <summary>
    /// The type of credit card, for example Visa or MasterCard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CardType")]
    public string? CardType { get; init; }

    /// <summary>
    /// The city in which the billing address is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The month in which the credit card expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpMonth")]
    public string? ExpMonth { get; init; }

    /// <summary>
    /// The year in which the credit card expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpYear")]
    public string? ExpYear { get; init; }

    /// <summary>
    /// The last four digits of the credit card number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastFour")]
    public string? LastFour { get; init; }

    /// <summary>
    /// The postal code where the billing address is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostalCode")]
    public string? PostalCode { get; init; }

    /// <summary>
    /// The state that the billing address is located in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
