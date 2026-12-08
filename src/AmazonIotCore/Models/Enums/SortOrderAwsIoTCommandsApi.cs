using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortOrderAwsIoTCommandsApi>))]
public sealed class SortOrderAwsIoTCommandsApi : OpenStringEnum<SortOrderAwsIoTCommandsApi>
{
    private SortOrderAwsIoTCommandsApi(string value) : base(value)
    {
    }

    public static readonly SortOrderAwsIoTCommandsApi Ascending = new("ASCENDING");

    public static readonly SortOrderAwsIoTCommandsApi Descending = new("DESCENDING");

    public TResult Match<TResult>(Func<TResult> onAscending,
        Func<TResult> onDescending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ascending => onAscending(),
            _ when this == Descending => onDescending(),
            _ => otherwise(Value)
        };

    public void Match(Action onAscending, Action onDescending, Action<string> otherwise)
    {
        if (this == Ascending) onAscending();
        else if (this == Descending) onDescending();
        else otherwise(Value);
    }
}
