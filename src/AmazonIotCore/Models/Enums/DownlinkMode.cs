using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Indicates whether to send the downlink message in sequential mode or concurrent mode, or to use only the chosen gateways from the previous uplink message transmission.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DownlinkMode>))]
public sealed class DownlinkMode : OpenStringEnum<DownlinkMode>
{
    private DownlinkMode(string value) : base(value)
    {
    }

    public static readonly DownlinkMode Sequential = new("SEQUENTIAL");

    public static readonly DownlinkMode Concurrent = new("CONCURRENT");

    public static readonly DownlinkMode UsingUplinkGateway = new("USING_UPLINK_GATEWAY");

    public TResult Match<TResult>(Func<TResult> onSequential,
        Func<TResult> onConcurrent,
        Func<TResult> onUsingUplinkGateway,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sequential => onSequential(),
            _ when this == Concurrent => onConcurrent(),
            _ when this == UsingUplinkGateway => onUsingUplinkGateway(),
            _ => otherwise(Value)
        };

    public void Match(Action onSequential, Action onConcurrent, Action onUsingUplinkGateway, Action<string> otherwise)
    {
        if (this == Sequential) onSequential();
        else if (this == Concurrent) onConcurrent();
        else if (this == UsingUplinkGateway) onUsingUplinkGateway();
        else otherwise(Value);
    }
}
