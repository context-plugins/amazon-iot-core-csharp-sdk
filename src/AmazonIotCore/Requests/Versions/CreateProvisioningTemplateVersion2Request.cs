using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Versions;

/// <summary>
/// The inputs of the CreateProvisioningTemplateVersion2 operation.
/// </summary>
public sealed record CreateProvisioningTemplateVersion2Request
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
