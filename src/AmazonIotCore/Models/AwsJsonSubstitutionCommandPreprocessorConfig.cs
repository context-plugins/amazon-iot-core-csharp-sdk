using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record AwsJsonSubstitutionCommandPreprocessorConfig
{
    /// <summary>
    /// Converts the command preprocessor result to the format defined by this parameter, before sending it to the device.
    /// </summary>
    [JsonPropertyName("outputFormat")]
    public required OutputFormat OutputFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
