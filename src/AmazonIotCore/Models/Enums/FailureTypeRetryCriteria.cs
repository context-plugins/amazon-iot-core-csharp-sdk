using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of job execution failures that can initiate a job retry.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureTypeRetryCriteria>))]
public sealed class FailureTypeRetryCriteria : OpenStringEnum<FailureTypeRetryCriteria>
{
    private FailureTypeRetryCriteria(string value) : base(value)
    {
    }

    public static readonly FailureTypeRetryCriteria Failed = new("FAILED");

    public static readonly FailureTypeRetryCriteria TimedOut = new("TIMED_OUT");

    public static readonly FailureTypeRetryCriteria All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onTimedOut,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action onTimedOut, Action onAll, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == TimedOut) onTimedOut();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
