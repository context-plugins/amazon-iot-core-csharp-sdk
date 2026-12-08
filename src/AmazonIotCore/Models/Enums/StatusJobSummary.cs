using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The job summary status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusJobSummary>))]
public sealed class StatusJobSummary : OpenStringEnum<StatusJobSummary>
{
    private StatusJobSummary(string value) : base(value)
    {
    }

    public static readonly StatusJobSummary InProgress = new("IN_PROGRESS");

    public static readonly StatusJobSummary Canceled = new("CANCELED");

    public static readonly StatusJobSummary Completed = new("COMPLETED");

    public static readonly StatusJobSummary DeletionInProgress = new("DELETION_IN_PROGRESS");

    public static readonly StatusJobSummary Scheduled = new("SCHEDULED");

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
