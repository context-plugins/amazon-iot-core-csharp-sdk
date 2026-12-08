using AmazonIotCore.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.EventConfigurations;

/// <summary>
/// The inputs of the UpdateResourceEventConfiguration operation.
/// </summary>
public sealed record UpdateResourceEventConfigurationRequest
{
    /// <summary>
    /// Resource identifier to opt in for event messaging.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// Identifier type of the particular resource identifier for event configuration.
    /// </summary>
    public required IdentifierType IdentifierType { get; init; }

    /// <summary>
    /// Partner type of the resource if the identifier type is PartnerAccountId
    /// </summary>
    public PartnerType? PartnerType { get; init; }

    public GetResourceEventConfigurationResponse? Body { get; init; }
}
