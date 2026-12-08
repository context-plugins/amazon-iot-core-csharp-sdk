using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of a CA certificate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCaCertificateDescription>))]
public sealed class StatusCaCertificateDescription : OpenStringEnum<StatusCaCertificateDescription>
{
    private StatusCaCertificateDescription(string value) : base(value)
    {
    }

    public static readonly StatusCaCertificateDescription Active = new("ACTIVE");

    public static readonly StatusCaCertificateDescription Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
