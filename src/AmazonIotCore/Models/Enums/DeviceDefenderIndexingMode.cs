using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Device Defender indexing mode. Valid values are: VIOLATIONS – Your thing index contains Device Defender violations. To enable Device Defender indexing, deviceDefenderIndexingMode must not be set to OFF. OFF - Device Defender indexing is disabled. For more information about Device Defender violations, see Device Defender Detect.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeviceDefenderIndexingMode>))]
public sealed class DeviceDefenderIndexingMode : OpenStringEnum<DeviceDefenderIndexingMode>
{
    private DeviceDefenderIndexingMode(string value) : base(value)
    {
    }

    public static readonly DeviceDefenderIndexingMode Off = new("OFF");

    public static readonly DeviceDefenderIndexingMode Violations = new("VIOLATIONS");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onViolations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Violations => onViolations(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onViolations, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Violations) onViolations();
        else otherwise(Value);
    }
}
