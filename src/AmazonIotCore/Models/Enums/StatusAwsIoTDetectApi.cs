using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of a mitigation action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTDetectApi>))]
public sealed class StatusAwsIoTDetectApi : OpenStringEnum<StatusAwsIoTDetectApi>
{
    private StatusAwsIoTDetectApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTDetectApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAwsIoTDetectApi Successful = new("SUCCESSFUL");

    public static readonly StatusAwsIoTDetectApi Failed = new("FAILED");

    public static readonly StatusAwsIoTDetectApi Skipped = new("SKIPPED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSuccessful,
        Func<TResult> onFailed,
        Func<TResult> onSkipped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Successful => onSuccessful(),
            _ when this == Failed => onFailed(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onSuccessful,
        Action onFailed,
        Action onSkipped,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Successful) onSuccessful();
        else if (this == Failed) onFailed();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}
