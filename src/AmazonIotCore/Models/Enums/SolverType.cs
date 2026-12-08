using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of solver used to identify the position of the resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SolverType>))]
public sealed class SolverType : OpenStringEnum<SolverType>
{
    private SolverType(string value) : base(value)
    {
    }

    public static readonly SolverType Gnss = new("GNSS");

    public TResult Match<TResult>(Func<TResult> onGnss, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gnss => onGnss(),
            _ => otherwise(Value)
        };

    public void Match(Action onGnss, Action<string> otherwise)
    {
        if (this == Gnss) onGnss();
        else otherwise(Value);
    }
}
