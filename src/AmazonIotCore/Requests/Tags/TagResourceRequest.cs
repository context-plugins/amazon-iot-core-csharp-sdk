using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    public TagsRequest? Body { get; init; }
}
