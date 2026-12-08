namespace AmazonIotCore.Requests.PolicyPrincipals;

/// <summary>
/// The inputs of the ListPolicyPrincipals operation.
/// </summary>
public sealed record ListPolicyPrincipalsRequest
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

    /// <summary>
    /// The policy name.
    /// </summary>
    public required string XAmznIotPolicy { get; init; }
}
