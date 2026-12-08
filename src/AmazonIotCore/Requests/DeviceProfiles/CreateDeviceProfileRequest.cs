using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.DeviceProfiles;

/// <summary>
/// The inputs of the CreateDeviceProfile operation.
/// </summary>
public sealed record CreateDeviceProfileRequest
{
    public DeviceProfilesRequest? Body { get; init; }
}
