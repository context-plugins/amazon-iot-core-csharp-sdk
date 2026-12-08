using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTTasksApi>))]
public sealed class StatusAwsIoTTasksApi : OpenStringEnum<StatusAwsIoTTasksApi>
{
    private StatusAwsIoTTasksApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTTasksApi Pending = new("PENDING");

    public static readonly StatusAwsIoTTasksApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAwsIoTTasksApi FirstRetry = new("FIRST_RETRY");

    public static readonly StatusAwsIoTTasksApi SecondRetry = new("SECOND_RETRY");

    public static readonly StatusAwsIoTTasksApi Completed = new("COMPLETED");

    public static readonly StatusAwsIoTTasksApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onFirstRetry,
        Func<TResult> onSecondRetry,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == FirstRetry => onFirstRetry(),
            _ when this == SecondRetry => onSecondRetry(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onFirstRetry,
        Action onSecondRetry,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == FirstRetry) onFirstRetry();
        else if (this == SecondRetry) onSecondRetry();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
