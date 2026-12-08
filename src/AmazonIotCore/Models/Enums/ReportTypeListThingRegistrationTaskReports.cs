using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReportTypeListThingRegistrationTaskReports>))]
public sealed class ReportTypeListThingRegistrationTaskReports : OpenStringEnum<ReportTypeListThingRegistrationTaskReports>
{
    private ReportTypeListThingRegistrationTaskReports(string value) : base(value)
    {
    }

    public static readonly ReportTypeListThingRegistrationTaskReports Errors = new("ERRORS");

    public static readonly ReportTypeListThingRegistrationTaskReports Results = new("RESULTS");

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
