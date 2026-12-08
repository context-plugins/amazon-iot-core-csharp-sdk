using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record SemtechGnssConfiguration
{
    /// <summary>
    /// The status indicating whether the solver is enabled.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAwsIoTPositionConfigurationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether forward error correction is enabled.
    /// </summary>
    [JsonPropertyName("Fec")]
    public required Fec Fec
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
