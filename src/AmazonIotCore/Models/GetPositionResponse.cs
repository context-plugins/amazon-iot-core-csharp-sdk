using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record GetPositionResponse
{
    /// <summary>
    /// The position information of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Position")]
    public IReadOnlyList<double>? Position { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Accuracy")]
    public Accuracy? Accuracy { get; init; }

    /// <summary>
    /// The type of solver used to identify the position of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SolverType")]
    public SolverType? SolverType { get; init; }

    /// <summary>
    /// The vendor of the positioning solver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SolverProvider")]
    public SolverProvider? SolverProvider { get; init; }

    /// <summary>
    /// The version of the positioning solver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SolverVersion")]
    public string? SolverVersion { get; init; }

    /// <summary>
    /// The timestamp at which the device's position was determined.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public string? Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetPositionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Position.ValueEquals(other.Position)
            && Accuracy.ValueEquals(other.Accuracy)
            && SolverType.ValueEquals(other.SolverType)
            && SolverProvider.ValueEquals(other.SolverProvider)
            && SolverVersion.ValueEquals(other.SolverVersion)
            && Timestamp.ValueEquals(other.Timestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Position);
        hash.AddValue(Accuracy);
        hash.AddValue(SolverType);
        hash.AddValue(SolverProvider);
        hash.AddValue(SolverVersion);
        hash.AddValue(Timestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
