using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Status for the test suite run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetSuiteRunResponse>))]
public sealed class StatusGetSuiteRunResponse : OpenStringEnum<StatusGetSuiteRunResponse>
{
    private StatusGetSuiteRunResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetSuiteRunResponse Pass = new("PASS");

    public static readonly StatusGetSuiteRunResponse Fail = new("FAIL");

    public static readonly StatusGetSuiteRunResponse Canceled = new("CANCELED");

    public static readonly StatusGetSuiteRunResponse Pending = new("PENDING");

    public static readonly StatusGetSuiteRunResponse Running = new("RUNNING");

    public static readonly StatusGetSuiteRunResponse Stopping = new("STOPPING");

    public static readonly StatusGetSuiteRunResponse Stopped = new("STOPPED");

    public static readonly StatusGetSuiteRunResponse PassWithWarnings = new("PASS_WITH_WARNINGS");

    public static readonly StatusGetSuiteRunResponse Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onPass,
        Func<TResult> onFail,
        Func<TResult> onCanceled,
        Func<TResult> onPending,
        Func<TResult> onRunning,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onPassWithWarnings,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pass => onPass(),
            _ when this == Fail => onFail(),
            _ when this == Canceled => onCanceled(),
            _ when this == Pending => onPending(),
            _ when this == Running => onRunning(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == PassWithWarnings => onPassWithWarnings(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onPass,
        Action onFail,
        Action onCanceled,
        Action onPending,
        Action onRunning,
        Action onStopping,
        Action onStopped,
        Action onPassWithWarnings,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Pass) onPass();
        else if (this == Fail) onFail();
        else if (this == Canceled) onCanceled();
        else if (this == Pending) onPending();
        else if (this == Running) onRunning();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == PassWithWarnings) onPassWithWarnings();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
