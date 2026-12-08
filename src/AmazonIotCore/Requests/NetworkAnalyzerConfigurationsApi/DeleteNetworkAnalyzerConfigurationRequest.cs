namespace AmazonIotCore.Requests.NetworkAnalyzerConfigurationsApi;

/// <summary>
/// The inputs of the DeleteNetworkAnalyzerConfiguration operation.
/// </summary>
public sealed record DeleteNetworkAnalyzerConfigurationRequest
{
    public required string ConfigurationName { get; init; }
}
