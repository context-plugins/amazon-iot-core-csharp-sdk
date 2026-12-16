using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record AwsJobAbortCriteria
{
    /// <summary>
    /// The type of job execution failures that can initiate a job abort.
    /// </summary>
    [JsonPropertyName("failureType")]
    public required FailureType FailureType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of job action to take to initiate the job abort.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("action")]
    public string Action { get; private init; } = "CANCEL";

    /// <summary>
    /// The minimum percentage of job execution failures that must occur to initiate the job abort. Amazon Web Services IoT Core supports up to two digits after the decimal (for example, 10.9 and 10.99, but not 10.999).
    /// </summary>
    [JsonPropertyName("thresholdPercentage")]
    public required double ThresholdPercentage { get; init; }

    /// <summary>
    /// The minimum number of things which must receive job execution notifications before the job can be aborted.
    /// </summary>
    [JsonPropertyName("minNumberOfExecutedThings")]
    public required int MinNumberOfExecutedThings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
