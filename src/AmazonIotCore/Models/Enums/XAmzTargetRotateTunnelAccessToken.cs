using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRotateTunnelAccessToken>))]
public sealed class XAmzTargetRotateTunnelAccessToken : OpenStringEnum<XAmzTargetRotateTunnelAccessToken>
{
    private XAmzTargetRotateTunnelAccessToken(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRotateTunnelAccessToken IoTSecuredTunnelingRotateTunnelAccessToken = new(
        "IoTSecuredTunneling.RotateTunnelAccessToken");

    public TResult Match<TResult>(Func<TResult> onIoTSecuredTunnelingRotateTunnelAccessToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTSecuredTunnelingRotateTunnelAccessToken => onIoTSecuredTunnelingRotateTunnelAccessToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTSecuredTunnelingRotateTunnelAccessToken, Action<string> otherwise)
    {
        if (this == IoTSecuredTunnelingRotateTunnelAccessToken) onIoTSecuredTunnelingRotateTunnelAccessToken();
        else otherwise(Value);
    }
}
