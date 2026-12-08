namespace AmazonIotCore.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the DeleteProvisioningTemplateVersion operation.
/// </summary>
public sealed record DeleteProvisioningTemplateVersionRequest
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
