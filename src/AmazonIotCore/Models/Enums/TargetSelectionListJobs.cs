using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TargetSelectionListJobs>))]
public sealed class TargetSelectionListJobs : OpenStringEnum<TargetSelectionListJobs>
{
    private TargetSelectionListJobs(string value) : base(value)
    {
    }

    public static readonly TargetSelectionListJobs Continuous = new("CONTINUOUS");

    public static readonly TargetSelectionListJobs Snapshot = new("SNAPSHOT");

    public TResult Match<TResult>(Func<TResult> onContinuous,
        Func<TResult> onSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Continuous => onContinuous(),
            _ when this == Snapshot => onSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onContinuous, Action onSnapshot, Action<string> otherwise)
    {
        if (this == Continuous) onContinuous();
        else if (this == Snapshot) onSnapshot();
        else otherwise(Value);
    }
}
