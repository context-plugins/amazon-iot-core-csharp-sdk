using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The connection status of the wireless gateway.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionStatus>))]
public sealed class ConnectionStatus : OpenStringEnum<ConnectionStatus>
{
    private ConnectionStatus(string value) : base(value)
    {
    }

    public static readonly ConnectionStatus Connected = new("Connected");

    public static readonly ConnectionStatus Disconnected = new("Disconnected");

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
