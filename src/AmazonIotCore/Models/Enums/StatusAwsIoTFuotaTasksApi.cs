using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTFuotaTasksApi>))]
public sealed class StatusAwsIoTFuotaTasksApi : OpenStringEnum<StatusAwsIoTFuotaTasksApi>
{
    private StatusAwsIoTFuotaTasksApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTFuotaTasksApi Pending = new("Pending");

    public static readonly StatusAwsIoTFuotaTasksApi FuotaSessionWaiting = new("FuotaSession_Waiting");

    public static readonly StatusAwsIoTFuotaTasksApi InFuotaSession = new("In_FuotaSession");

    public static readonly StatusAwsIoTFuotaTasksApi FuotaDone = new("FuotaDone");

    public static readonly StatusAwsIoTFuotaTasksApi DeleteWaiting = new("Delete_Waiting");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onFuotaSessionWaiting,
        Func<TResult> onInFuotaSession,
        Func<TResult> onFuotaDone,
        Func<TResult> onDeleteWaiting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == FuotaSessionWaiting => onFuotaSessionWaiting(),
            _ when this == InFuotaSession => onInFuotaSession(),
            _ when this == FuotaDone => onFuotaDone(),
            _ when this == DeleteWaiting => onDeleteWaiting(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onFuotaSessionWaiting,
        Action onInFuotaSession,
        Action onFuotaDone,
        Action onDeleteWaiting,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == FuotaSessionWaiting) onFuotaSessionWaiting();
        else if (this == InFuotaSession) onInFuotaSession();
        else if (this == FuotaDone) onFuotaDone();
        else if (this == DeleteWaiting) onDeleteWaiting();
        else otherwise(Value);
    }
}
