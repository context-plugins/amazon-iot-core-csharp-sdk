using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.DomainConfigurations;

/// <summary>
/// The inputs of the ListDomainConfigurations operation.
/// </summary>
public sealed record ListDomainConfigurationsRequest
{
    /// <summary>
    /// The marker for the next set of results.
    /// </summary>
    public string? Marker { get; init; }

    /// <summary>
    /// The result page size.
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// The type of service delivered by the endpoint.
    /// </summary>
    public ServiceTypeListDomainConfigurations? ServiceType { get; init; }
}
