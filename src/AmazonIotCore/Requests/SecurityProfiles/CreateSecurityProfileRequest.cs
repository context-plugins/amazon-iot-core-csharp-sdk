using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the CreateSecurityProfile operation.
/// </summary>
public sealed record CreateSecurityProfileRequest
{
    /// <summary>
    /// The name you are giving to the security profile.
    /// </summary>
    public required string SecurityProfileName { get; init; }

    public SecurityProfilesRequest? Body { get; init; }
}
