using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of the dimension.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsIoTDimensionsApi>))]
public sealed class TypeAwsIoTDimensionsApi : OpenStringEnum<TypeAwsIoTDimensionsApi>
{
    private TypeAwsIoTDimensionsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsIoTDimensionsApi TopicFilter = new("TOPIC_FILTER");

    public TResult Match<TResult>(Func<TResult> onTopicFilter, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TopicFilter => onTopicFilter(),
            _ => otherwise(Value)
        };

    public void Match(Action onTopicFilter, Action<string> otherwise)
    {
        if (this == TopicFilter) onTopicFilter();
        else otherwise(Value);
    }
}
