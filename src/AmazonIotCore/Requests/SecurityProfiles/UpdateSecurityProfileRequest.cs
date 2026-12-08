using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the UpdateSecurityProfile operation.
/// </summary>
public sealed record UpdateSecurityProfileRequest
{
    /// <summary>
    /// The name of the security profile you want to update.
    /// </summary>
    public required string SecurityProfileName { get; init; }

    /// <summary>
    /// The expected version of the security profile. A new version is generated whenever the security profile is updated. If you specify a value that is different from the actual version, a VersionConflictException is thrown.
    /// </summary>
    public int? ExpectedVersion { get; init; }

    public SecurityProfilesRequestUpdateSecurityProfile? Body { get; init; }
}
