using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the job execution. Can be one of: "QUEUED", "IN_PROGRESS", "FAILED", "SUCCESS", "CANCELED", "TIMED_OUT", "REJECTED", or "REMOVED".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTJobsApi>))]
public sealed class StatusAwsIoTJobsApi : OpenStringEnum<StatusAwsIoTJobsApi>
{
    private StatusAwsIoTJobsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTJobsApi Queued = new("QUEUED");

    public static readonly StatusAwsIoTJobsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAwsIoTJobsApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAwsIoTJobsApi Failed = new("FAILED");

    public static readonly StatusAwsIoTJobsApi TimedOut = new("TIMED_OUT");

    public static readonly StatusAwsIoTJobsApi Rejected = new("REJECTED");

    public static readonly StatusAwsIoTJobsApi Removed = new("REMOVED");

    public static readonly StatusAwsIoTJobsApi Canceled = new("CANCELED");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onInProgress,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onTimedOut,
        Func<TResult> onRejected,
        Func<TResult> onRemoved,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == InProgress => onInProgress(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == Rejected => onRejected(),
            _ when this == Removed => onRemoved(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onInProgress,
        Action onSucceeded,
        Action onFailed,
        Action onTimedOut,
        Action onRejected,
        Action onRemoved,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == InProgress) onInProgress();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == TimedOut) onTimedOut();
        else if (this == Rejected) onRejected();
        else if (this == Removed) onRemoved();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
