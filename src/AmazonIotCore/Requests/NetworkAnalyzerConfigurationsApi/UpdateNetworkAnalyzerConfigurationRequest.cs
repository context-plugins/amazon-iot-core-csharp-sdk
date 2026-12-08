using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.NetworkAnalyzerConfigurationsApi;

/// <summary>
/// The inputs of the UpdateNetworkAnalyzerConfiguration operation.
/// </summary>
public sealed record UpdateNetworkAnalyzerConfigurationRequest
{
    public required string ConfigurationName { get; init; }

    public NetworkAnalyzerConfigurationsRequestUpdateNetworkAnalyzerConfiguration? Body { get; init; }
}
