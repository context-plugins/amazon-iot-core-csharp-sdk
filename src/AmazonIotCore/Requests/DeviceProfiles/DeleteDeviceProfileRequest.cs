namespace AmazonIotCore.Requests.DeviceProfiles;

/// <summary>
/// The inputs of the DeleteDeviceProfile operation.
/// </summary>
public sealed record DeleteDeviceProfileRequest
{
    /// <summary>
    /// The ID of the resource to delete.
    /// </summary>
    public required string Id { get; init; }
}
