using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<NamespaceListCommands>))]
public sealed class NamespaceListCommands : OpenStringEnum<NamespaceListCommands>
{
    private NamespaceListCommands(string value) : base(value)
    {
    }

    public static readonly NamespaceListCommands AwsIoT = new("AWS-IoT");

    public static readonly NamespaceListCommands AwsIoTFleetWise = new("AWS-IoT-FleetWise");

    public TResult Match<TResult>(Func<TResult> onAwsIoT,
        Func<TResult> onAwsIoTFleetWise,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIoT => onAwsIoT(),
            _ when this == AwsIoTFleetWise => onAwsIoTFleetWise(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIoT, Action onAwsIoTFleetWise, Action<string> otherwise)
    {
        if (this == AwsIoT) onAwsIoT();
        else if (this == AwsIoTFleetWise) onAwsIoTFleetWise();
        else otherwise(Value);
    }
}
