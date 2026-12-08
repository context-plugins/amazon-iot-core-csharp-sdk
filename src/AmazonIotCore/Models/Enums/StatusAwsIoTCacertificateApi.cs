using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of a CA certificate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTCacertificateApi>))]
public sealed class StatusAwsIoTCacertificateApi : OpenStringEnum<StatusAwsIoTCacertificateApi>
{
    private StatusAwsIoTCacertificateApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTCacertificateApi Active = new("ACTIVE");

    public static readonly StatusAwsIoTCacertificateApi Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
