using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ValidationResultListSbomValidationResults>))]
public sealed class ValidationResultListSbomValidationResults : OpenStringEnum<ValidationResultListSbomValidationResults>
{
    private ValidationResultListSbomValidationResults(string value) : base(value)
    {
    }

    public static readonly ValidationResultListSbomValidationResults Failed = new("FAILED");

    public static readonly ValidationResultListSbomValidationResults Succeeded = new("SUCCEEDED");

    public TResult Match<TResult>(Func<TResult> onFailed, Func<TResult> onSucceeded, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Succeeded => onSucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action onSucceeded, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Succeeded) onSucceeded();
        else otherwise(Value);
    }
}
