using StudentAttendence.Domain.Enums;

namespace StudentAttendence.Components.Pages.FacultyMembers;

public static class FacultySchedulePeriods
{
    public static readonly (TimeSpan Start, TimeSpan End)[] Periods =
    {
        (new TimeSpan(8, 30, 0), new TimeSpan(10, 30, 0)),
        (new TimeSpan(10, 30, 0), new TimeSpan(12, 30, 0)),
        (new TimeSpan(12, 30, 0), new TimeSpan(14, 30, 0)),
    };

    public static string FormatTime12Ar(TimeSpan time)
    {
        var h = time.Hours;
        var m = time.Minutes;
        var isPm = h >= 12;
        var h12 = h % 12;
        if (h12 == 0) h12 = 12;
        var suffix = isPm ? "م" : "ص";
        return $"{h12}:{m:D2} {suffix}";
    }

    public static string FormatPeriodLabel(TimeSpan start, TimeSpan end)
        => $"{FormatTime12Ar(start)} – {FormatTime12Ar(end)}";

    public static bool Matches(TimeSpan slotStart, TimeSpan slotEnd, TimeSpan periodStart, TimeSpan periodEnd)
        => slotStart == periodStart && slotEnd == periodEnd;

    public static string GetDayName(DayOfWeek day) => day switch
    {
        DayOfWeek.Saturday => "السبت",
        DayOfWeek.Sunday => "الأحد",
        DayOfWeek.Monday => "الإثنين",
        DayOfWeek.Tuesday => "الثلاثاء",
        DayOfWeek.Wednesday => "الأربعاء",
        DayOfWeek.Thursday => "الخميس",
        DayOfWeek.Friday => "الجمعة",
        _ => day.ToString()
    };

    public static string GetGroupNameLabel(GroupName gn) => gn switch
    {
        GroupName.المجموعة_أ => "المجموعة أ",
        GroupName.المجموعة_ب => "المجموعة ب",
        GroupName.المجموعة_ج => "المجموعة ج",
        _ => gn.ToString()
    };

    public static readonly DayOfWeek[] WeekDays =
    {
        DayOfWeek.Saturday, DayOfWeek.Sunday, DayOfWeek.Monday,
        DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday
    };
}
