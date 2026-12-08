using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ServiceProfiles;

/// <summary>
/// The inputs of the CreateServiceProfile operation.
/// </summary>
public sealed record CreateServiceProfileRequest
{
    public ServiceProfilesRequest? Body { get; init; }
}
