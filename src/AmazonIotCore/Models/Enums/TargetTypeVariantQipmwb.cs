using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TargetTypeVariantQipmwb>))]
public sealed class TargetTypeVariantQipmwb : OpenStringEnum<TargetTypeVariantQipmwb>
{
    private TargetTypeVariantQipmwb(string value) : base(value)
    {
    }

    public static readonly TargetTypeVariantQipmwb Default = new("DEFAULT");

    public static readonly TargetTypeVariantQipmwb ThingGroup = new("THING_GROUP");

    public static readonly TargetTypeVariantQipmwb ClientId = new("CLIENT_ID");

    public static readonly TargetTypeVariantQipmwb SourceIp = new("SOURCE_IP");

    public static readonly TargetTypeVariantQipmwb PrincipalId = new("PRINCIPAL_ID");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onThingGroup,
        Func<TResult> onClientId,
        Func<TResult> onSourceIp,
        Func<TResult> onPrincipalId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == ThingGroup => onThingGroup(),
            _ when this == ClientId => onClientId(),
            _ when this == SourceIp => onSourceIp(),
            _ when this == PrincipalId => onPrincipalId(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault,
        Action onThingGroup,
        Action onClientId,
        Action onSourceIp,
        Action onPrincipalId,
        Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == ThingGroup) onThingGroup();
        else if (this == ClientId) onClientId();
        else if (this == SourceIp) onSourceIp();
        else if (this == PrincipalId) onPrincipalId();
        else otherwise(Value);
    }
}
