namespace AmazonIotCore.Requests.RoleAliases;

/// <summary>
/// The inputs of the ListRoleAliases operation.
/// </summary>
public sealed record ListRoleAliasesRequest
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
    /// Return the list of role aliases in ascending alphabetical order.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }
}
