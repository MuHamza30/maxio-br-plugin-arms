using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record DirectDebitInfo
{
    /// <summary>
    /// The name on the bank account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NameOnAccount")]
    public string? NameOnAccount { get; init; }

    /// <summary>
    /// The routing number for the bank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingNumber")]
    public string? RoutingNumber { get; init; }

    /// <summary>
    /// The last four of the bank account number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountNumber")]
    public string? AccountNumber { get; init; }

    /// <summary>
    /// The account type.
    ///
    /// Possible values:
    /// * Checking
    /// * Savings
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountType")]
    public string? AccountType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
