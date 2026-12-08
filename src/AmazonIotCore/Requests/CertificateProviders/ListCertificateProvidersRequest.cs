namespace AmazonIotCore.Requests.CertificateProviders;

/// <summary>
/// The inputs of the ListCertificateProviders operation.
/// </summary>
public sealed record ListCertificateProvidersRequest
{
    /// <summary>
    /// The token for the next set of results, or null if there are no more results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Returns the list of certificate providers in ascending alphabetical order.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }
}
