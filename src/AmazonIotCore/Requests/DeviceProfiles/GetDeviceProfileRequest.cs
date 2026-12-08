namespace AmazonIotCore.Requests.DeviceProfiles;

/// <summary>
/// The inputs of the GetDeviceProfile operation.
/// </summary>
public sealed record GetDeviceProfileRequest
{
    /// <summary>
    /// The ID of the resource to get.
    /// </summary>
    public required string Id { get; init; }
}
