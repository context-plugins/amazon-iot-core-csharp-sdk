using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.OtaUpdates;

/// <summary>
/// The inputs of the CreateOtaUpdate operation.
/// </summary>
public sealed record CreateOtaUpdateRequest
{
    /// <summary>
    /// The ID of the OTA update to be created.
    /// </summary>
    public required string OtaUpdateId { get; init; }

    public OtaUpdatesRequest? Body { get; init; }
}
