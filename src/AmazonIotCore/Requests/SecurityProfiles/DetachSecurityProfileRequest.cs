namespace AmazonIotCore.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the DetachSecurityProfile operation.
/// </summary>
public sealed record DetachSecurityProfileRequest
{
    /// <summary>
    /// The security profile that is detached.
    /// </summary>
    public required string SecurityProfileName { get; init; }

    /// <summary>
    /// The ARN of the thing group from which the security profile is detached.
    /// </summary>
    public required string SecurityProfileTargetArn { get; init; }
}
