using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The aggregation period of the metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AggregationPeriod>))]
public sealed class AggregationPeriod : OpenStringEnum<AggregationPeriod>
{
    private AggregationPeriod(string value) : base(value)
    {
    }

    public static readonly AggregationPeriod OneHour = new("OneHour");

    public static readonly AggregationPeriod OneDay = new("OneDay");

    public static readonly AggregationPeriod OneWeek = new("OneWeek");

    public TResult Match<TResult>(Func<TResult> onOneHour,
        Func<TResult> onOneDay,
        Func<TResult> onOneWeek,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneHour => onOneHour(),
            _ when this == OneDay => onOneDay(),
            _ when this == OneWeek => onOneWeek(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneHour, Action onOneDay, Action onOneWeek, Action<string> otherwise)
    {
        if (this == OneHour) onOneHour();
        else if (this == OneDay) onOneDay();
        else if (this == OneWeek) onOneWeek();
        else otherwise(Value);
    }
}
