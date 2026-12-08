namespace AmazonIotCore.Requests.ManagedJobTemplates;

/// <summary>
/// The inputs of the ListManagedJobTemplates operation.
/// </summary>
public sealed record ListManagedJobTemplatesRequest
{
    /// <summary>
    /// An optional parameter for template name. If specified, only the versions of the managed job templates that have the specified template name will be returned.
    /// </summary>
    public string? TemplateName { get; init; }

    /// <summary>
    /// Maximum number of entries that can be returned.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
