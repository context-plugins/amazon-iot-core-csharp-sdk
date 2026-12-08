using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record GetEventConfigurationByResourceTypesResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceRegistrationState")]
    public DeviceRegistrationStateResourceTypeEventConfiguration? DeviceRegistrationState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Proximity")]
    public ProximityResourceTypeEventConfiguration? Proximity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Join")]
    public JoinResourceTypeEventConfiguration? Join { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionStatus")]
    public ConnectionStatusResourceTypeEventConfiguration? ConnectionStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MessageDeliveryStatus")]
    public MessageDeliveryStatusResourceTypeEventConfiguration? MessageDeliveryStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
