using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record UpdateDomainConfigurationResponse
{
    /// <summary>
    /// The name of the domain configuration that was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainConfigurationName")]
    public string? DomainConfigurationName { get; init; }

    /// <summary>
    /// The ARN of the domain configuration that was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainConfigurationArn")]
    public string? DomainConfigurationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
