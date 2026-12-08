using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CreateCommandResponse
{
    /// <summary>
    /// The unique identifier for the command.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commandId")]
    public string? CommandId { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the command. For example, arn:aws:iot:::command/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commandArn")]
    public string? CommandArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
