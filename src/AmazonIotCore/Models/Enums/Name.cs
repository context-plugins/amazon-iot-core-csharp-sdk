using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The name of the aggregation type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name Statistics = new("Statistics");

    public static readonly Name Percentiles = new("Percentiles");

    public static readonly Name Cardinality = new("Cardinality");

    public TResult Match<TResult>(Func<TResult> onStatistics,
        Func<TResult> onPercentiles,
        Func<TResult> onCardinality,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Statistics => onStatistics(),
            _ when this == Percentiles => onPercentiles(),
            _ when this == Cardinality => onCardinality(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatistics, Action onPercentiles, Action onCardinality, Action<string> otherwise)
    {
        if (this == Statistics) onStatistics();
        else if (this == Percentiles) onPercentiles();
        else if (this == Cardinality) onCardinality();
        else otherwise(Value);
    }
}
