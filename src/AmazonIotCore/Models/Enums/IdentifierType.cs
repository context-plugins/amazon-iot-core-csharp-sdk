using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IdentifierType>))]
public sealed class IdentifierType : OpenStringEnum<IdentifierType>
{
    private IdentifierType(string value) : base(value)
    {
    }

    public static readonly IdentifierType PartnerAccountId = new("PartnerAccountId");

    public static readonly IdentifierType DevEui = new("DevEui");

    public static readonly IdentifierType GatewayEui = new("GatewayEui");

    public static readonly IdentifierType WirelessDeviceId = new("WirelessDeviceId");

    public static readonly IdentifierType WirelessGatewayId = new("WirelessGatewayId");

    public TResult Match<TResult>(Func<TResult> onPartnerAccountId,
        Func<TResult> onDevEui,
        Func<TResult> onGatewayEui,
        Func<TResult> onWirelessDeviceId,
        Func<TResult> onWirelessGatewayId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PartnerAccountId => onPartnerAccountId(),
            _ when this == DevEui => onDevEui(),
            _ when this == GatewayEui => onGatewayEui(),
            _ when this == WirelessDeviceId => onWirelessDeviceId(),
            _ when this == WirelessGatewayId => onWirelessGatewayId(),
            _ => otherwise(Value)
        };

    public void Match(Action onPartnerAccountId,
        Action onDevEui,
        Action onGatewayEui,
        Action onWirelessDeviceId,
        Action onWirelessGatewayId,
        Action<string> otherwise)
    {
        if (this == PartnerAccountId) onPartnerAccountId();
        else if (this == DevEui) onDevEui();
        else if (this == GatewayEui) onGatewayEui();
        else if (this == WirelessDeviceId) onWirelessDeviceId();
        else if (this == WirelessGatewayId) onWirelessGatewayId();
        else otherwise(Value);
    }
}
