using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Resource type of the resource for the position configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeAwsIoTPositionConfigurationsApi>))]
public sealed class ResourceTypeAwsIoTPositionConfigurationsApi : OpenStringEnum<ResourceTypeAwsIoTPositionConfigurationsApi>
{
    private ResourceTypeAwsIoTPositionConfigurationsApi(string value) : base(value)
    {
    }

    public static readonly ResourceTypeAwsIoTPositionConfigurationsApi WirelessDevice = new("WirelessDevice");

    public static readonly ResourceTypeAwsIoTPositionConfigurationsApi WirelessGateway = new("WirelessGateway");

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
