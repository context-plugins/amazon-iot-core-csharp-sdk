using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Sidewalk device status notification.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventAwsIoTOperationsApi>))]
public sealed class EventAwsIoTOperationsApi : OpenStringEnum<EventAwsIoTOperationsApi>
{
    private EventAwsIoTOperationsApi(string value) : base(value)
    {
    }

    public static readonly EventAwsIoTOperationsApi Discovered = new("discovered");

    public static readonly EventAwsIoTOperationsApi Lost = new("lost");

    public static readonly EventAwsIoTOperationsApi Ack = new("ack");

    public static readonly EventAwsIoTOperationsApi Nack = new("nack");

    public static readonly EventAwsIoTOperationsApi Passthrough = new("passthrough");

    public TResult Match<TResult>(Func<TResult> onDiscovered,
        Func<TResult> onLost,
        Func<TResult> onAck,
        Func<TResult> onNack,
        Func<TResult> onPassthrough,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Discovered => onDiscovered(),
            _ when this == Lost => onLost(),
            _ when this == Ack => onAck(),
            _ when this == Nack => onNack(),
            _ when this == Passthrough => onPassthrough(),
            _ => otherwise(Value)
        };

    public void Match(Action onDiscovered,
        Action onLost,
        Action onAck,
        Action onNack,
        Action onPassthrough,
        Action<string> otherwise)
    {
        if (this == Discovered) onDiscovered();
        else if (this == Lost) onLost();
        else if (this == Ack) onAck();
        else if (this == Nack) onNack();
        else if (this == Passthrough) onPassthrough();
        else otherwise(Value);
    }
}
