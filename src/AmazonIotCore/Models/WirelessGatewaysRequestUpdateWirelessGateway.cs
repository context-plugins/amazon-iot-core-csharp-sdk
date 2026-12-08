using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record WirelessGatewaysRequestUpdateWirelessGateway
{
    /// <summary>
    /// The new name of the resource. The following special characters aren't accepted: &amp;lt;&amp;gt;^#~$
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A new description of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JoinEuiFilters")]
    public IReadOnlyList<IReadOnlyList<string>>? JoinEuiFilters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetIdFilters")]
    public IReadOnlyList<string>? NetIdFilters { get; init; }

    /// <summary>
    /// The MaxEIRP value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxEirp")]
    public double? MaxEirp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WirelessGatewaysRequestUpdateWirelessGateway? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && JoinEuiFilters.ValueEquals(other.JoinEuiFilters)
            && NetIdFilters.ValueEquals(other.NetIdFilters)
            && MaxEirp.ValueEquals(other.MaxEirp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(JoinEuiFilters);
        hash.AddValue(NetIdFilters);
        hash.AddValue(MaxEirp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
