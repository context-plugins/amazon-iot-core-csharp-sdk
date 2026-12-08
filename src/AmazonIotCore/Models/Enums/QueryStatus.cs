using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status of the summary metric query result.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryStatus>))]
public sealed class QueryStatus : OpenStringEnum<QueryStatus>
{
    private QueryStatus(string value) : base(value)
    {
    }

    public static readonly QueryStatus Succeeded = new("Succeeded");

    public static readonly QueryStatus Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onSucceeded, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSucceeded, Action onFailed, Action<string> otherwise)
    {
        if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
