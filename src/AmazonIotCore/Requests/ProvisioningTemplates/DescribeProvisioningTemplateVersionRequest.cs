namespace AmazonIotCore.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the DescribeProvisioningTemplateVersion operation.
/// </summary>
public sealed record DescribeProvisioningTemplateVersionRequest
{
    /// <summary>
    /// The template name.
    /// </summary>
    public required string TemplateName { get; init; }

    /// <summary>
    /// The provisioning template version ID.
    /// </summary>
    public required int VersionId { get; init; }
}
