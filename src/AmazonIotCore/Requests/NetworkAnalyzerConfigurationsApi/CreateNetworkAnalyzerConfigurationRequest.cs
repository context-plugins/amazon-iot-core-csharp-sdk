using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.NetworkAnalyzerConfigurationsApi;

/// <summary>
/// The inputs of the CreateNetworkAnalyzerConfiguration operation.
/// </summary>
public sealed record CreateNetworkAnalyzerConfigurationRequest
{
    public NetworkAnalyzerConfigurationsRequest? Body { get; init; }
}
