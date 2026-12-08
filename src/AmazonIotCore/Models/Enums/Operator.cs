using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Defines how the dimensionValues of a dimension are interpreted. For example, for dimension type TOPIC_FILTER, the IN operator, a message will be counted only if its topic matches one of the topic filters. With NOT_IN operator, a message will be counted only if it doesn't match any of the topic filters. The operator is optional: if it's not provided (is null), it will be interpreted as IN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Operator>))]
public sealed class Operator : OpenStringEnum<Operator>
{
    private Operator(string value) : base(value)
    {
    }

    public static readonly Operator In = new("IN");

    public static readonly Operator NotIn = new("NOT_IN");

    public TResult Match<TResult>(Func<TResult> onIn, Func<TResult> onNotIn, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == In => onIn(),
            _ when this == NotIn => onNotIn(),
            _ => otherwise(Value)
        };

    public void Match(Action onIn, Action onNotIn, Action<string> otherwise)
    {
        if (this == In) onIn();
        else if (this == NotIn) onNotIn();
        else otherwise(Value);
    }
}
