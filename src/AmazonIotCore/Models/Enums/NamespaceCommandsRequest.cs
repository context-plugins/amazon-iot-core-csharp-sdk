using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The namespace of the command. The MQTT reserved topics and validations will be used for command executions according to the namespace setting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NamespaceCommandsRequest>))]
public sealed class NamespaceCommandsRequest : OpenStringEnum<NamespaceCommandsRequest>
{
    private NamespaceCommandsRequest(string value) : base(value)
    {
    }

    public static readonly NamespaceCommandsRequest AwsIoT = new("AWS-IoT");

    public static readonly NamespaceCommandsRequest AwsIoTFleetWise = new("AWS-IoT-FleetWise");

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
