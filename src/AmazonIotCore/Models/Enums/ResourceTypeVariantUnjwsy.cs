using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResourceTypeVariantUnjwsy>))]
public sealed class ResourceTypeVariantUnjwsy : OpenStringEnum<ResourceTypeVariantUnjwsy>
{
    private ResourceTypeVariantUnjwsy(string value) : base(value)
    {
    }

    public static readonly ResourceTypeVariantUnjwsy WirelessDevice = new("WirelessDevice");

    public static readonly ResourceTypeVariantUnjwsy WirelessGateway = new("WirelessGateway");

    public TResult Match<TResult>(Func<TResult> onWirelessDevice,
        Func<TResult> onWirelessGateway,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WirelessDevice => onWirelessDevice(),
            _ when this == WirelessGateway => onWirelessGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onWirelessDevice, Action onWirelessGateway, Action<string> otherwise)
    {
        if (this == WirelessDevice) onWirelessDevice();
        else if (this == WirelessGateway) onWirelessGateway();
        else otherwise(Value);
    }
}
