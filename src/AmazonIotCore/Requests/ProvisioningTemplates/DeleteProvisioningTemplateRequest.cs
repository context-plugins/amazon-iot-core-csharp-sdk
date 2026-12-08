namespace AmazonIotCore.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the DeleteProvisioningTemplate operation.
/// </summary>
public sealed record DeleteProvisioningTemplateRequest
{
    /// <summary>
    /// The name of the fleet provision template to delete.
    /// </summary>
    public required string TemplateName { get; init; }
}
