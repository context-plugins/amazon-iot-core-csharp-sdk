namespace AmazonIotCore.Requests.CertificatesOutGoing;

/// <summary>
/// The inputs of the ListOutgoingCertificates operation.
/// </summary>
public sealed record ListOutgoingCertificatesRequest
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
    /// Specifies the order for results. If True, the results are returned in ascending order, based on the creation date.
    /// </summary>
    public bool? IsAscendingOrder { get; init; }
}
