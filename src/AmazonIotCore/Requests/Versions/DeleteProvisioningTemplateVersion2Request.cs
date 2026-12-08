namespace AmazonIotCore.Requests.Versions;

/// <summary>
/// The inputs of the DeleteProvisioningTemplateVersion2 operation.
/// </summary>
public sealed record DeleteProvisioningTemplateVersion2Request
{
    /// <summary>
    /// The name of the provisioning template version to delete.
    /// </summary>
    public required string TemplateName { get; init; }

    /// <summary>
    /// The provisioning template version ID to delete.
    /// </summary>
    public required int VersionId { get; init; }
}
