using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of value in Expression.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExpressionType>))]
public sealed class ExpressionType : OpenStringEnum<ExpressionType>
{
    private ExpressionType(string value) : base(value)
    {
    }

    public static readonly ExpressionType RuleName = new("RuleName");

    public static readonly ExpressionType MqttTopic = new("MqttTopic");

    public TResult Match<TResult>(Func<TResult> onRuleName,
        Func<TResult> onMqttTopic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RuleName => onRuleName(),
            _ when this == MqttTopic => onMqttTopic(),
            _ => otherwise(Value)
        };

    public void Match(Action onRuleName, Action onMqttTopic, Action<string> otherwise)
    {
        if (this == RuleName) onRuleName();
        else if (this == MqttTopic) onMqttTopic();
        else otherwise(Value);
    }
}
