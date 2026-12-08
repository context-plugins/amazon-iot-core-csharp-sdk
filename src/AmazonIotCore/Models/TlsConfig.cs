using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record TlsConfig
{
    /// <summary>
    /// The security policy for a domain configuration. For more information, see Security policies in the Amazon Web Services IoT Core developer guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityPolicy")]
    public string? SecurityPolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
