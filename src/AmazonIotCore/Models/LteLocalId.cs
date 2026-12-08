using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record LteLocalId
{
    /// <summary>
    /// Physical cell ID.
    /// </summary>
    [JsonPropertyName("Pci")]
    public required int Pci { get; init; }

    /// <summary>
    /// Evolved universal terrestrial radio access (E-UTRA) absolute radio frequency channel number (FCN).
    /// </summary>
    [JsonPropertyName("Earfcn")]
    public required int Earfcn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
