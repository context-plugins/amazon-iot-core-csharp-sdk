using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TaskTypeListAuditTasks>))]
public sealed class TaskTypeListAuditTasks : OpenStringEnum<TaskTypeListAuditTasks>
{
    private TaskTypeListAuditTasks(string value) : base(value)
    {
    }

    public static readonly TaskTypeListAuditTasks OnDemandAuditTask = new("ON_DEMAND_AUDIT_TASK");

    public static readonly TaskTypeListAuditTasks ScheduledAuditTask = new("SCHEDULED_AUDIT_TASK");

    public TResult Match<TResult>(Func<TResult> onOnDemandAuditTask,
        Func<TResult> onScheduledAuditTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemandAuditTask => onOnDemandAuditTask(),
            _ when this == ScheduledAuditTask => onScheduledAuditTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemandAuditTask, Action onScheduledAuditTask, Action<string> otherwise)
    {
        if (this == OnDemandAuditTask) onOnDemandAuditTask();
        else if (this == ScheduledAuditTask) onScheduledAuditTask();
        else otherwise(Value);
    }
}
