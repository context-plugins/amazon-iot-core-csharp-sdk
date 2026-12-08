using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the initial validation for the software bill of materials against the Software Package Data Exchange (SPDX) and CycloneDX industry standard formats.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SbomValidationStatus>))]
public sealed class SbomValidationStatus : OpenStringEnum<SbomValidationStatus>
{
    private SbomValidationStatus(string value) : base(value)
    {
    }

    public static readonly SbomValidationStatus InProgress = new("IN_PROGRESS");

    public static readonly SbomValidationStatus Failed = new("FAILED");

    public static readonly SbomValidationStatus Succeeded = new("SUCCEEDED");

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
