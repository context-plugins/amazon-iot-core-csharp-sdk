using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record PositionSolverDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SemtechGnss")]
    public SemtechGnssDetail? SemtechGnss { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
