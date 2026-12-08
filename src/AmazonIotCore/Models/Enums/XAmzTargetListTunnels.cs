using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTunnels>))]
public sealed class XAmzTargetListTunnels : OpenStringEnum<XAmzTargetListTunnels>
{
    private XAmzTargetListTunnels(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTunnels IoTSecuredTunnelingListTunnels = new(
        "IoTSecuredTunneling.ListTunnels");

    public TResult Match<TResult>(Func<TResult> onIoTSecuredTunnelingListTunnels, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTSecuredTunnelingListTunnels => onIoTSecuredTunnelingListTunnels(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTSecuredTunnelingListTunnels, Action<string> otherwise)
    {
        if (this == IoTSecuredTunnelingListTunnels) onIoTSecuredTunnelingListTunnels();
        else otherwise(Value);
    }
}
