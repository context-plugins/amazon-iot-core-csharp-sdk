using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the job, one of IN_PROGRESS, CANCELED, DELETION_IN_PROGRESS or COMPLETED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusJob>))]
public sealed class StatusJob : OpenStringEnum<StatusJob>
{
    private StatusJob(string value) : base(value)
    {
    }

    public static readonly StatusJob InProgress = new("IN_PROGRESS");

    public static readonly StatusJob Canceled = new("CANCELED");

    public static readonly StatusJob Completed = new("COMPLETED");

    public static readonly StatusJob DeletionInProgress = new("DELETION_IN_PROGRESS");

    public static readonly StatusJob Scheduled = new("SCHEDULED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCanceled,
        Func<TResult> onCompleted,
        Func<TResult> onDeletionInProgress,
        Func<TResult> onScheduled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Canceled => onCanceled(),
            _ when this == Completed => onCompleted(),
            _ when this == DeletionInProgress => onDeletionInProgress(),
            _ when this == Scheduled => onScheduled(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCanceled,
        Action onCompleted,
        Action onDeletionInProgress,
        Action onScheduled,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Canceled) onCanceled();
        else if (this == Completed) onCompleted();
        else if (this == DeletionInProgress) onDeletionInProgress();
        else if (this == Scheduled) onScheduled();
        else otherwise(Value);
    }
}
