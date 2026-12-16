namespace StudentAttendence.Application.Services;

public class StudentTermOptionDto
{
    public int TermId { get; set; }
    public string Label { get; set; } = "";
}

public class StudentAttendanceSummaryDto
{
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
    public int TotalCount => PresentCount + AbsentCount;
    public double AttendanceRate => TotalCount == 0
        ? 0
        : Math.Round(100.0 * PresentCount / TotalCount, 1);

    public List<StudentAttendanceItemDto> Present { get; set; } = new();
    public List<StudentAttendanceItemDto> Absent { get; set; } = new();
}

public class StudentAttendanceItemDto
{
    public int AttendanceId { get; set; }
    public DateOnly OccurrenceDate { get; set; }
    public string DayName { get; set; } = "";
    public string PeriodLabel { get; set; } = "";
    public string SubjectName { get; set; } = "";
    public string SubjectSymbol { get; set; } = "";
    public string GroupLabel { get; set; } = "";
    public string? RoomName { get; set; }
    public string TermLabel { get; set; } = "";
    public bool Attended { get; set; }
}
