using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ViolationEventAdditionalInfo
{
    /// <summary>
    /// The sensitivity of anomalous behavior evaluation. Can be Low, Medium, or High.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidenceLevel")]
    public ConfidenceLevel? ConfidenceLevel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
