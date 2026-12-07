using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record TerminateContractRequest
{
    /// <summary>
    /// The ID of the client.
    /// NOTE: this should be the PayerClientId (from GET ClientContracts and/or GET ClientCompleteInfo), which is the ID of the client who holds the contract.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID of the sale of the contract
    /// </summary>
    [JsonPropertyName("ClientContractId")]
    public required int ClientContractId { get; init; }

    /// <summary>
    /// The contract termination date.
    /// </summary>
    [JsonPropertyName("TerminationDate")]
    public required DateTimeOffset TerminationDate { get; init; }

    /// <summary>
    /// ex. Illness, Injury, Moving, BreakingContract (Note this can be customized by each studio).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationCode")]
    public string? TerminationCode { get; init; }

    /// <summary>
    /// The comments for terminating a contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationComments")]
    public string? TerminationComments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
