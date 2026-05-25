namespace StudentAttendence.Domain.Entities;

/// <summary>
/// حضور طالب في محاضرة محددة (مرتبط بتسجيله في مجموعة المادة).
/// </summary>
public class LectureAttendance
{
    public int Id { get; set; }

    public int ScheduledLectureId { get; set; }
    public ScheduledLecture ScheduledLecture { get; set; } = default!;

    public int TermStudentSubjectGroupId { get; set; }
    public TermStudentSubjectGroup TermStudentSubjectGroup { get; set; } = default!;

    public bool Attended { get; set; }
}
