using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ActionStatus>))]
public sealed class ActionStatus : OpenStringEnum<ActionStatus>
{
    private ActionStatus(string value) : base(value)
    {
    }

    public static readonly ActionStatus InProgress = new("IN_PROGRESS");

    public static readonly ActionStatus Completed = new("COMPLETED");

    public static readonly ActionStatus Failed = new("FAILED");

    public static readonly ActionStatus Canceled = new("CANCELED");

    public static readonly ActionStatus Skipped = new("SKIPPED");

    public static readonly ActionStatus Pending = new("PENDING");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onCanceled,
        Func<TResult> onSkipped,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Canceled => onCanceled(),
            _ when this == Skipped => onSkipped(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onCanceled,
        Action onSkipped,
        Action onPending,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Canceled) onCanceled();
        else if (this == Skipped) onSkipped();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
