using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record GetCommandExecutionResponse
{
    /// <summary>
    /// The unique identifier of the command execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionId")]
    public string? ExecutionId { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the command. For example, arn:aws:iot:::command/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commandArn")]
    public string? CommandArn { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the device on which the command execution is being performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetArn")]
    public string? TargetArn { get; init; }

    /// <summary>
    /// The status of the command execution. After your devices receive the command and start performing the operations specified in the command, it can use the UpdateCommandExecution MQTT API to update the status information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusGetCommandExecutionResponse? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public StatusReason? StatusReason { get; init; }

    /// <summary>
    /// The result value for the current state of the command execution. The status provides information about the progress of the command execution. The device can use the result field to share additional details about the execution such as a return value of a remote function call. If you use the AWS-IoT-FleetWise namespace, then this field is not applicable in the API response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("result")]
    public IReadOnlyDictionary<string, CommandExecutionResult>? Result
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The list of parameters that the StartCommandExecution API used when performing the command on the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, CommandParameterValue>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies the amount of time in seconds that the device can take to finish a command execution. A timer starts when the command execution is created. If the command execution status is not set to another terminal state before the timer expires, it will automatically update to TIMED_OUT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionTimeoutSeconds")]
    public int? ExecutionTimeoutSeconds { get; init; }

    /// <summary>
    /// The timestamp, when the command execution was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp, when the command execution was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The timestamp, when the command execution was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The timestamp, when the command execution was completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedAt")]
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>
    /// The time to live (TTL) parameter that indicates the duration for which executions will be retained in your account. The default value is six months.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeToLive")]
    public DateTimeOffset? TimeToLive { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCommandExecutionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExecutionId.ValueEquals(other.ExecutionId)
            && CommandArn.ValueEquals(other.CommandArn)
            && TargetArn.ValueEquals(other.TargetArn)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && Result.ValueEquals(other.Result)
            && Parameters.ValueEquals(other.Parameters)
            && ExecutionTimeoutSeconds.ValueEquals(other.ExecutionTimeoutSeconds)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && CompletedAt.ValueEquals(other.CompletedAt)
            && TimeToLive.ValueEquals(other.TimeToLive)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExecutionId);
        hash.AddValue(CommandArn);
        hash.AddValue(TargetArn);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(Result);
        hash.AddValue(Parameters);
        hash.AddValue(ExecutionTimeoutSeconds);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(StartedAt);
        hash.AddValue(CompletedAt);
        hash.AddValue(TimeToLive);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
