using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record TaskStatisticsForAuditCheck
{
    /// <summary>
    /// The total number of findings to which a task is being applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalFindingsCount")]
    public int? TotalFindingsCount { get; init; }

    /// <summary>
    /// The number of findings for which at least one of the actions failed when applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedFindingsCount")]
    public int? FailedFindingsCount { get; init; }

    /// <summary>
    /// The number of findings for which all mitigation actions succeeded when applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("succeededFindingsCount")]
    public int? SucceededFindingsCount { get; init; }

    /// <summary>
    /// The number of findings skipped because of filter conditions provided in the parameters to the command.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("skippedFindingsCount")]
    public int? SkippedFindingsCount { get; init; }

    /// <summary>
    /// The number of findings to which the mitigation action task was canceled when applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canceledFindingsCount")]
    public int? CanceledFindingsCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
