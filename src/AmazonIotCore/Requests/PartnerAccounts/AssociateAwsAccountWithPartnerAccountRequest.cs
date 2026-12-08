using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.PartnerAccounts;

/// <summary>
/// The inputs of the AssociateAwsAccountWithPartnerAccount operation.
/// </summary>
public sealed record AssociateAwsAccountWithPartnerAccountRequest
{
    public PartnerAccountsRequest? Body { get; init; }
}
