using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ProvisioningTemplatesVersionsRequest
{
    /// <summary>
    /// The JSON formatted contents of the provisioning template.
    /// </summary>
    [JsonPropertyName("templateBody")]
    public required string TemplateBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
