using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record IndicesStatisticsRequest
{
    /// <summary>
    /// The name of the index to search. The default value is AWS_Things.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("indexName")]
    public string? IndexName { get; init; }

    /// <summary>
    /// The query used to search. You can specify "*" for the query string to get the count of all indexed things in your Amazon Web Services account.
    /// </summary>
    [JsonPropertyName("queryString")]
    public required string QueryString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The aggregation field name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregationField")]
    public string? AggregationField { get; init; }

    /// <summary>
    /// The version of the query used to search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryVersion")]
    public string? QueryVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
