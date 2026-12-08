namespace AmazonIotCore.Requests.NetworkAnalyzerConfigurationsApi;

/// <summary>
/// The inputs of the GetNetworkAnalyzerConfiguration operation.
/// </summary>
public sealed record GetNetworkAnalyzerConfigurationRequest
{
    public required string ConfigurationName { get; init; }
}
