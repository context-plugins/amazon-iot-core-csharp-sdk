using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The end result of the SBOM validation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValidationResultEnum>))]
public sealed class ValidationResultEnum : OpenStringEnum<ValidationResultEnum>
{
    private ValidationResultEnum(string value) : base(value)
    {
    }

    public static readonly ValidationResultEnum Failed = new("FAILED");

    public static readonly ValidationResultEnum Succeeded = new("SUCCEEDED");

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
