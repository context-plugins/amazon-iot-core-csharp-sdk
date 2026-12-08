using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record LocationAction
{
    /// <summary>
    /// The IAM role that grants permission to write to the Amazon Location resource.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the tracker resource in Amazon Location in which the location is updated.
    /// </summary>
    [JsonPropertyName("trackerName")]
    public required string TrackerName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID of the device providing the location data.
    /// </summary>
    [JsonPropertyName("deviceId")]
    public required string DeviceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public LocationTimestamp? Timestamp { get; init; }

    /// <summary>
    /// A string that evaluates to a double value that represents the latitude of the device's location.
    /// </summary>
    [JsonPropertyName("latitude")]
    public required string Latitude
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A string that evaluates to a double value that represents the longitude of the device's location.
    /// </summary>
    [JsonPropertyName("longitude")]
    public required string Longitude
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
