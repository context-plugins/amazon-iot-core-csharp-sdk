using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the UpdateProvisioningTemplate operation.
/// </summary>
public sealed record UpdateProvisioningTemplateRequest
{
    /// <summary>
    /// The name of the provisioning template.
    /// </summary>
    public required string TemplateName { get; init; }

    public ProvisioningTemplatesRequestUpdateProvisioningTemplate? Body { get; init; }
}
