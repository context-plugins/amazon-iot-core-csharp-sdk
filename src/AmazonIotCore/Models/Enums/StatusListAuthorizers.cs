using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListAuthorizers>))]
public sealed class StatusListAuthorizers : OpenStringEnum<StatusListAuthorizers>
{
    private StatusListAuthorizers(string value) : base(value)
    {
    }

    public static readonly StatusListAuthorizers Active = new("ACTIVE");

    public static readonly StatusListAuthorizers Inactive = new("INACTIVE");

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
