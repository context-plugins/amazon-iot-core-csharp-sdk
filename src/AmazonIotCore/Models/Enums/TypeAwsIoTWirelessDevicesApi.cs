using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Application type, which can be specified to obtain real-time position information of your LoRaWAN device.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsIoTWirelessDevicesApi>))]
public sealed class TypeAwsIoTWirelessDevicesApi : OpenStringEnum<TypeAwsIoTWirelessDevicesApi>
{
    private TypeAwsIoTWirelessDevicesApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsIoTWirelessDevicesApi SemtechGeolocation = new("SemtechGeolocation");

    public TResult Match<TResult>(Func<TResult> onSemtechGeolocation, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SemtechGeolocation => onSemtechGeolocation(),
            _ => otherwise(Value)
        };

    public void Match(Action onSemtechGeolocation, Action<string> otherwise)
    {
        if (this == SemtechGeolocation) onSemtechGeolocation();
        else otherwise(Value);
    }
}
