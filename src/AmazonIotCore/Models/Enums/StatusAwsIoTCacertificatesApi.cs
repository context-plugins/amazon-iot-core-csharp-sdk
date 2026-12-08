using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the CA certificate. The status value REGISTER_INACTIVE is deprecated and should not be used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTCacertificatesApi>))]
public sealed class StatusAwsIoTCacertificatesApi : OpenStringEnum<StatusAwsIoTCacertificatesApi>
{
    private StatusAwsIoTCacertificatesApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTCacertificatesApi Active = new("ACTIVE");

    public static readonly StatusAwsIoTCacertificatesApi Inactive = new("INACTIVE");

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
