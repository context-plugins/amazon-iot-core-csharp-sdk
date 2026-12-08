using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CommandParameterValueNumberRange
{
    /// <summary>
    /// The minimum value of a numerical range of a command parameter value.
    /// </summary>
    [JsonPropertyName("min")]
    public required string Min
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum value of a numerical range of a command parameter value.
    /// </summary>
    [JsonPropertyName("max")]
    public required string Max
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
