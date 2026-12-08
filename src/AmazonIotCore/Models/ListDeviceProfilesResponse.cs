using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ListDeviceProfilesResponse
{
    /// <summary>
    /// The token to use to get the next set of results, or null if there are no additional results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The list of device profiles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceProfileList")]
    public IReadOnlyList<DeviceProfile>? DeviceProfileList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDeviceProfilesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && DeviceProfileList.ValueEquals(other.DeviceProfileList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(DeviceProfileList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
