using System.Collections.Generic;

namespace AmazonIotCore.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource1 operation.
/// </summary>
public sealed record UntagResource1Request
{
    /// <summary>
    /// The resource ARN of an IoT Device Advisor resource. This can be SuiteDefinition ARN or SuiteRun ARN.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// List of tag keys to remove from the IoT Device Advisor resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
