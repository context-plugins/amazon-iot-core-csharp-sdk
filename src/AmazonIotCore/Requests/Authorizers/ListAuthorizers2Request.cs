using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Authorizers;

/// <summary>
/// The inputs of the ListAuthorizers2 operation.
/// </summary>
public sealed record ListAuthorizers2Request
{
    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// A marker used to get the next set of results.
    /// </summary>
    public string? Marker { get; init; }

    /// <summary>
    /// Return the list of authorizers in ascending alphabetical order.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }

    /// <summary>
    /// The status of the list authorizers request.
    /// </summary>
    public StatusListAuthorizers? Status { get; init; }
}
