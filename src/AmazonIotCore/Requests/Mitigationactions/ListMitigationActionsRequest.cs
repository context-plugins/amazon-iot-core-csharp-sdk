using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Mitigationactions;

/// <summary>
/// The inputs of the ListMitigationActions operation.
/// </summary>
public sealed record ListMitigationActionsRequest
{
    /// <summary>
    /// Specify a value to limit the result to mitigation actions with a specific action type.
    /// </summary>
    public ActionTypeListMitigationActions? ActionType { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time. The default is 25.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
