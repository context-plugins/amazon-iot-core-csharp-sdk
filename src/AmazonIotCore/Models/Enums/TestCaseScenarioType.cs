using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// Provides test case scenario type. Type is one of the following: Advanced Basic
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TestCaseScenarioType>))]
public sealed class TestCaseScenarioType : OpenStringEnum<TestCaseScenarioType>
{
    private TestCaseScenarioType(string value) : base(value)
    {
    }

    public static readonly TestCaseScenarioType Advanced = new("Advanced");

    public static readonly TestCaseScenarioType Basic = new("Basic");

    public TResult Match<TResult>(Func<TResult> onAdvanced, Func<TResult> onBasic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Advanced => onAdvanced(),
            _ when this == Basic => onBasic(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdvanced, Action onBasic, Action<string> otherwise)
    {
        if (this == Advanced) onAdvanced();
        else if (this == Basic) onBasic();
        else otherwise(Value);
    }
}
