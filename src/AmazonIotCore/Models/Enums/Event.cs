using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Event>))]
public sealed class Event : OpenStringEnum<Event>
{
    private Event(string value) : base(value)
    {
    }

    public static readonly Event CupsRequest = new("CUPS_Request");

    public static readonly Event Certificate = new("Certificate");

    public TResult Match<TResult>(Func<TResult> onCupsRequest,
        Func<TResult> onCertificate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CupsRequest => onCupsRequest(),
            _ when this == Certificate => onCertificate(),
            _ => otherwise(Value)
        };

    public void Match(Action onCupsRequest, Action onCertificate, Action<string> otherwise)
    {
        if (this == CupsRequest) onCupsRequest();
        else if (this == Certificate) onCertificate();
        else otherwise(Value);
    }
}
