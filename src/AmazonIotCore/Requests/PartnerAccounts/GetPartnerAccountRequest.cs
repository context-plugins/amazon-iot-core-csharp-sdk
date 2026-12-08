using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.PartnerAccounts;

/// <summary>
/// The inputs of the GetPartnerAccount operation.
/// </summary>
public sealed record GetPartnerAccountRequest
{
    /// <summary>
    /// The partner account ID to disassociate from the AWS account.
    /// </summary>
    public required string PartnerAccountId { get; init; }

    /// <summary>
    /// The partner type.
    /// </summary>
    public required PartnerType PartnerType { get; init; }
}
