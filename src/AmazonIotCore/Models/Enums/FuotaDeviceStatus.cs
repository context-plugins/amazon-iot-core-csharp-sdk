using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FuotaDeviceStatus>))]
public sealed class FuotaDeviceStatus : OpenStringEnum<FuotaDeviceStatus>
{
    private FuotaDeviceStatus(string value) : base(value)
    {
    }

    public static readonly FuotaDeviceStatus Initial = new("Initial");

    public static readonly FuotaDeviceStatus PackageNotSupported = new("Package_Not_Supported");

    public static readonly FuotaDeviceStatus FragAlgoUnsupported = new("FragAlgo_unsupported");

    public static readonly FuotaDeviceStatus NotEnoughMemory = new("Not_enough_memory");

    public static readonly FuotaDeviceStatus FragIndexUnsupported = new("FragIndex_unsupported");

    public static readonly FuotaDeviceStatus WrongDescriptor = new("Wrong_descriptor");

    public static readonly FuotaDeviceStatus SessionCntReplay = new("SessionCnt_replay");

    public static readonly FuotaDeviceStatus MissingFrag = new("MissingFrag");

    public static readonly FuotaDeviceStatus MemoryError = new("MemoryError");

    public static readonly FuotaDeviceStatus MicError = new("MICError");

    public static readonly FuotaDeviceStatus Successful = new("Successful");

    public static readonly FuotaDeviceStatus DeviceExistInConflictFuotaTask = new(
        "Device_exist_in_conflict_fuota_task");

    public TResult Match<TResult>(Func<TResult> onInitial,
        Func<TResult> onPackageNotSupported,
        Func<TResult> onFragAlgoUnsupported,
        Func<TResult> onNotEnoughMemory,
        Func<TResult> onFragIndexUnsupported,
        Func<TResult> onWrongDescriptor,
        Func<TResult> onSessionCntReplay,
        Func<TResult> onMissingFrag,
        Func<TResult> onMemoryError,
        Func<TResult> onMicError,
        Func<TResult> onSuccessful,
        Func<TResult> onDeviceExistInConflictFuotaTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initial => onInitial(),
            _ when this == PackageNotSupported => onPackageNotSupported(),
            _ when this == FragAlgoUnsupported => onFragAlgoUnsupported(),
            _ when this == NotEnoughMemory => onNotEnoughMemory(),
            _ when this == FragIndexUnsupported => onFragIndexUnsupported(),
            _ when this == WrongDescriptor => onWrongDescriptor(),
            _ when this == SessionCntReplay => onSessionCntReplay(),
            _ when this == MissingFrag => onMissingFrag(),
            _ when this == MemoryError => onMemoryError(),
            _ when this == MicError => onMicError(),
            _ when this == Successful => onSuccessful(),
            _ when this == DeviceExistInConflictFuotaTask => onDeviceExistInConflictFuotaTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitial,
        Action onPackageNotSupported,
        Action onFragAlgoUnsupported,
        Action onNotEnoughMemory,
        Action onFragIndexUnsupported,
        Action onWrongDescriptor,
        Action onSessionCntReplay,
        Action onMissingFrag,
        Action onMemoryError,
        Action onMicError,
        Action onSuccessful,
        Action onDeviceExistInConflictFuotaTask,
        Action<string> otherwise)
    {
        if (this == Initial) onInitial();
        else if (this == PackageNotSupported) onPackageNotSupported();
        else if (this == FragAlgoUnsupported) onFragAlgoUnsupported();
        else if (this == NotEnoughMemory) onNotEnoughMemory();
        else if (this == FragIndexUnsupported) onFragIndexUnsupported();
        else if (this == WrongDescriptor) onWrongDescriptor();
        else if (this == SessionCntReplay) onSessionCntReplay();
        else if (this == MissingFrag) onMissingFrag();
        else if (this == MemoryError) onMemoryError();
        else if (this == MicError) onMicError();
        else if (this == Successful) onSuccessful();
        else if (this == DeviceExistInConflictFuotaTask) onDeviceExistInConflictFuotaTask();
        else otherwise(Value);
    }
}
