using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record Beaconing
{
    /// <summary>
    /// The data rate for gateways that are sending the beacons.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataRate")]
    public int? DataRate { get; init; }

    /// <summary>
    /// The frequency list for the gateways to send the beacons.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Frequencies")]
    public IReadOnlyList<int>? Frequencies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Beaconing? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataRate.ValueEquals(other.DataRate)
            && Frequencies.ValueEquals(other.Frequencies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataRate);
        hash.AddValue(Frequencies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
