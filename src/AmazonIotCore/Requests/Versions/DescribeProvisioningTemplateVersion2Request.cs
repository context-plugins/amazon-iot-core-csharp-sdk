namespace AmazonIotCore.Requests.Versions;

/// <summary>
/// The inputs of the DescribeProvisioningTemplateVersion2 operation.
/// </summary>
public sealed record DescribeProvisioningTemplateVersion2Request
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
