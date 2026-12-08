namespace AmazonIotCore.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResourceAwsIoTTagsApi operation.
/// </summary>
public sealed record ListTagsForResourceAwsIoTTagsApiRequest
{
    /// <summary>
    /// The resource ARN of the IoT Device Advisor resource. This can be SuiteDefinition ARN or SuiteRun ARN.
    /// </summary>
    public required string ResourceArn { get; init; }
}
