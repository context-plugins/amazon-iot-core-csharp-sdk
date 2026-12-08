using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the CreateProvisioningTemplateVersion operation.
/// </summary>
public sealed record CreateProvisioningTemplateVersionRequest
{
    /// <summary>
    /// The name of the provisioning template.
    /// </summary>
    public required string TemplateName { get; init; }

    /// <summary>
    /// Sets a fleet provision template version as the default version.
    /// </summary>
    public bool? SetAsDefault { get; init; }

    public ProvisioningTemplatesVersionsRequest? Body { get; init; }
}
