using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Tags;

/// <summary>
/// The inputs of the TagResourceAwsIoTTagsApi operation.
/// </summary>
public sealed record TagResourceAwsIoTTagsApiRequest
{
    /// <summary>
    /// The resource ARN of an IoT Device Advisor resource. This can be SuiteDefinition ARN or SuiteRun ARN.
    /// </summary>
    public required string ResourceArn { get; init; }

    public TagsRequestTagResource? Body { get; init; }
}
