using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Principals;

/// <summary>
/// The inputs of the ListPrincipalThingsV2 operation.
/// </summary>
public sealed record ListPrincipalThingsV2Request
{
    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in this operation.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The type of the relation you want to filter in the response. If no value is provided in this field, the response will list all things, including both the EXCLUSIVE_THING and NON_EXCLUSIVE_THING attachment types. EXCLUSIVE_THING - Attaches the specified principal to the specified thing, exclusively. The thing will be the only thing that’s attached to the principal. NON_EXCLUSIVE_THING - Attaches the specified principal to the specified thing. Multiple things can be attached to the principal.
    /// </summary>
    public ThingPrincipalTypeVariantDzwner? ThingPrincipalType { get; init; }

    /// <summary>
    /// The principal. A principal can be an X.509 certificate or an Amazon Cognito ID.
    /// </summary>
    public required string XAmznPrincipal { get; init; }
}
