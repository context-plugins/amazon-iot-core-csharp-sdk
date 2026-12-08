using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status that the package version should be assigned. For more information, see Package version lifecycle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionAwsIoTVersionsApi>))]
public sealed class ActionAwsIoTVersionsApi : OpenStringEnum<ActionAwsIoTVersionsApi>
{
    private ActionAwsIoTVersionsApi(string value) : base(value)
    {
    }

    public static readonly ActionAwsIoTVersionsApi Publish = new("PUBLISH");

    public static readonly ActionAwsIoTVersionsApi Deprecate = new("DEPRECATE");

    public TResult Match<TResult>(Func<TResult> onPublish,
        Func<TResult> onDeprecate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Publish => onPublish(),
            _ when this == Deprecate => onDeprecate(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublish, Action onDeprecate, Action<string> otherwise)
    {
        if (this == Publish) onPublish();
        else if (this == Deprecate) onDeprecate();
        else otherwise(Value);
    }
}
