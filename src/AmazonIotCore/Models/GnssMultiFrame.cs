using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record GnssMultiFrame
{
    /// <summary>
    /// List of GNSS scan captures. Each capture contains a payload from a single GNSS scan. The number of captures must be 2, 4, 8, 16, or 32.
    /// </summary>
    [JsonPropertyName("Captures")]
    public required IReadOnlyList<GnssCapture> Captures
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional value that gives the capture time estimate accuracy, in seconds. If capture time accuracy is not specified, default value of 300 is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaptureTimeAccuracy")]
    public double? CaptureTimeAccuracy { get; init; }

    /// <summary>
    /// Optional assistance position information, specified using latitude and longitude values in degrees. The coordinates are inside the WGS84 reference frame.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistPosition")]
    public IReadOnlyList<double>? AssistPosition { get; init; }

    /// <summary>
    /// Optional assistance altitude, which is the altitude of the device at capture time, specified in meters above the WGS84 reference ellipsoid. This parameter is required when Use2DSolver is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistAltitude")]
    public double? AssistAltitude { get; init; }

    /// <summary>
    /// Optional parameter that forces 2D solve, which modifies the positioning algorithm to a 2D solution problem. When this parameter is specified, the assistance altitude should have an accuracy of at least 10 meters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Use2DSolver")]
    public bool? Use2DSolver { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GnssMultiFrame? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Captures.ValueEquals(other.Captures)
            && CaptureTimeAccuracy.ValueEquals(other.CaptureTimeAccuracy)
            && AssistPosition.ValueEquals(other.AssistPosition)
            && AssistAltitude.ValueEquals(other.AssistAltitude)
            && Use2DSolver.ValueEquals(other.Use2DSolver)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Captures);
        hash.AddValue(CaptureTimeAccuracy);
        hash.AddValue(AssistPosition);
        hash.AddValue(AssistAltitude);
        hash.AddValue(Use2DSolver);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
