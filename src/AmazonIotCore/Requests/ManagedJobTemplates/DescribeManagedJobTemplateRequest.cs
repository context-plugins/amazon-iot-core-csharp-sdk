namespace AmazonIotCore.Requests.ManagedJobTemplates;

/// <summary>
/// The inputs of the DescribeManagedJobTemplate operation.
/// </summary>
public sealed record DescribeManagedJobTemplateRequest
{
    /// <summary>
    /// The unique name of a managed job template, which is required.
    /// </summary>
    public required string TemplateName { get; init; }

    /// <summary>
    /// An optional parameter to specify version of a managed template. If not specified, the pre-defined default version is returned.
    /// </summary>
    public string? TemplateVersion { get; init; }
}
