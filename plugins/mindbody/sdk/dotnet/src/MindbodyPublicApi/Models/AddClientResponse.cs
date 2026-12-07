using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record AddClientResponse
{
    /// <summary>
    /// The Client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Client")]
    public Client? Client { get; init; }

    /// <summary>
    /// The overall status of the operation.
    /// "Success" indicates the client was created and all non-critical operations completed successfully.
    /// "PartialSuccess" indicates the client was created but one or more non-critical operations failed.
    /// When status is "PartialSuccess", retry only the failed operations, not the client creation itself.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// List of errors from non-critical operations that failed.
    /// Only populated when Status is "PartialSuccess".
    /// Each error includes the operation name and a message suitable for logging or retry decisions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Errors")]
    public IReadOnlyList<OperationErrorResponse>? Errors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddClientResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Client.ValueEquals(other.Client)
            && Status.ValueEquals(other.Status)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Client);
        hash.AddValue(Status);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
