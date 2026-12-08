using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OtaUpdateStatusListOtaUpdates>))]
public sealed class OtaUpdateStatusListOtaUpdates : OpenStringEnum<OtaUpdateStatusListOtaUpdates>
{
    private OtaUpdateStatusListOtaUpdates(string value) : base(value)
    {
    }

    public static readonly OtaUpdateStatusListOtaUpdates CreatePending = new("CREATE_PENDING");

    public static readonly OtaUpdateStatusListOtaUpdates CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly OtaUpdateStatusListOtaUpdates CreateComplete = new("CREATE_COMPLETE");

    public static readonly OtaUpdateStatusListOtaUpdates CreateFailed = new("CREATE_FAILED");

    public static readonly OtaUpdateStatusListOtaUpdates DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly OtaUpdateStatusListOtaUpdates DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreatePending,
        Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreatePending => onCreatePending(),
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreatePending,
        Action onCreateInProgress,
        Action onCreateComplete,
        Action onCreateFailed,
        Action onDeleteInProgress,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == CreatePending) onCreatePending();
        else if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
