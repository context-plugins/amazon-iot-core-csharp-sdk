using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IncludeSocketInformation>))]
public sealed class IncludeSocketInformation : OpenStringEnum<IncludeSocketInformation>
{
    private IncludeSocketInformation(string value) : base(value)
    {
    }

    public static readonly IncludeSocketInformation GetThingConnectivityData = new("GET_THING_CONNECTIVITY_DATA");

    public TResult Match<TResult>(Func<TResult> onGetThingConnectivityData, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GetThingConnectivityData => onGetThingConnectivityData(),
            _ => otherwise(Value)
        };

    public void Match(Action onGetThingConnectivityData, Action<string> otherwise)
    {
        if (this == GetThingConnectivityData) onGetThingConnectivityData();
        else otherwise(Value);
    }
}
