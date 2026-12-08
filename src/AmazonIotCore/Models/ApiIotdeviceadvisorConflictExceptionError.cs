using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ApiIotdeviceadvisorConflictExceptionError
{
    /// <summary>
    /// Sends a Conflict Exception message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
