using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record LoRaWanGetServiceProfileInfo
{
    /// <summary>
    /// The ULRate value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UlRate")]
    public int? UlRate { get; init; }

    /// <summary>
    /// The ULBucketSize value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UlBucketSize")]
    public int? UlBucketSize { get; init; }

    /// <summary>
    /// The ULRatePolicy value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UlRatePolicy")]
    public string? UlRatePolicy { get; init; }

    /// <summary>
    /// The DLRate value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DlRate")]
    public int? DlRate { get; init; }

    /// <summary>
    /// The DLBucketSize value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DlBucketSize")]
    public int? DlBucketSize { get; init; }

    /// <summary>
    /// The DLRatePolicy value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DlRatePolicy")]
    public string? DlRatePolicy { get; init; }

    /// <summary>
    /// The AddGWMetaData value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddGwMetadata")]
    public bool? AddGwMetadata { get; init; }

    /// <summary>
    /// The DevStatusReqFreq value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DevStatusReqFreq")]
    public int? DevStatusReqFreq { get; init; }

    /// <summary>
    /// The ReportDevStatusBattery value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReportDevStatusBattery")]
    public bool? ReportDevStatusBattery { get; init; }

    /// <summary>
    /// The ReportDevStatusMargin value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReportDevStatusMargin")]
    public bool? ReportDevStatusMargin { get; init; }

    /// <summary>
    /// The DRMin value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DrMin")]
    public int? DrMin { get; init; }

    /// <summary>
    /// The DRMax value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DrMax")]
    public int? DrMax { get; init; }

    /// <summary>
    /// The ChannelMask value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChannelMask")]
    public string? ChannelMask { get; init; }

    /// <summary>
    /// The PRAllowed value that describes whether passive roaming is allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrAllowed")]
    public bool? PrAllowed { get; init; }

    /// <summary>
    /// The HRAllowed value that describes whether handover roaming is allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HrAllowed")]
    public bool? HrAllowed { get; init; }

    /// <summary>
    /// The RAAllowed value that describes whether roaming activation is allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RaAllowed")]
    public bool? RaAllowed { get; init; }

    /// <summary>
    /// The NwkGeoLoc value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NwkGeoLoc")]
    public bool? NwkGeoLoc { get; init; }

    /// <summary>
    /// The TargetPER value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetPer")]
    public int? TargetPer { get; init; }

    /// <summary>
    /// The MinGwDiversity value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinGwDiversity")]
    public int? MinGwDiversity { get; init; }

    /// <summary>
    /// The Transmit Power Index minimum value. Default: 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TxPowerIndexMin")]
    public int? TxPowerIndexMin { get; init; }

    /// <summary>
    /// The Transmit Power Index maximum value. Default: 15
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TxPowerIndexMax")]
    public int? TxPowerIndexMax { get; init; }

    /// <summary>
    /// The minimum number of transmissions. Default: 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NbTransMin")]
    public int? NbTransMin { get; init; }

    /// <summary>
    /// The maximum number of transmissions. Default: 3
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NbTransMax")]
    public int? NbTransMax { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
