namespace AmazonIotCore.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the DescribeProvisioningTemplate operation.
/// </summary>
public sealed record DescribeProvisioningTemplateRequest
{
    /// <summary>
    /// The name of the provisioning template.
    /// </summary>
    public required string TemplateName { get; init; }
}
