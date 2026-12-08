using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTunnel>))]
public sealed class XAmzTargetDescribeTunnel : OpenStringEnum<XAmzTargetDescribeTunnel>
{
    private XAmzTargetDescribeTunnel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTunnel IoTSecuredTunnelingDescribeTunnel = new(
        "IoTSecuredTunneling.DescribeTunnel");

    public TResult Match<TResult>(Func<TResult> onIoTSecuredTunnelingDescribeTunnel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTSecuredTunnelingDescribeTunnel => onIoTSecuredTunnelingDescribeTunnel(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTSecuredTunnelingDescribeTunnel, Action<string> otherwise)
    {
        if (this == IoTSecuredTunnelingDescribeTunnel) onIoTSecuredTunnelingDescribeTunnel();
        else otherwise(Value);
    }
}
