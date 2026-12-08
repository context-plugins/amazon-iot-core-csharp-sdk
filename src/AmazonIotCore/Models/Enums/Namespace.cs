using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The namespace of the command.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Namespace>))]
public sealed class Namespace : OpenStringEnum<Namespace>
{
    private Namespace(string value) : base(value)
    {
    }

    public static readonly Namespace AwsIoT = new("AWS-IoT");

    public static readonly Namespace AwsIoTFleetWise = new("AWS-IoT-FleetWise");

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
