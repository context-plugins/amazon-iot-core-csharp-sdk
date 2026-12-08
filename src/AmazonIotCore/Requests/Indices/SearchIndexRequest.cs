using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Indices;

/// <summary>
/// The inputs of the SearchIndex operation.
/// </summary>
public sealed record SearchIndexRequest
{
    public IndicesSearchRequest? Body { get; init; }
}
