using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record InfluxDbAction
{
    /// <summary>
    /// The ARN of the InfluxDB topic rule destination that identifies the InfluxDB instance to write to.
    /// </summary>
    [JsonPropertyName("destinationArn")]
    public required string DestinationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the role that grants permission to retrieve the InfluxDB API token from Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the InfluxDB database to write to. In InfluxDB 2, this is the name of the bucket.
    /// </summary>
    [JsonPropertyName("databaseName")]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the table to write the data point to. This is the measurement name of the InfluxDB line protocol record. Accepts substitution templates.
    /// </summary>
    [JsonPropertyName("tableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the InfluxDB organization that owns the database. A write to an InfluxDB 2 instance fails if this value isn't set. This value isn't used when the destination is an InfluxDB 3 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organization")]
    public string? Organization { get; init; }

    /// <summary>
    /// The set of tags to write with each data point. Tags are the indexed metadata of an InfluxDB data point. Tag names and tag values accept substitution templates. A tag name can't use the @{...} per-element form. A tag name must resolve to the same value for every element of an array payload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The precision of the timestamp written with each data point. Valid values are s (seconds), ms (milliseconds), us (microseconds), and ns (nanoseconds). If omitted, the topic rule action uses ms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestampUnit")]
    public TimestampUnit? TimestampUnit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("batchConfig")]
    public InfluxDbBatchConfig? BatchConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InfluxDbAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationArn.ValueEquals(other.DestinationArn)
            && RoleArn.ValueEquals(other.RoleArn)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && TableName.ValueEquals(other.TableName)
            && Organization.ValueEquals(other.Organization)
            && Tags.ValueEquals(other.Tags)
            && TimestampUnit.ValueEquals(other.TimestampUnit)
            && BatchConfig.ValueEquals(other.BatchConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationArn);
        hash.AddValue(RoleArn);
        hash.AddValue(DatabaseName);
        hash.AddValue(TableName);
        hash.AddValue(Organization);
        hash.AddValue(Tags);
        hash.AddValue(TimestampUnit);
        hash.AddValue(BatchConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
