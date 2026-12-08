using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the package version. For more information, see Package version lifecycle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTVersionsApi>))]
public sealed class StatusAwsIoTVersionsApi : OpenStringEnum<StatusAwsIoTVersionsApi>
{
    private StatusAwsIoTVersionsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTVersionsApi Draft = new("DRAFT");

    public static readonly StatusAwsIoTVersionsApi Published = new("PUBLISHED");

    public static readonly StatusAwsIoTVersionsApi Deprecated = new("DEPRECATED");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onPublished,
        Func<TResult> onDeprecated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Published => onPublished(),
            _ when this == Deprecated => onDeprecated(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft, Action onPublished, Action onDeprecated, Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Published) onPublished();
        else if (this == Deprecated) onDeprecated();
        else otherwise(Value);
    }
}
