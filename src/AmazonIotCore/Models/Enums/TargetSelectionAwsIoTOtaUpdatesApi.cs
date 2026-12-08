using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Specifies whether the OTA update will continue to run (CONTINUOUS), or will be complete after all those things specified as targets have completed the OTA update (SNAPSHOT). If continuous, the OTA update may also be run on a thing when a change is detected in a target. For example, an OTA update will run on a thing when the thing is added to a target group, even after the OTA update was completed by all things originally in the group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetSelectionAwsIoTOtaUpdatesApi>))]
public sealed class TargetSelectionAwsIoTOtaUpdatesApi : OpenStringEnum<TargetSelectionAwsIoTOtaUpdatesApi>
{
    private TargetSelectionAwsIoTOtaUpdatesApi(string value) : base(value)
    {
    }

    public static readonly TargetSelectionAwsIoTOtaUpdatesApi Continuous = new("CONTINUOUS");

    public static readonly TargetSelectionAwsIoTOtaUpdatesApi Snapshot = new("SNAPSHOT");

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
