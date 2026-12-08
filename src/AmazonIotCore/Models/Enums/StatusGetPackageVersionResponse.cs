using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status associated to the package version. For more information, see Package version lifecycle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetPackageVersionResponse>))]
public sealed class StatusGetPackageVersionResponse : OpenStringEnum<StatusGetPackageVersionResponse>
{
    private StatusGetPackageVersionResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetPackageVersionResponse Draft = new("DRAFT");

    public static readonly StatusGetPackageVersionResponse Published = new("PUBLISHED");

    public static readonly StatusGetPackageVersionResponse Deprecated = new("DEPRECATED");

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
