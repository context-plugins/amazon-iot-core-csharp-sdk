using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the command execution. After your devices receive the command and start performing the operations specified in the command, it can use the UpdateCommandExecution MQTT API to update the status information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetCommandExecutionResponse>))]
public sealed class StatusGetCommandExecutionResponse : OpenStringEnum<StatusGetCommandExecutionResponse>
{
    private StatusGetCommandExecutionResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetCommandExecutionResponse Created = new("CREATED");

    public static readonly StatusGetCommandExecutionResponse InProgress = new("IN_PROGRESS");

    public static readonly StatusGetCommandExecutionResponse Succeeded = new("SUCCEEDED");

    public static readonly StatusGetCommandExecutionResponse Failed = new("FAILED");

    public static readonly StatusGetCommandExecutionResponse Rejected = new("REJECTED");

    public static readonly StatusGetCommandExecutionResponse TimedOut = new("TIMED_OUT");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onInProgress,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onRejected,
        Func<TResult> onTimedOut,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == InProgress => onInProgress(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Rejected => onRejected(),
            _ when this == TimedOut => onTimedOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onInProgress,
        Action onSucceeded,
        Action onFailed,
        Action onRejected,
        Action onTimedOut,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == InProgress) onInProgress();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Rejected) onRejected();
        else if (this == TimedOut) onTimedOut();
        else otherwise(Value);
    }
}
