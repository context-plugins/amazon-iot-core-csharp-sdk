using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The vendor of the positioning solver.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SolverProvider>))]
public sealed class SolverProvider : OpenStringEnum<SolverProvider>
{
    private SolverProvider(string value) : base(value)
    {
    }

    public static readonly SolverProvider Semtech = new("Semtech");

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
