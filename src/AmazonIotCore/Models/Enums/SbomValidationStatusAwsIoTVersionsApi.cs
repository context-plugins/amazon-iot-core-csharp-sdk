using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the validation for a new software bill of materials added to a software package version.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SbomValidationStatusAwsIoTVersionsApi>))]
public sealed class SbomValidationStatusAwsIoTVersionsApi : OpenStringEnum<SbomValidationStatusAwsIoTVersionsApi>
{
    private SbomValidationStatusAwsIoTVersionsApi(string value) : base(value)
    {
    }

    public static readonly SbomValidationStatusAwsIoTVersionsApi InProgress = new("IN_PROGRESS");

    public static readonly SbomValidationStatusAwsIoTVersionsApi Failed = new("FAILED");

    public static readonly SbomValidationStatusAwsIoTVersionsApi Succeeded = new("SUCCEEDED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onSucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Succeeded => onSucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onFailed, Action onSucceeded, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Succeeded) onSucceeded();
        else otherwise(Value);
    }
}
