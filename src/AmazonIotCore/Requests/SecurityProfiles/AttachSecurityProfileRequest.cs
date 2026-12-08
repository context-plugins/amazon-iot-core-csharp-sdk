namespace AmazonIotCore.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the AttachSecurityProfile operation.
/// </summary>
public sealed record AttachSecurityProfileRequest
{
    /// <summary>
    /// The security profile that is attached.
    /// </summary>
    public required string SecurityProfileName { get; init; }

    /// <summary>
    /// The ARN of the target (thing group) to which the security profile is attached.
    /// </summary>
    public required string SecurityProfileTargetArn { get; init; }
}
