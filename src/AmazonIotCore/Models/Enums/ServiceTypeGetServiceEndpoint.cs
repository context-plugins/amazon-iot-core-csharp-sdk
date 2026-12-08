using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ServiceTypeGetServiceEndpoint>))]
public sealed class ServiceTypeGetServiceEndpoint : OpenStringEnum<ServiceTypeGetServiceEndpoint>
{
    private ServiceTypeGetServiceEndpoint(string value) : base(value)
    {
    }

    public static readonly ServiceTypeGetServiceEndpoint Cups = new("CUPS");

    public static readonly ServiceTypeGetServiceEndpoint Lns = new("LNS");

    public TResult Match<TResult>(Func<TResult> onCups, Func<TResult> onLns, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cups => onCups(),
            _ when this == Lns => onLns(),
            _ => otherwise(Value)
        };

    public void Match(Action onCups, Action onLns, Action<string> otherwise)
    {
        if (this == Cups) onCups();
        else if (this == Lns) onLns();
        else otherwise(Value);
    }
}
