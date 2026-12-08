using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The order of the geolocation target field. This field is optional. The default value is LatLon.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Order>))]
public sealed class Order : OpenStringEnum<Order>
{
    private Order(string value) : base(value)
    {
    }

    public static readonly Order LatLon = new("LatLon");

    public static readonly Order LonLat = new("LonLat");

    public TResult Match<TResult>(Func<TResult> onLatLon, Func<TResult> onLonLat, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LatLon => onLatLon(),
            _ when this == LonLat => onLonLat(),
            _ => otherwise(Value)
        };

    public void Match(Action onLatLon, Action onLonLat, Action<string> otherwise)
    {
        if (this == LatLon) onLatLon();
        else if (this == LonLat) onLonLat();
        else otherwise(Value);
    }
}
