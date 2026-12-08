namespace AmazonIotCore.Requests.ProvisioningTemplates;

/// <summary>
/// The inputs of the CreateProvisioningClaim operation.
/// </summary>
public sealed record CreateProvisioningClaimRequest
{
    /// <summary>
    /// The name of the provisioning template to use.
    /// </summary>
    public required string TemplateName { get; init; }
}
