using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResourceAwsIoTTagsApiPost operation.
/// </summary>
public sealed record ListTagsForResourceAwsIoTTagsApiPostRequest
{
    public required XAmzTargetAwsIoTTagsApi XAmzTarget { get; init; }
}
