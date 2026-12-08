using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record TimestreamAction
{
    /// <summary>
    /// The ARN of the role that grants permission to write to the Amazon Timestream database table.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of an Amazon Timestream database.
    /// </summary>
    [JsonPropertyName("databaseName")]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the database table into which to write the measure records.
    /// </summary>
    [JsonPropertyName("tableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Metadata attributes of the time series that are written in each measure record.
    /// </summary>
    [JsonPropertyName("dimensions")]
    public required IReadOnlyList<TimestreamDimension> Dimensions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public TimestreamTimestamp? Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TimestreamAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RoleArn.ValueEquals(other.RoleArn)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && TableName.ValueEquals(other.TableName)
            && Dimensions.ValueEquals(other.Dimensions)
            && Timestamp.ValueEquals(other.Timestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RoleArn);
        hash.AddValue(DatabaseName);
        hash.AddValue(TableName);
        hash.AddValue(Dimensions);
        hash.AddValue(Timestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
