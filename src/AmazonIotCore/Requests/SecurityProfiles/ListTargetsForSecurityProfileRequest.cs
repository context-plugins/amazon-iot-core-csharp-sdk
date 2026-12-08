namespace AmazonIotCore.Requests.SecurityProfiles;

/// <summary>
/// The inputs of the ListTargetsForSecurityProfile operation.
/// </summary>
public sealed record ListTargetsForSecurityProfileRequest
{
    /// <summary>
    /// The security profile.
    /// </summary>
    public required string SecurityProfileName { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }
}
