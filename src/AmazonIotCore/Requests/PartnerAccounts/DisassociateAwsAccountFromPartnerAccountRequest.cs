using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.PartnerAccounts;

/// <summary>
/// The inputs of the DisassociateAwsAccountFromPartnerAccount operation.
/// </summary>
public sealed record DisassociateAwsAccountFromPartnerAccountRequest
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
