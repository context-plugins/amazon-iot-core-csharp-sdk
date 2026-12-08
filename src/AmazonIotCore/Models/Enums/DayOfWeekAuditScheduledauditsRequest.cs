using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Enum;

namespace AmazonIotCore.Models.Enums;

/// <summary>
/// The day of the week on which the scheduled audit takes place, either SUN, MON, TUE, WED, THU, FRI, or SAT. This field is required if the frequency parameter is set to WEEKLY or BIWEEKLY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DayOfWeekAuditScheduledauditsRequest>))]
public sealed class DayOfWeekAuditScheduledauditsRequest : OpenStringEnum<DayOfWeekAuditScheduledauditsRequest>
{
    private DayOfWeekAuditScheduledauditsRequest(string value) : base(value)
    {
    }

    public static readonly DayOfWeekAuditScheduledauditsRequest Sun = new("SUN");

    public static readonly DayOfWeekAuditScheduledauditsRequest Mon = new("MON");

    public static readonly DayOfWeekAuditScheduledauditsRequest Tue = new("TUE");

    public static readonly DayOfWeekAuditScheduledauditsRequest Wed = new("WED");

    public static readonly DayOfWeekAuditScheduledauditsRequest Thu = new("THU");

    public static readonly DayOfWeekAuditScheduledauditsRequest Fri = new("FRI");

    public static readonly DayOfWeekAuditScheduledauditsRequest Sat = new("SAT");

    public TResult Match<TResult>(Func<TResult> onSun,
        Func<TResult> onMon,
        Func<TResult> onTue,
        Func<TResult> onWed,
        Func<TResult> onThu,
        Func<TResult> onFri,
        Func<TResult> onSat,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sun => onSun(),
            _ when this == Mon => onMon(),
            _ when this == Tue => onTue(),
            _ when this == Wed => onWed(),
            _ when this == Thu => onThu(),
            _ when this == Fri => onFri(),
            _ when this == Sat => onSat(),
            _ => otherwise(Value)
        };

    public void Match(Action onSun,
        Action onMon,
        Action onTue,
        Action onWed,
        Action onThu,
        Action onFri,
        Action onSat,
        Action<string> otherwise)
    {
        if (this == Sun) onSun();
        else if (this == Mon) onMon();
        else if (this == Tue) onTue();
        else if (this == Wed) onWed();
        else if (this == Thu) onThu();
        else if (this == Fri) onFri();
        else if (this == Sat) onSat();
        else otherwise(Value);
    }
}
