using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

/// <summary>
/// Remove Clients From Classes Request
/// </summary>
public record RemoveClientsFromClassesRequest
{
    /// <summary>
    /// This object includes
    /// <c>ClientIds</c>: List of the RSSID(string) of the clients to remove from the specified class.
    ///  <c>ClassId</c>: The ID(number) of the class that you want to remove the clients from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Details")]
    public IReadOnlyList<ClassClientDetail>? Details { get; init; }

    /// <summary>
    /// When <c>true</c>, the request ensures that its parameters are valid without affecting real data.&lt;br /&gt;
    /// When <c>false</c>, the request performs as intended and may affect live client data.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Test")]
    public bool? Test { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client should be sent an email. Depending on the site and client settings, an email may or may not be sent.&lt;br /&gt;
    /// Default: <b>false</b>
    /// <b>Note</b>: When the Authorization header is passed and the SendEmail is set to <c>true</c>, then an email will be sent.
    /// When the Authorization header is passed and the SendEmail is set to <c>false</c>, then an email will not be sent.
    /// When the Authorization header is not passed and the SendEmail is set to either <c>true</c> or <c>false</c>, then an email will not be sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SendEmail")]
    public bool? SendEmail { get; init; }

    /// <summary>
    /// When <c>true</c>, indicates that the client is to be late cancelled from the class.&lt;br /&gt;
    /// When <c>false</c>, indicates that the client is to be early cancelled from the class.&lt;br /&gt;
    /// Default: <b>false</b>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LateCancel")]
    public bool? LateCancel { get; init; }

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

    public virtual bool Equals(RemoveClientsFromClassesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Details.ValueEquals(other.Details)
            && Test.ValueEquals(other.Test)
            && SendEmail.ValueEquals(other.SendEmail)
            && LateCancel.ValueEquals(other.LateCancel)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Details);
        hash.AddValue(Test);
        hash.AddValue(SendEmail);
        hash.AddValue(LateCancel);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
