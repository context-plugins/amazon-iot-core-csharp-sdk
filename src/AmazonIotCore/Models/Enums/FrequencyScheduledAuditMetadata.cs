using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// How often the scheduled audit occurs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FrequencyScheduledAuditMetadata>))]
public sealed class FrequencyScheduledAuditMetadata : OpenStringEnum<FrequencyScheduledAuditMetadata>
{
    private FrequencyScheduledAuditMetadata(string value) : base(value)
    {
    }

    public static readonly FrequencyScheduledAuditMetadata Daily = new("DAILY");

    public static readonly FrequencyScheduledAuditMetadata Weekly = new("WEEKLY");

    public static readonly FrequencyScheduledAuditMetadata Biweekly = new("BIWEEKLY");

    public static readonly FrequencyScheduledAuditMetadata Monthly = new("MONTHLY");

    public TResult Match<TResult>(Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onBiweekly,
        Func<TResult> onMonthly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Biweekly => onBiweekly(),
            _ when this == Monthly => onMonthly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDaily, Action onWeekly, Action onBiweekly, Action onMonthly, Action<string> otherwise)
    {
        if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Biweekly) onBiweekly();
        else if (this == Monthly) onMonthly();
        else otherwise(Value);
    }
}
