using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record AuthorizerConfig
{
    /// <summary>
    /// The name of the authorization service for a domain configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultAuthorizerName")]
    public string? DefaultAuthorizerName { get; init; }

    /// <summary>
    /// A Boolean that specifies whether the domain configuration's authorization service can be overridden.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowAuthorizerOverride")]
    public bool? AllowAuthorizerOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
