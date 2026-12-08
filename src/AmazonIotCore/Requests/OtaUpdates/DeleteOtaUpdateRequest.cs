namespace AmazonIotCore.Requests.OtaUpdates;

/// <summary>
/// The inputs of the DeleteOtaUpdate operation.
/// </summary>
public sealed record DeleteOtaUpdateRequest
{
    /// <summary>
    /// The ID of the OTA update to delete.
    /// </summary>
    public required string OtaUpdateId { get; init; }

    /// <summary>
    /// When true, the stream created by the OTAUpdate process is deleted when the OTA update is deleted. Ignored if the stream specified in the OTAUpdate is supplied by the user.
    /// </summary>
    public bool? DeleteStream { get; init; }

    /// <summary>
    /// When true, deletes the IoT job created by the OTAUpdate process even if it is "IN_PROGRESS". Otherwise, if the job is not in a terminal state ("COMPLETED" or "CANCELED") an exception will occur. The default is false.
    /// </summary>
    public bool? ForceDeleteAwsJob { get; init; }
}
