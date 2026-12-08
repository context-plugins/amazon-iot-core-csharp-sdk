using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record TransferData
{
    /// <summary>
    /// The transfer message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transferMessage")]
    public string? TransferMessage { get; init; }

    /// <summary>
    /// The reason why the transfer was rejected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rejectReason")]
    public string? RejectReason { get; init; }

    /// <summary>
    /// The date the transfer took place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transferDate")]
    public DateTimeOffset? TransferDate { get; init; }

    /// <summary>
    /// The date the transfer was accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceptDate")]
    public DateTimeOffset? AcceptDate { get; init; }

    /// <summary>
    /// The date the transfer was rejected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rejectDate")]
    public DateTimeOffset? RejectDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
