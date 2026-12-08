using AmazonIotCore.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.PartnerAccounts;

/// <summary>
/// The inputs of the UpdatePartnerAccount operation.
/// </summary>
public sealed record UpdatePartnerAccountRequest
{
    /// <summary>
    /// The ID of the partner account to update.
    /// </summary>
    public required string PartnerAccountId { get; init; }

    /// <summary>
    /// The partner type.
    /// </summary>
    public required PartnerType PartnerType { get; init; }

    public PartnerAccountsRequestUpdatePartnerAccount? Body { get; init; }
}
