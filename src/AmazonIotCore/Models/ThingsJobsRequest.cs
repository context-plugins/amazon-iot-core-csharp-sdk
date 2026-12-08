using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ThingsJobsRequest
{
    /// <summary>
    /// The new status for the job execution (IN_PROGRESS, FAILED, SUCCESS, or REJECTED). This must be specified on every update.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusThingsJobsRequest Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional. A collection of name/value pairs that describe the status of the job execution. If not specified, the statusDetails are unchanged. The maximum length of the value in the name/value pair is 1,024 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusDetails")]
    public IReadOnlyDictionary<string, string>? StatusDetails
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies the amount of time this device has to finish execution of this job. If the job execution status is not set to a terminal state before this timer expires, or before the timer is reset (by again calling UpdateJobExecution, setting the status to IN_PROGRESS, and specifying a new timeout value in this field) the job execution status will be automatically set to TIMED_OUT. Note that setting or resetting the step timeout has no effect on the in progress timeout that may have been specified when the job was created (CreateJob using field timeoutConfig). Valid values for this parameter range
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stepTimeoutInMinutes")]
    public int? StepTimeoutInMinutes { get; init; }

    /// <summary>
    /// Optional. The expected current version of the job execution. Each time you update the job execution, its version is incremented. If the version of the job execution stored in Jobs does not match, the update is rejected with a VersionMismatch error, and an ErrorResponse that contains the current job execution status data is returned. (This makes it unnecessary to perform a separate DescribeJobExecution request in order to obtain the job execution status data.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedVersion")]
    public int? ExpectedVersion { get; init; }

    /// <summary>
    /// Optional. When included and set to true, the response contains the JobExecutionState data. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeJobExecutionState")]
    public bool? IncludeJobExecutionState { get; init; }

    /// <summary>
    /// Optional. When set to true, the response contains the job document. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeJobDocument")]
    public bool? IncludeJobDocument { get; init; }

    /// <summary>
    /// Optional. A number that identifies a particular job execution on a particular device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionNumber")]
    public int? ExecutionNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingsJobsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && StatusDetails.ValueEquals(other.StatusDetails)
            && StepTimeoutInMinutes.ValueEquals(other.StepTimeoutInMinutes)
            && ExpectedVersion.ValueEquals(other.ExpectedVersion)
            && IncludeJobExecutionState.ValueEquals(other.IncludeJobExecutionState)
            && IncludeJobDocument.ValueEquals(other.IncludeJobDocument)
            && ExecutionNumber.ValueEquals(other.ExecutionNumber)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(StatusDetails);
        hash.AddValue(StepTimeoutInMinutes);
        hash.AddValue(ExpectedVersion);
        hash.AddValue(IncludeJobExecutionState);
        hash.AddValue(IncludeJobDocument);
        hash.AddValue(ExecutionNumber);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
