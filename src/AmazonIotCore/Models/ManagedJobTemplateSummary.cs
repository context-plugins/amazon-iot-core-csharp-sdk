using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ManagedJobTemplateSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for a managed template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("templateArn")]
    public string? TemplateArn { get; init; }

    /// <summary>
    /// The unique Name for a managed template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("templateName")]
    public string? TemplateName { get; init; }

    /// <summary>
    /// The description for a managed template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of environments that are supported with the managed job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environments")]
    public IReadOnlyList<string>? Environments { get; init; }

    /// <summary>
    /// The version for a managed template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("templateVersion")]
    public string? TemplateVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ManagedJobTemplateSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TemplateArn.ValueEquals(other.TemplateArn)
            && TemplateName.ValueEquals(other.TemplateName)
            && Description.ValueEquals(other.Description)
            && Environments.ValueEquals(other.Environments)
            && TemplateVersion.ValueEquals(other.TemplateVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TemplateArn);
        hash.AddValue(TemplateName);
        hash.AddValue(Description);
        hash.AddValue(Environments);
        hash.AddValue(TemplateVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
