using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record AwsJobExponentialRolloutRate
{
    /// <summary>
    /// The minimum number of things that will be notified of a pending job, per minute, at the start of the job rollout. This is the initial rate of the rollout.
    /// </summary>
    [JsonPropertyName("baseRatePerMinute")]
    public required int BaseRatePerMinute { get; init; }

    /// <summary>
    /// The rate of increase for a job rollout. The number of things notified is multiplied by this factor.
    /// </summary>
    [JsonPropertyName("incrementFactor")]
    public required double IncrementFactor { get; init; }

    [JsonPropertyName("rateIncreaseCriteria")]
    public required AwsJobRateIncreaseCriteria RateIncreaseCriteria
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
