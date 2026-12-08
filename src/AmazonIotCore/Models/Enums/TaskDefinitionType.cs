using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TaskDefinitionType>))]
public sealed class TaskDefinitionType : OpenStringEnum<TaskDefinitionType>
{
    private TaskDefinitionType(string value) : base(value)
    {
    }

    public static readonly TaskDefinitionType Update = new("UPDATE");

    public TResult Match<TResult>(Func<TResult> onUpdate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Update => onUpdate(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpdate, Action<string> otherwise)
    {
        if (this == Update) onUpdate();
        else otherwise(Value);
    }
}
