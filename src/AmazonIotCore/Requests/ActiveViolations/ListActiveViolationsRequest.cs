using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.ActiveViolations;

/// <summary>
/// The inputs of the ListActiveViolations operation.
/// </summary>
public sealed record ListActiveViolationsRequest
{
    /// <summary>
    /// The name of the thing whose active violations are listed.
    /// </summary>
    public string? ThingName { get; init; }

    /// <summary>
    /// The name of the Device Defender security profile for which violations are listed.
    /// </summary>
    public string? SecurityProfileName { get; init; }

    /// <summary>
    /// The criteria for a behavior.
    /// </summary>
    public BehaviorCriteriaType? BehaviorCriteriaType { get; init; }

    /// <summary>
    /// A list of all suppressed alerts.
    /// </summary>
    public bool? ListSuppressedAlerts { get; init; }

    /// <summary>
    /// The verification state of the violation (detect alarm).
    /// </summary>
    public VerificationStateListActiveViolations? VerificationState { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }
}
