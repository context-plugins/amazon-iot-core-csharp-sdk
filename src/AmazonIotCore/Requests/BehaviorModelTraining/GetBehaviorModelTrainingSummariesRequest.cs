namespace AmazonIotCore.Requests.BehaviorModelTraining;

/// <summary>
/// The inputs of the GetBehaviorModelTrainingSummaries operation.
/// </summary>
public sealed record GetBehaviorModelTrainingSummariesRequest
{
    /// <summary>
    /// The name of the security profile.
    /// </summary>
    public string? SecurityProfileName { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time. The default is 10.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
