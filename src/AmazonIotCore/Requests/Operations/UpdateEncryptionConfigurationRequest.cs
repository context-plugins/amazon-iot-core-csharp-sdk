using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the UpdateEncryptionConfiguration operation.
/// </summary>
public sealed record UpdateEncryptionConfigurationRequest
{
    public EncryptionConfigurationRequest? Body { get; init; }
}
