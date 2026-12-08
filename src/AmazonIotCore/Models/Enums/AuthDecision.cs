using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The final authorization decision of this scenario. Multiple statements are taken into account when determining the authorization decision. An explicit deny statement can override multiple allow statements.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthDecision>))]
public sealed class AuthDecision : OpenStringEnum<AuthDecision>
{
    private AuthDecision(string value) : base(value)
    {
    }

    public static readonly AuthDecision Allowed = new("ALLOWED");

    public static readonly AuthDecision ExplicitDeny = new("EXPLICIT_DENY");

    public static readonly AuthDecision ImplicitDeny = new("IMPLICIT_DENY");

    public TResult Match<TResult>(Func<TResult> onAllowed,
        Func<TResult> onExplicitDeny,
        Func<TResult> onImplicitDeny,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allowed => onAllowed(),
            _ when this == ExplicitDeny => onExplicitDeny(),
            _ when this == ImplicitDeny => onImplicitDeny(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllowed, Action onExplicitDeny, Action onImplicitDeny, Action<string> otherwise)
    {
        if (this == Allowed) onAllowed();
        else if (this == ExplicitDeny) onExplicitDeny();
        else if (this == ImplicitDeny) onImplicitDeny();
        else otherwise(Value);
    }
}
