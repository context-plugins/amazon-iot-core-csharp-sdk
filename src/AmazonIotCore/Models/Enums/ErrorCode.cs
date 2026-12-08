using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The errorCode representing the validation failure error if the SBOM validation failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode IncompatibleFormat = new("INCOMPATIBLE_FORMAT");

    public static readonly ErrorCode FileSizeLimitExceeded = new("FILE_SIZE_LIMIT_EXCEEDED");

    public TResult Match<TResult>(Func<TResult> onIncompatibleFormat,
        Func<TResult> onFileSizeLimitExceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IncompatibleFormat => onIncompatibleFormat(),
            _ when this == FileSizeLimitExceeded => onFileSizeLimitExceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncompatibleFormat, Action onFileSizeLimitExceeded, Action<string> otherwise)
    {
        if (this == IncompatibleFormat) onIncompatibleFormat();
        else if (this == FileSizeLimitExceeded) onFileSizeLimitExceeded();
        else otherwise(Value);
    }
}
