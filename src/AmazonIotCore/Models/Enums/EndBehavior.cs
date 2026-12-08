using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Specifies the end behavior for all job executions after a job reaches the selected endTime. If endTime is not selected when creating the job, then endBehavior does not apply.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndBehavior>))]
public sealed class EndBehavior : OpenStringEnum<EndBehavior>
{
    private EndBehavior(string value) : base(value)
    {
    }

    public static readonly EndBehavior StopRollout = new("STOP_ROLLOUT");

    public static readonly EndBehavior Cancel = new("CANCEL");

    public static readonly EndBehavior ForceCancel = new("FORCE_CANCEL");

    public TResult Match<TResult>(Func<TResult> onStopRollout,
        Func<TResult> onCancel,
        Func<TResult> onForceCancel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StopRollout => onStopRollout(),
            _ when this == Cancel => onCancel(),
            _ when this == ForceCancel => onForceCancel(),
            _ => otherwise(Value)
        };

    public void Match(Action onStopRollout, Action onCancel, Action onForceCancel, Action<string> otherwise)
    {
        if (this == StopRollout) onStopRollout();
        else if (this == Cancel) onCancel();
        else if (this == ForceCancel) onForceCancel();
        else otherwise(Value);
    }
}
