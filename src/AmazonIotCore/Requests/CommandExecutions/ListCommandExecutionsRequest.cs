using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.CommandExecutions;

/// <summary>
/// The inputs of the ListCommandExecutions operation.
/// </summary>
public sealed record ListCommandExecutionsRequest
{
    /// <summary>
    /// The maximum number of results to return in this operation.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    public CommandExecutionsRequest? Body { get; init; }
}
