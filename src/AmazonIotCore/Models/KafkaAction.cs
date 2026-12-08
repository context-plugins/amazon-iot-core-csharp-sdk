using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record KafkaAction
{
    /// <summary>
    /// The ARN of Kafka action's VPC TopicRuleDestination.
    /// </summary>
    [JsonPropertyName("destinationArn")]
    public required string DestinationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Kafka topic for messages to be sent to the Kafka broker.
    /// </summary>
    [JsonPropertyName("topic")]
    public required string Topic
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Kafka message key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    /// <summary>
    /// The Kafka message partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partition")]
    public string? Partition { get; init; }

    /// <summary>
    /// Properties of the Apache Kafka producer client.
    /// </summary>
    [JsonPropertyName("clientProperties")]
    public required IReadOnlyDictionary<string, string> ClientProperties
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The list of Kafka headers that you specify.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    public IReadOnlyList<KafkaActionHeader>? Headers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KafkaAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationArn.ValueEquals(other.DestinationArn)
            && Topic.ValueEquals(other.Topic)
            && Key.ValueEquals(other.Key)
            && Partition.ValueEquals(other.Partition)
            && ClientProperties.ValueEquals(other.ClientProperties)
            && Headers.ValueEquals(other.Headers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationArn);
        hash.AddValue(Topic);
        hash.AddValue(Key);
        hash.AddValue(Partition);
        hash.AddValue(ClientProperties);
        hash.AddValue(Headers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
