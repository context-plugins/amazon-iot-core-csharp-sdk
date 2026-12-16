using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record UpdateDeviceCertificateParams
{
    /// <summary>
    /// The action that you want to apply to the device certificate. The only supported value is DEACTIVATE.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("action")]
    public string Action { get; private init; } = "DEACTIVATE";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
