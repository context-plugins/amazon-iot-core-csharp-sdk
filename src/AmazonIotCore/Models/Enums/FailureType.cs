using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of job execution failures that can initiate a job abort.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureType>))]
public sealed class FailureType : OpenStringEnum<FailureType>
{
    private FailureType(string value) : base(value)
    {
    }

    public static readonly FailureType Failed = new("FAILED");

    public static readonly FailureType Rejected = new("REJECTED");

    public static readonly FailureType TimedOut = new("TIMED_OUT");

    public static readonly FailureType All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onRejected,
        Func<TResult> onTimedOut,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Rejected => onRejected(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action onRejected, Action onTimedOut, Action onAll, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Rejected) onRejected();
        else if (this == TimedOut) onTimedOut();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
