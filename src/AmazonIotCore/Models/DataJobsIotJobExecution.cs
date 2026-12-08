using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record DataJobsIotJobExecution
{
    /// <summary>
    /// The unique identifier you assigned to this job when it was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobId")]
    public string? JobId { get; init; }

    /// <summary>
    /// The name of the thing that is executing the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    public string? ThingName { get; init; }

    /// <summary>
    /// The status of the job execution. Can be one of: "QUEUED", "IN_PROGRESS", "FAILED", "SUCCESS", "CANCELED", "TIMED_OUT", "REJECTED", or "REMOVED".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAwsIoTJobsApi? Status { get; init; }

    /// <summary>
    /// A collection of name/value pairs that describe the status of the job execution. The maximum length of the value in the name/value pair is 1,024 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusDetails")]
    public IReadOnlyDictionary<string, string>? StatusDetails
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The time, in seconds since the epoch, when the job execution was enqueued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queuedAt")]
    public int? QueuedAt { get; init; }

    /// <summary>
    /// The time, in seconds since the epoch, when the job execution was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public int? StartedAt { get; init; }

    /// <summary>
    /// The time, in seconds since the epoch, when the job execution was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public int? LastUpdatedAt { get; init; }

    /// <summary>
    /// The estimated number of seconds that remain before the job execution status will be changed to TIMED_OUT. The actual job execution timeout can occur up to 60 seconds later than the estimated duration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approximateSecondsBeforeTimedOut")]
    public int? ApproximateSecondsBeforeTimedOut { get; init; }

    /// <summary>
    /// The version of the job execution. Job execution versions are incremented each time they are updated by a device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionNumber")]
    public int? VersionNumber { get; init; }

    /// <summary>
    /// A number that identifies a particular job execution on a particular device. It can be used later in commands that return or update job execution information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionNumber")]
    public int? ExecutionNumber { get; init; }

    /// <summary>
    /// The content of the job document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobDocument")]
    public string? JobDocument { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataJobsIotJobExecution? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobId.ValueEquals(other.JobId)
            && ThingName.ValueEquals(other.ThingName)
            && Status.ValueEquals(other.Status)
            && StatusDetails.ValueEquals(other.StatusDetails)
            && QueuedAt.ValueEquals(other.QueuedAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && ApproximateSecondsBeforeTimedOut.ValueEquals(other.ApproximateSecondsBeforeTimedOut)
            && VersionNumber.ValueEquals(other.VersionNumber)
            && ExecutionNumber.ValueEquals(other.ExecutionNumber)
            && JobDocument.ValueEquals(other.JobDocument)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobId);
        hash.AddValue(ThingName);
        hash.AddValue(Status);
        hash.AddValue(StatusDetails);
        hash.AddValue(QueuedAt);
        hash.AddValue(StartedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(ApproximateSecondsBeforeTimedOut);
        hash.AddValue(VersionNumber);
        hash.AddValue(ExecutionNumber);
        hash.AddValue(JobDocument);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
