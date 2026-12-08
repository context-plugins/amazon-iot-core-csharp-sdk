using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record RetryCriteria
{
    /// <summary>
    /// The type of job execution failures that can initiate a job retry.
    /// </summary>
    [JsonPropertyName("failureType")]
    public required FailureTypeRetryCriteria FailureType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of retries allowed for a failure type for the job.
    /// </summary>
    [JsonPropertyName("numberOfRetries")]
    public required int NumberOfRetries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
