using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record JobProcessDetails
{
    /// <summary>
    /// The target devices to which the job execution is being rolled out. This value will be null after the job execution has finished rolling out to all the target devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processingTargets")]
    public IReadOnlyList<string>? ProcessingTargets { get; init; }

    /// <summary>
    /// The number of things that cancelled the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfCanceledThings")]
    public int? NumberOfCanceledThings { get; init; }

    /// <summary>
    /// The number of things which successfully completed the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfSucceededThings")]
    public int? NumberOfSucceededThings { get; init; }

    /// <summary>
    /// The number of things that failed executing the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfFailedThings")]
    public int? NumberOfFailedThings { get; init; }

    /// <summary>
    /// The number of things that rejected the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfRejectedThings")]
    public int? NumberOfRejectedThings { get; init; }

    /// <summary>
    /// The number of things that are awaiting execution of the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfQueuedThings")]
    public int? NumberOfQueuedThings { get; init; }

    /// <summary>
    /// The number of things currently executing the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfInProgressThings")]
    public int? NumberOfInProgressThings { get; init; }

    /// <summary>
    /// The number of things that are no longer scheduled to execute the job because they have been deleted or have been removed from the group that was a target of the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfRemovedThings")]
    public int? NumberOfRemovedThings { get; init; }

    /// <summary>
    /// The number of things whose job execution status is TIMED_OUT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfTimedOutThings")]
    public int? NumberOfTimedOutThings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobProcessDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProcessingTargets.ValueEquals(other.ProcessingTargets)
            && NumberOfCanceledThings.ValueEquals(other.NumberOfCanceledThings)
            && NumberOfSucceededThings.ValueEquals(other.NumberOfSucceededThings)
            && NumberOfFailedThings.ValueEquals(other.NumberOfFailedThings)
            && NumberOfRejectedThings.ValueEquals(other.NumberOfRejectedThings)
            && NumberOfQueuedThings.ValueEquals(other.NumberOfQueuedThings)
            && NumberOfInProgressThings.ValueEquals(other.NumberOfInProgressThings)
            && NumberOfRemovedThings.ValueEquals(other.NumberOfRemovedThings)
            && NumberOfTimedOutThings.ValueEquals(other.NumberOfTimedOutThings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProcessingTargets);
        hash.AddValue(NumberOfCanceledThings);
        hash.AddValue(NumberOfSucceededThings);
        hash.AddValue(NumberOfFailedThings);
        hash.AddValue(NumberOfRejectedThings);
        hash.AddValue(NumberOfQueuedThings);
        hash.AddValue(NumberOfInProgressThings);
        hash.AddValue(NumberOfRemovedThings);
        hash.AddValue(NumberOfTimedOutThings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
