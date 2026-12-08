using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of action for which the principal is being authorized.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionTypeAwsIoTTestAuthorizationApi>))]
public sealed class ActionTypeAwsIoTTestAuthorizationApi : OpenStringEnum<ActionTypeAwsIoTTestAuthorizationApi>
{
    private ActionTypeAwsIoTTestAuthorizationApi(string value) : base(value)
    {
    }

    public static readonly ActionTypeAwsIoTTestAuthorizationApi Publish = new("PUBLISH");

    public static readonly ActionTypeAwsIoTTestAuthorizationApi Subscribe = new("SUBSCRIBE");

    public static readonly ActionTypeAwsIoTTestAuthorizationApi Receive = new("RECEIVE");

    public static readonly ActionTypeAwsIoTTestAuthorizationApi Connect = new("CONNECT");

    public TResult Match<TResult>(Func<TResult> onPublish,
        Func<TResult> onSubscribe,
        Func<TResult> onReceive,
        Func<TResult> onConnect,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Publish => onPublish(),
            _ when this == Subscribe => onSubscribe(),
            _ when this == Receive => onReceive(),
            _ when this == Connect => onConnect(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublish,
        Action onSubscribe,
        Action onReceive,
        Action onConnect,
        Action<string> otherwise)
    {
        if (this == Publish) onPublish();
        else if (this == Subscribe) onSubscribe();
        else if (this == Receive) onReceive();
        else if (this == Connect) onConnect();
        else otherwise(Value);
    }
}
