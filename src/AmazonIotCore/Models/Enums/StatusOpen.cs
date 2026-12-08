using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of a tunnel. Valid values are: Open and Closed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusOpen>))]
public sealed class StatusOpen : OpenStringEnum<StatusOpen>
{
    private StatusOpen(string value) : base(value)
    {
    }

    public static readonly StatusOpen Open = new("OPEN");

    public static readonly StatusOpen Closed = new("CLOSED");

    public TResult Match<TResult>(Func<TResult> onOpen, Func<TResult> onClosed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onClosed, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
