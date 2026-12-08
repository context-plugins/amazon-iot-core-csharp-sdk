using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record HttpUrlDestinationConfiguration
{
    /// <summary>
    /// The URL IoT uses to confirm ownership of or access to the topic rule destination URL.
    /// </summary>
    [JsonPropertyName("confirmationUrl")]
    public required string ConfirmationUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
