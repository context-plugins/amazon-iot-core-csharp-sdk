using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MessageType>))]
public sealed class MessageType : OpenStringEnum<MessageType>
{
    private MessageType(string value) : base(value)
    {
    }

    public static readonly MessageType CustomCommandIdNotify = new("CUSTOM_COMMAND_ID_NOTIFY");

    public static readonly MessageType CustomCommandIdGet = new("CUSTOM_COMMAND_ID_GET");

    public static readonly MessageType CustomCommandIdSet = new("CUSTOM_COMMAND_ID_SET");

    public static readonly MessageType CustomCommandIdResp = new("CUSTOM_COMMAND_ID_RESP");

    public TResult Match<TResult>(Func<TResult> onCustomCommandIdNotify,
        Func<TResult> onCustomCommandIdGet,
        Func<TResult> onCustomCommandIdSet,
        Func<TResult> onCustomCommandIdResp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomCommandIdNotify => onCustomCommandIdNotify(),
            _ when this == CustomCommandIdGet => onCustomCommandIdGet(),
            _ when this == CustomCommandIdSet => onCustomCommandIdSet(),
            _ when this == CustomCommandIdResp => onCustomCommandIdResp(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomCommandIdNotify,
        Action onCustomCommandIdGet,
        Action onCustomCommandIdSet,
        Action onCustomCommandIdResp,
        Action<string> otherwise)
    {
        if (this == CustomCommandIdNotify) onCustomCommandIdNotify();
        else if (this == CustomCommandIdGet) onCustomCommandIdGet();
        else if (this == CustomCommandIdSet) onCustomCommandIdSet();
        else if (this == CustomCommandIdResp) onCustomCommandIdResp();
        else otherwise(Value);
    }
}
