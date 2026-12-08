using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListThingRegistrationTasks>))]
public sealed class StatusListThingRegistrationTasks : OpenStringEnum<StatusListThingRegistrationTasks>
{
    private StatusListThingRegistrationTasks(string value) : base(value)
    {
    }

    public static readonly StatusListThingRegistrationTasks InProgress = new("InProgress");

    public static readonly StatusListThingRegistrationTasks Completed = new("Completed");

    public static readonly StatusListThingRegistrationTasks Failed = new("Failed");

    public static readonly StatusListThingRegistrationTasks Cancelled = new("Cancelled");

    public static readonly StatusListThingRegistrationTasks Cancelling = new("Cancelling");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onCancelling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Cancelling => onCancelling(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onCancelled,
        Action onCancelling,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == Cancelling) onCancelling();
        else otherwise(Value);
    }
}
