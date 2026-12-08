using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record WirelessDevicesRequest
{
    /// <summary>
    /// The wireless device type.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeSidewalk Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the new resource. The following special characters aren't accepted: &amp;lt;&amp;gt;^#~$
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the new resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The name of the destination to assign to the new wireless device.
    /// </summary>
    [JsonPropertyName("DestinationName")]
    public required string DestinationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Each resource must have a unique client request token. The client token is used to implement idempotency. It ensures that the request completes no more than one time. If you retry a request with the same token and the same parameters, the request will complete successfully. However, if you try to create a new resource using the same token but different parameters, an HTTP 409 conflict occurs. If you omit this value, AWS SDKs will automatically generate a unique client request. For more information about idempotency, see Ensuring idempotency in Amazon EC2 API requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoRaWAN")]
    public LoRaWanDevice? LoRaWan { get; init; }

    /// <summary>
    /// The tags to attach to the new wireless device. Tags are metadata that you can use to manage a resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<ApiIotwirelessTag>? Tags { get; init; }

    /// <summary>
    /// The integration status of the Device Location feature for LoRaWAN and Sidewalk devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Positioning")]
    public PositioningEnabled? Positioning { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sidewalk")]
    public SidewalkCreateWirelessDevice? Sidewalk { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WirelessDevicesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && DestinationName.ValueEquals(other.DestinationName)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && LoRaWan.ValueEquals(other.LoRaWan)
            && Tags.ValueEquals(other.Tags)
            && Positioning.ValueEquals(other.Positioning)
            && Sidewalk.ValueEquals(other.Sidewalk)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(DestinationName);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(LoRaWan);
        hash.AddValue(Tags);
        hash.AddValue(Positioning);
        hash.AddValue(Sidewalk);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
