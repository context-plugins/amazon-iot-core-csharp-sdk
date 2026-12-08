using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DescribeManagedJobTemplateResponse
{
    /// <summary>
    /// The unique name of a managed template, such as AWS-Reboot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("templateName")]
    public string? TemplateName { get; init; }

    /// <summary>
    /// The unique Amazon Resource Name (ARN) of the managed template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("templateArn")]
    public string? TemplateArn { get; init; }

    /// <summary>
    /// The unique description of a managed template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The version for a managed template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("templateVersion")]
    public string? TemplateVersion { get; init; }

    /// <summary>
    /// A list of environments that are supported with the managed job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environments")]
    public IReadOnlyList<string>? Environments { get; init; }

    /// <summary>
    /// A map of key-value pairs that you can use as guidance to specify the inputs for creating a job from a managed template. documentParameters can only be used when creating jobs from Amazon Web Services managed templates. This parameter can't be used with custom job templates or to create jobs from them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentParameters")]
    public IReadOnlyList<DocumentParameter>? DocumentParameters { get; init; }

    /// <summary>
    /// The document schema for a managed job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("document")]
    public string? Document { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeManagedJobTemplateResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TemplateName.ValueEquals(other.TemplateName)
            && TemplateArn.ValueEquals(other.TemplateArn)
            && Description.ValueEquals(other.Description)
            && TemplateVersion.ValueEquals(other.TemplateVersion)
            && Environments.ValueEquals(other.Environments)
            && DocumentParameters.ValueEquals(other.DocumentParameters)
            && Document.ValueEquals(other.Document)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TemplateName);
        hash.AddValue(TemplateArn);
        hash.AddValue(Description);
        hash.AddValue(TemplateVersion);
        hash.AddValue(Environments);
        hash.AddValue(DocumentParameters);
        hash.AddValue(Document);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
