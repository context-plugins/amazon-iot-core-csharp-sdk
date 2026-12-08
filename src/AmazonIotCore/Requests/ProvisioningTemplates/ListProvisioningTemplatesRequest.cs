namespace AmazonIotCore.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the ListProvisioningTemplates operation.
/// </summary>
public sealed record ListProvisioningTemplatesRequest
{
    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
