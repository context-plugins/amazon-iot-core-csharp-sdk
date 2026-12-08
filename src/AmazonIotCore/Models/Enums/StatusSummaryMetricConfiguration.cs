using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the configuration of summary metrics.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSummaryMetricConfiguration>))]
public sealed class StatusSummaryMetricConfiguration : OpenStringEnum<StatusSummaryMetricConfiguration>
{
    private StatusSummaryMetricConfiguration(string value) : base(value)
    {
    }

    public static readonly StatusSummaryMetricConfiguration Enabled = new("Enabled");

    public static readonly StatusSummaryMetricConfiguration Disabled = new("Disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
