using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the CreateProvisioningTemplate operation.
/// </summary>
public sealed record CreateProvisioningTemplateRequest
{
    public ProvisioningTemplatesRequest? Body { get; init; }
}
