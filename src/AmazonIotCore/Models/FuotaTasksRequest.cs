using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record FuotaTasksRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoRaWAN")]
    public LoRaWanFuotaTask? LoRaWan { get; init; }

    [JsonPropertyName("FirmwareUpdateImage")]
    public required string FirmwareUpdateImage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("FirmwareUpdateRole")]
    public required string FirmwareUpdateRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<ApiIotwirelessTag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedundancyPercent")]
    public int? RedundancyPercent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FragmentSizeBytes")]
    public int? FragmentSizeBytes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FragmentIntervalMS")]
    public int? FragmentIntervalMs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Descriptor")]
    public string? Descriptor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FuotaTasksRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && LoRaWan.ValueEquals(other.LoRaWan)
            && FirmwareUpdateImage.ValueEquals(other.FirmwareUpdateImage)
            && FirmwareUpdateRole.ValueEquals(other.FirmwareUpdateRole)
            && Tags.ValueEquals(other.Tags)
            && RedundancyPercent.ValueEquals(other.RedundancyPercent)
            && FragmentSizeBytes.ValueEquals(other.FragmentSizeBytes)
            && FragmentIntervalMs.ValueEquals(other.FragmentIntervalMs)
            && Descriptor.ValueEquals(other.Descriptor)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(LoRaWan);
        hash.AddValue(FirmwareUpdateImage);
        hash.AddValue(FirmwareUpdateRole);
        hash.AddValue(Tags);
        hash.AddValue(RedundancyPercent);
        hash.AddValue(FragmentSizeBytes);
        hash.AddValue(FragmentIntervalMs);
        hash.AddValue(Descriptor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
