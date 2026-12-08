using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record PropagatingAttribute
{
    /// <summary>
    /// The key of the user property key-value pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userPropertyKey")]
    public string? UserPropertyKey { get; init; }

    /// <summary>
    /// The user-defined thing attribute that is propagating for MQTT 5 message enrichment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingAttribute")]
    public string? ThingAttribute { get; init; }

    /// <summary>
    /// The attribute associated with the connection between a device and Amazon Web Services IoT Core.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionAttribute")]
    public string? ConnectionAttribute { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
