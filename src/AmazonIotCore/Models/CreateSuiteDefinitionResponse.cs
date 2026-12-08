using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CreateSuiteDefinitionResponse
{
    /// <summary>
    /// The UUID of the test suite created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionId")]
    public string? SuiteDefinitionId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the test suite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionArn")]
    public string? SuiteDefinitionArn { get; init; }

    /// <summary>
    /// The suite definition name of the test suite. This is a required parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionName")]
    public string? SuiteDefinitionName { get; init; }

    /// <summary>
    /// The timestamp of when the test suite was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
