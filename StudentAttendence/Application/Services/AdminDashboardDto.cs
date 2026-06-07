namespace StudentAttendence.Application.Services;

public class AdminDashboardDto
{
    public int TotalStudents { get; set; }
    public int TotalFaculty { get; set; }
    public int TotalSubjects { get; set; }
    public int TotalTerms { get; set; }
    public int TotalRooms { get; set; }
    public int TotalLectures { get; set; }
    public int CompletedLectures { get; set; }
    public int TodayLectures { get; set; }
    public int TodayPresentCount { get; set; }
    public int TodayAttendanceSlots { get; set; }

    public CurrentTermSummaryDto? CurrentTerm { get; set; }
    public List<RecentLectureReportDto> RecentLectures { get; set; } = new();
}

public class DailyDashboardChartsDto
{
    public DateOnly Date { get; set; }
    public int DayLectures { get; set; }
    public double OverallAttendanceRate { get; set; }
    public int TotalAttendancePresent { get; set; }
    public int TotalAttendanceSlots { get; set; }
    public List<ChartSliceDto> AttendanceOverview { get; set; } = new();
    public List<ChartSliceDto> AttendanceBySubject { get; set; } = new();
    public List<ChartSliceDto> LecturesByStatus { get; set; } = new();
}

public class CurrentTermSummaryDto
{
    public int TermId { get; set; }
    public string Label { get; set; } = "";
    public bool SchedulePosted { get; set; }
    public int EnrolledStudents { get; set; }
    public int SubjectCount { get; set; }
    public int GroupCount { get; set; }
    public int LectureCount { get; set; }
    public int CompletedLectures { get; set; }
    public double AttendanceRate { get; set; }
}

public class ChartSliceDto
{
    public string Label { get; set; } = "";
    public int Value { get; set; }
    public string Color { get; set; } = "#6c757d";
}

public class RecentLectureReportDto
{
    public string SubjectName { get; set; } = "";
    public string GroupLabel { get; set; } = "";
    public string FacultyName { get; set; } = "";
    public DateOnly OccurrenceDate { get; set; }
    public int PresentCount { get; set; }
    public int TotalCount { get; set; }
    public double Rate { get; set; }
}
