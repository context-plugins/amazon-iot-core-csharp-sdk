using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ProvisioningTemplatesRequest
{
    /// <summary>
    /// The name of the provisioning template.
    /// </summary>
    [JsonPropertyName("templateName")]
    public required string TemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the provisioning template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The JSON formatted contents of the provisioning template.
    /// </summary>
    [JsonPropertyName("templateBody")]
    public required string TemplateBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True to enable the provisioning template, otherwise false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The role ARN for the role associated with the provisioning template. This IoT role grants permission to provision a device.
    /// </summary>
    [JsonPropertyName("provisioningRoleArn")]
    public required string ProvisioningRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preProvisioningHook")]
    public ProvisioningHook? PreProvisioningHook { get; init; }

    /// <summary>
    /// Metadata which can be used to manage the provisioning template. For URI Request parameters use format: ...key1=value1&amp;key2=value2... For the CLI command-line parameter use format: &amp;&amp;tags "key1=value1&amp;key2=value2..." For the cli-input-json file use format: "tags": "key1=value1&amp;key2=value2..."
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The type you define in a provisioning template. You can create a template with only one type. You can't change the template type after its creation. The default value is FLEET_PROVISIONING. For more information about provisioning template, see: Provisioning template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeAwsIoTProvisioningTemplatesApi? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProvisioningTemplatesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TemplateName.ValueEquals(other.TemplateName)
            && Description.ValueEquals(other.Description)
            && TemplateBody.ValueEquals(other.TemplateBody)
            && Enabled.ValueEquals(other.Enabled)
            && ProvisioningRoleArn.ValueEquals(other.ProvisioningRoleArn)
            && PreProvisioningHook.ValueEquals(other.PreProvisioningHook)
            && Tags.ValueEquals(other.Tags)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TemplateName);
        hash.AddValue(Description);
        hash.AddValue(TemplateBody);
        hash.AddValue(Enabled);
        hash.AddValue(ProvisioningRoleArn);
        hash.AddValue(PreProvisioningHook);
        hash.AddValue(Tags);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
