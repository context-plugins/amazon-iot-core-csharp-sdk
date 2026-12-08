using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsIoTTagsApi>))]
public sealed class XAmzTargetAwsIoTTagsApi : OpenStringEnum<XAmzTargetAwsIoTTagsApi>
{
    private XAmzTargetAwsIoTTagsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsIoTTagsApi IoTSecuredTunnelingListTagsForResource = new(
        "IoTSecuredTunneling.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onIoTSecuredTunnelingListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTSecuredTunnelingListTagsForResource => onIoTSecuredTunnelingListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTSecuredTunnelingListTagsForResource, Action<string> otherwise)
    {
        if (this == IoTSecuredTunnelingListTagsForResource) onIoTSecuredTunnelingListTagsForResource();
        else otherwise(Value);
    }
}
