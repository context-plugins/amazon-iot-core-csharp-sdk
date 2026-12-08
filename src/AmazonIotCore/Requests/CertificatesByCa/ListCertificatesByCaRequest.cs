namespace AmazonIotCore.Requests.CertificatesByCa;

/// <summary>
/// The inputs of the ListCertificatesByCa operation.
/// </summary>
public sealed record ListCertificatesByCaRequest
{
    /// <summary>
    /// The ID of the CA certificate. This operation will list all registered device certificate that were signed by this CA certificate.
    /// </summary>
    public required string CaCertificateId { get; init; }

    /// <summary>
    /// The result page size.
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// The marker for the next set of results.
    /// </summary>
    public string? Marker { get; init; }

    /// <summary>
    /// Specifies the order for results. If True, the results are returned in ascending order, based on the creation date.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }
}
