using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The aggregation period of the summary metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AggregationPeriodSummaryMetricQuery>))]
public sealed class AggregationPeriodSummaryMetricQuery : OpenStringEnum<AggregationPeriodSummaryMetricQuery>
{
    private AggregationPeriodSummaryMetricQuery(string value) : base(value)
    {
    }

    public static readonly AggregationPeriodSummaryMetricQuery OneHour = new("OneHour");

    public static readonly AggregationPeriodSummaryMetricQuery OneDay = new("OneDay");

    public static readonly AggregationPeriodSummaryMetricQuery OneWeek = new("OneWeek");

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
