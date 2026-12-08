using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of positioning solver used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsIoTPositionConfigurationsApi>))]
public sealed class TypeAwsIoTPositionConfigurationsApi : OpenStringEnum<TypeAwsIoTPositionConfigurationsApi>
{
    private TypeAwsIoTPositionConfigurationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsIoTPositionConfigurationsApi Gnss = new("GNSS");

    public TResult Match<TResult>(Func<TResult> onGnss, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gnss => onGnss(),
            _ => otherwise(Value)
        };

    public void Match(Action onGnss, Action<string> otherwise)
    {
        if (this == Gnss) onGnss();
        else otherwise(Value);
    }
}
