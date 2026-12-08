using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ExponentialRolloutRate
{
    /// <summary>
    /// The minimum number of things that will be notified of a pending job, per minute at the start of job rollout. This parameter allows you to define the initial rate of rollout.
    /// </summary>
    [JsonPropertyName("baseRatePerMinute")]
    public required int BaseRatePerMinute { get; init; }

    /// <summary>
    /// The exponential factor to increase the rate of rollout for a job. Amazon Web Services IoT Core supports up to one digit after the decimal (for example, 1.5, but not 1.55).
    /// </summary>
    [JsonPropertyName("incrementFactor")]
    public required double IncrementFactor { get; init; }

    [JsonPropertyName("rateIncreaseCriteria")]
    public required RateIncreaseCriteria RateIncreaseCriteria
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
