using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.EventConfigurations;

/// <summary>
/// The inputs of the UpdateEventConfigurations operation.
/// </summary>
public sealed record UpdateEventConfigurationsRequest
{
    public EventConfigurationsRequest? Body { get; init; }
}
