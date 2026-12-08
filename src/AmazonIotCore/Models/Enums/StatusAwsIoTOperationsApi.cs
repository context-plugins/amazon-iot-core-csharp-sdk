using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The connection status of the tunnel. Valid values are CONNECTED and DISCONNECTED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTOperationsApi>))]
public sealed class StatusAwsIoTOperationsApi : OpenStringEnum<StatusAwsIoTOperationsApi>
{
    private StatusAwsIoTOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTOperationsApi Connected = new("CONNECTED");

    public static readonly StatusAwsIoTOperationsApi Disconnected = new("DISCONNECTED");

    public TResult Match<TResult>(Func<TResult> onConnected,
        Func<TResult> onDisconnected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Connected => onConnected(),
            _ when this == Disconnected => onDisconnected(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnected, Action onDisconnected, Action<string> otherwise)
    {
        if (this == Connected) onConnected();
        else if (this == Disconnected) onDisconnected();
        else otherwise(Value);
    }
}
