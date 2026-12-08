namespace AmazonIotCore.Requests.Cacertificates;

/// <summary>
/// The inputs of the ListCaCertificates operation.
/// </summary>
public sealed record ListCaCertificatesRequest
{
    /// <summary>
    /// The result page size.
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// The marker for the next set of results.
    /// </summary>
    public string? Marker { get; init; }

    /// <summary>
    /// Determines the order of the results.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }

    /// <summary>
    /// The name of the provisioning template.
    /// </summary>
    public string? TemplateName { get; init; }
}
