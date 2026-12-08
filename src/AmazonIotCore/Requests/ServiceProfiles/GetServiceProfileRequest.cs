namespace AmazonIotCore.Requests.ServiceProfiles;

/// <summary>
/// The inputs of the GetServiceProfile operation.
/// </summary>
public sealed record GetServiceProfileRequest
{
    /// <summary>
    /// The ID of the resource to get.
    /// </summary>
    public required string Id { get; init; }
}
