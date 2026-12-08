namespace AmazonIotCore.Requests.Policies;

/// <summary>
/// The inputs of the ListPolicies operation.
/// </summary>
public sealed record ListPoliciesRequest
{
    /// <summary>
    /// The marker for the next set of results.
    /// </summary>
    public string? Marker { get; init; }

    /// <summary>
    /// The result page size.
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// Specifies the order for results. If true, the results are returned in ascending creation order.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }
}
