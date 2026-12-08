using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Provides the test case scenario status. Status is one of the following: PASS: Test passed. FAIL: Test failed. PENDING: Test has not started running but is scheduled. RUNNING: Test is running. STOPPING: Test is performing cleanup steps. You will see this status only if you stop a suite run. STOPPED Test is stopped. You will see this status only if you stop a suite run. PASS_WITH_WARNINGS: Test passed with warnings. ERORR: Test faced an error when running due to an internal issue.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTestCaseScenario>))]
public sealed class StatusTestCaseScenario : OpenStringEnum<StatusTestCaseScenario>
{
    private StatusTestCaseScenario(string value) : base(value)
    {
    }

    public static readonly StatusTestCaseScenario Pass = new("PASS");

    public static readonly StatusTestCaseScenario Fail = new("FAIL");

    public static readonly StatusTestCaseScenario Canceled = new("CANCELED");

    public static readonly StatusTestCaseScenario Pending = new("PENDING");

    public static readonly StatusTestCaseScenario Running = new("RUNNING");

    public static readonly StatusTestCaseScenario Stopping = new("STOPPING");

    public static readonly StatusTestCaseScenario Stopped = new("STOPPED");

    public static readonly StatusTestCaseScenario PassWithWarnings = new("PASS_WITH_WARNINGS");

    public static readonly StatusTestCaseScenario Error = new("ERROR");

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
