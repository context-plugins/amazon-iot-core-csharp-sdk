namespace AmazonIotCore.Requests.ServiceProfiles;

/// <summary>
/// The inputs of the DeleteServiceProfile operation.
/// </summary>
public sealed record DeleteServiceProfileRequest
{
    /// <summary>
    /// The ID of the resource to delete.
    /// </summary>
    public required string Id { get; init; }
}
