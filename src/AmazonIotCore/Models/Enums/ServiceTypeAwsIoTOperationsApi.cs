using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The endpoint's service type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceTypeAwsIoTOperationsApi>))]
public sealed class ServiceTypeAwsIoTOperationsApi : OpenStringEnum<ServiceTypeAwsIoTOperationsApi>
{
    private ServiceTypeAwsIoTOperationsApi(string value) : base(value)
    {
    }

    public static readonly ServiceTypeAwsIoTOperationsApi Cups = new("CUPS");

    public static readonly ServiceTypeAwsIoTOperationsApi Lns = new("LNS");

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
