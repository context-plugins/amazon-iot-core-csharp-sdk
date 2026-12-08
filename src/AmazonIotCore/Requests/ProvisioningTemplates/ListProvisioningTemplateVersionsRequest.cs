namespace AmazonIotCore.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the ListProvisioningTemplateVersions operation.
/// </summary>
public sealed record ListProvisioningTemplateVersionsRequest
{
    /// <summary>
    /// The name of the provisioning template.
    /// </summary>
    public required string TemplateName { get; init; }

    /// <summary>
    /// The maximum number of results to return at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
