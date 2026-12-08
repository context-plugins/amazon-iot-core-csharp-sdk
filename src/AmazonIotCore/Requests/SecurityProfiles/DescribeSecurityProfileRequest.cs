namespace AmazonIotCore.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the DescribeSecurityProfile operation.
/// </summary>
public sealed record DescribeSecurityProfileRequest
{
    /// <summary>
    /// The name of the security profile whose information you want to get.
    /// </summary>
    public required string SecurityProfileName { get; init; }
}
