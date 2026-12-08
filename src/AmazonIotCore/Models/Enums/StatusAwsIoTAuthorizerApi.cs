using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the authorizer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTAuthorizerApi>))]
public sealed class StatusAwsIoTAuthorizerApi : OpenStringEnum<StatusAwsIoTAuthorizerApi>
{
    private StatusAwsIoTAuthorizerApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTAuthorizerApi Active = new("ACTIVE");

    public static readonly StatusAwsIoTAuthorizerApi Inactive = new("INACTIVE");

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
