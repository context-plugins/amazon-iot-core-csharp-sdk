using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The status information of the wireless device import task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusWirelessDeviceImportTask>))]
public sealed class StatusWirelessDeviceImportTask : OpenStringEnum<StatusWirelessDeviceImportTask>
{
    private StatusWirelessDeviceImportTask(string value) : base(value)
    {
    }

    public static readonly StatusWirelessDeviceImportTask Initializing = new("INITIALIZING");

    public static readonly StatusWirelessDeviceImportTask Initialized = new("INITIALIZED");

    public static readonly StatusWirelessDeviceImportTask Pending = new("PENDING");

    public static readonly StatusWirelessDeviceImportTask Complete = new("COMPLETE");

    public static readonly StatusWirelessDeviceImportTask Failed = new("FAILED");

    public static readonly StatusWirelessDeviceImportTask Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onInitializing,
        Func<TResult> onInitialized,
        Func<TResult> onPending,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initializing => onInitializing(),
            _ when this == Initialized => onInitialized(),
            _ when this == Pending => onPending(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitializing,
        Action onInitialized,
        Action onPending,
        Action onComplete,
        Action onFailed,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Initializing) onInitializing();
        else if (this == Initialized) onInitialized();
        else if (this == Pending) onPending();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
