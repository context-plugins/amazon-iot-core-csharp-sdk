using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.TestAuthorization;

/// <summary>
/// The inputs of the TestAuthorizationInvoke operation.
/// </summary>
public sealed record TestAuthorizationOperationRequest
{
    /// <summary>
    /// The MQTT client ID.
    /// </summary>
    public string? ClientId { get; init; }

    public TestAuthorizationRequest? Body { get; init; }
}
