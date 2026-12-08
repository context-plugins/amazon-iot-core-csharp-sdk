using System.Collections.Generic;

namespace AmazonIotCore.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of the resource to remove tags from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// A list of the keys of the tags to remove from the resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
