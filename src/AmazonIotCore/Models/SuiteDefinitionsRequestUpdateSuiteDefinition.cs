using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record SuiteDefinitionsRequestUpdateSuiteDefinition
{
    [JsonPropertyName("suiteDefinitionConfiguration")]
    public required SuiteDefinitionConfiguration SuiteDefinitionConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
