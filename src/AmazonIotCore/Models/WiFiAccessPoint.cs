using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record WiFiAccessPoint
{
    /// <summary>
    /// Wi-Fi MAC Address.
    /// </summary>
    [JsonPropertyName("MacAddress")]
    public required string MacAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Received signal strength (dBm) of the WLAN measurement data.
    /// </summary>
    [JsonPropertyName("Rss")]
    public required int Rss { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
