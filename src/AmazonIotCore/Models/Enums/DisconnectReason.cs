using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The reason that the client is disconnected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DisconnectReason>))]
public sealed class DisconnectReason : OpenStringEnum<DisconnectReason>
{
    private DisconnectReason(string value) : base(value)
    {
    }

    public static readonly DisconnectReason AuthError = new("AUTH_ERROR");

    public static readonly DisconnectReason ClientInitiatedDisconnect = new("CLIENT_INITIATED_DISCONNECT");

    public static readonly DisconnectReason ClientError = new("CLIENT_ERROR");

    public static readonly DisconnectReason ConnectionLost = new("CONNECTION_LOST");

    public static readonly DisconnectReason DuplicateClientid = new("DUPLICATE_CLIENTID");

    public static readonly DisconnectReason ForbiddenAccess = new("FORBIDDEN_ACCESS");

    public static readonly DisconnectReason MqttKeepAliveTimeout = new("MQTT_KEEP_ALIVE_TIMEOUT");

    public static readonly DisconnectReason ServerError = new("SERVER_ERROR");

    public static readonly DisconnectReason ServerInitiatedDisconnect = new("SERVER_INITIATED_DISCONNECT");

    public static readonly DisconnectReason ApiInitiatedDisconnect = new("API_INITIATED_DISCONNECT");

    public static readonly DisconnectReason Throttled = new("THROTTLED");

    public static readonly DisconnectReason WebsocketTtlExpiration = new("WEBSOCKET_TTL_EXPIRATION");

    public static readonly DisconnectReason CustomauthTtlExpiration = new("CUSTOMAUTH_TTL_EXPIRATION");

    public static readonly DisconnectReason Unknown = new("UNKNOWN");

    public static readonly DisconnectReason None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAuthError,
        Func<TResult> onClientInitiatedDisconnect,
        Func<TResult> onClientError,
        Func<TResult> onConnectionLost,
        Func<TResult> onDuplicateClientid,
        Func<TResult> onForbiddenAccess,
        Func<TResult> onMqttKeepAliveTimeout,
        Func<TResult> onServerError,
        Func<TResult> onServerInitiatedDisconnect,
        Func<TResult> onApiInitiatedDisconnect,
        Func<TResult> onThrottled,
        Func<TResult> onWebsocketTtlExpiration,
        Func<TResult> onCustomauthTtlExpiration,
        Func<TResult> onUnknown,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AuthError => onAuthError(),
            _ when this == ClientInitiatedDisconnect => onClientInitiatedDisconnect(),
            _ when this == ClientError => onClientError(),
            _ when this == ConnectionLost => onConnectionLost(),
            _ when this == DuplicateClientid => onDuplicateClientid(),
            _ when this == ForbiddenAccess => onForbiddenAccess(),
            _ when this == MqttKeepAliveTimeout => onMqttKeepAliveTimeout(),
            _ when this == ServerError => onServerError(),
            _ when this == ServerInitiatedDisconnect => onServerInitiatedDisconnect(),
            _ when this == ApiInitiatedDisconnect => onApiInitiatedDisconnect(),
            _ when this == Throttled => onThrottled(),
            _ when this == WebsocketTtlExpiration => onWebsocketTtlExpiration(),
            _ when this == CustomauthTtlExpiration => onCustomauthTtlExpiration(),
            _ when this == Unknown => onUnknown(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuthError,
        Action onClientInitiatedDisconnect,
        Action onClientError,
        Action onConnectionLost,
        Action onDuplicateClientid,
        Action onForbiddenAccess,
        Action onMqttKeepAliveTimeout,
        Action onServerError,
        Action onServerInitiatedDisconnect,
        Action onApiInitiatedDisconnect,
        Action onThrottled,
        Action onWebsocketTtlExpiration,
        Action onCustomauthTtlExpiration,
        Action onUnknown,
        Action onNone,
        Action<string> otherwise)
    {
        if (this == AuthError) onAuthError();
        else if (this == ClientInitiatedDisconnect) onClientInitiatedDisconnect();
        else if (this == ClientError) onClientError();
        else if (this == ConnectionLost) onConnectionLost();
        else if (this == DuplicateClientid) onDuplicateClientid();
        else if (this == ForbiddenAccess) onForbiddenAccess();
        else if (this == MqttKeepAliveTimeout) onMqttKeepAliveTimeout();
        else if (this == ServerError) onServerError();
        else if (this == ServerInitiatedDisconnect) onServerInitiatedDisconnect();
        else if (this == ApiInitiatedDisconnect) onApiInitiatedDisconnect();
        else if (this == Throttled) onThrottled();
        else if (this == WebsocketTtlExpiration) onWebsocketTtlExpiration();
        else if (this == CustomauthTtlExpiration) onCustomauthTtlExpiration();
        else if (this == Unknown) onUnknown();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
