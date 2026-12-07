using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Models;

public record AddArrivalResponse
{
    /// <summary>
    /// When <c>true</c>, indicates that the arrival was added to the database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArrivalAdded")]
    public bool? ArrivalAdded { get; init; }

    /// <summary>
    /// A service that is on a client's account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientService")]
    public ClientService? ClientService { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
