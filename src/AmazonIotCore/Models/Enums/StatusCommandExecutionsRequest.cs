using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// List all command executions for the device that have a particular status. For example, you can filter the list to display only command executions that have failed or timed out.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCommandExecutionsRequest>))]
public sealed class StatusCommandExecutionsRequest : OpenStringEnum<StatusCommandExecutionsRequest>
{
    private StatusCommandExecutionsRequest(string value) : base(value)
    {
    }

    public static readonly StatusCommandExecutionsRequest Created = new("CREATED");

    public static readonly StatusCommandExecutionsRequest InProgress = new("IN_PROGRESS");

    public static readonly StatusCommandExecutionsRequest Succeeded = new("SUCCEEDED");

    public static readonly StatusCommandExecutionsRequest Failed = new("FAILED");

    public static readonly StatusCommandExecutionsRequest Rejected = new("REJECTED");

    public static readonly StatusCommandExecutionsRequest TimedOut = new("TIMED_OUT");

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
