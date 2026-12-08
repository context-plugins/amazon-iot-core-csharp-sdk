using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The vendor of the solver object.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Provider>))]
public sealed class Provider : OpenStringEnum<Provider>
{
    private Provider(string value) : base(value)
    {
    }

    public static readonly Provider Semtech = new("Semtech");

    public TResult Match<TResult>(Func<TResult> onSemtech, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Semtech => onSemtech(),
            _ => otherwise(Value)
        };

    public void Match(Action onSemtech, Action<string> otherwise)
    {
        if (this == Semtech) onSemtech();
        else otherwise(Value);
    }
}
