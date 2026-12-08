using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The type of task report.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReportType>))]
public sealed class ReportType : OpenStringEnum<ReportType>
{
    private ReportType(string value) : base(value)
    {
    }

    public static readonly ReportType Errors = new("ERRORS");

    public static readonly ReportType Results = new("RESULTS");

    public TResult Match<TResult>(Func<TResult> onErrors, Func<TResult> onResults, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Errors => onErrors(),
            _ when this == Results => onResults(),
            _ => otherwise(Value)
        };

    public void Match(Action onErrors, Action onResults, Action<string> otherwise)
    {
        if (this == Errors) onErrors();
        else if (this == Results) onResults();
        else otherwise(Value);
    }
}
