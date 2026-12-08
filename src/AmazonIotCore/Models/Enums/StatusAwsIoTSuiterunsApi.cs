using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Provides the test case run status. Status is one of the following: PASS: Test passed. FAIL: Test failed. PENDING: Test has not started running but is scheduled. RUNNING: Test is running. STOPPING: Test is performing cleanup steps. You will see this status only if you stop a suite run. STOPPED Test is stopped. You will see this status only if you stop a suite run. PASS_WITH_WARNINGS: Test passed with warnings. ERORR: Test faced an error when running due to an internal issue.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIoTSuiterunsApi>))]
public sealed class StatusAwsIoTSuiterunsApi : OpenStringEnum<StatusAwsIoTSuiterunsApi>
{
    private StatusAwsIoTSuiterunsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIoTSuiterunsApi Pass = new("PASS");

    public static readonly StatusAwsIoTSuiterunsApi Fail = new("FAIL");

    public static readonly StatusAwsIoTSuiterunsApi Canceled = new("CANCELED");

    public static readonly StatusAwsIoTSuiterunsApi Pending = new("PENDING");

    public static readonly StatusAwsIoTSuiterunsApi Running = new("RUNNING");

    public static readonly StatusAwsIoTSuiterunsApi Stopping = new("STOPPING");

    public static readonly StatusAwsIoTSuiterunsApi Stopped = new("STOPPED");

    public static readonly StatusAwsIoTSuiterunsApi PassWithWarnings = new("PASS_WITH_WARNINGS");

    public static readonly StatusAwsIoTSuiterunsApi Error = new("ERROR");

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
