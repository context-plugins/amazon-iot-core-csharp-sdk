using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the update authorizer request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAuthorizerRequestUpdateAuthorizer>))]
public sealed class StatusAuthorizerRequestUpdateAuthorizer : OpenStringEnum<StatusAuthorizerRequestUpdateAuthorizer>
{
    private StatusAuthorizerRequestUpdateAuthorizer(string value) : base(value)
    {
    }

    public static readonly StatusAuthorizerRequestUpdateAuthorizer Active = new("ACTIVE");

    public static readonly StatusAuthorizerRequestUpdateAuthorizer Inactive = new("INACTIVE");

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
