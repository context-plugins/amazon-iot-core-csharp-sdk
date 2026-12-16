using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ReplaceDefaultPolicyVersionParams
{
    /// <summary>
    /// The name of the template to be applied. The only supported value is BLANK_POLICY.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("templateName")]
    public string TemplateName { get; private init; } = "BLANK_POLICY";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
