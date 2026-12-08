using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DlClass>))]
public sealed class DlClass : OpenStringEnum<DlClass>
{
    private DlClass(string value) : base(value)
    {
    }

    public static readonly DlClass ClassB = new("ClassB");

    public static readonly DlClass ClassC = new("ClassC");

    public TResult Match<TResult>(Func<TResult> onClassB, Func<TResult> onClassC, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ClassB => onClassB(),
            _ when this == ClassC => onClassC(),
            _ => otherwise(Value)
        };

    public void Match(Action onClassB, Action onClassC, Action<string> otherwise)
    {
        if (this == ClassB) onClassB();
        else if (this == ClassC) onClassC();
        else otherwise(Value);
    }
}
