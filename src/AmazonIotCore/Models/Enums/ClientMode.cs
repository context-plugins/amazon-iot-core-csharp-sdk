using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The mode of the client that will use the client token, which can be either the source or destination, or both source and destination.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClientMode>))]
public sealed class ClientMode : OpenStringEnum<ClientMode>
{
    private ClientMode(string value) : base(value)
    {
    }

    public static readonly ClientMode Source = new("SOURCE");

    public static readonly ClientMode Destination = new("DESTINATION");

    public static readonly ClientMode All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onSource,
        Func<TResult> onDestination,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Source => onSource(),
            _ when this == Destination => onDestination(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onSource, Action onDestination, Action onAll, Action<string> otherwise)
    {
        if (this == Source) onSource();
        else if (this == Destination) onDestination();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
