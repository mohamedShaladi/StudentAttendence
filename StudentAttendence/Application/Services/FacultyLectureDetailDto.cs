using StudentAttendence.Domain.Enums;

namespace StudentAttendence.Application.Services;

public class FacultyLectureDetailDto
{
    public int LectureId { get; set; }
    public int TermId { get; set; }
    public string TermLabel { get; set; } = "";
    public DateOnly OccurrenceDate { get; set; }
    public string DayName { get; set; } = "";
    public string PeriodLabel { get; set; } = "";
    public string SubjectName { get; set; } = "";
    public string SubjectSymbol { get; set; } = "";
    public string GroupLabel { get; set; } = "";
    public string FacultyName { get; set; } = "";
    public string? RoomName { get; set; }
    public LectureStatus Status { get; set; }
    public Guid Qr { get; set; }
    public List<LectureAttendanceItemDto> Attendance { get; set; } = new();
}

public class LectureAttendanceItemDto
{
    public int Id { get; set; }
    public int TermStudentSubjectGroupId { get; set; }
    public string StudentFullName { get; set; } = "";
    public string StudentNumber { get; set; } = "";
    public bool Attended { get; set; }
}
