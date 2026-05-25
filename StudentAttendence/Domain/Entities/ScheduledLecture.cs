using StudentAttendence.Domain.Enums;

namespace StudentAttendence.Domain.Entities;

/// <summary>
/// حضور/محاضرة ليوم محدد، مبنية على فترة في TermGroupSchedule بعد نشر الجدول.
/// </summary>
public class ScheduledLecture
{
    public int Id { get; set; }

    public int TermId { get; set; }
    public Term Term { get; set; } = default!;

    public int TermGroupScheduleId { get; set; }
    public TermGroupSchedule TermGroupSchedule { get; set; } = default!;

    /// <summary>يوم المحاضرة (تقويم).</summary>
    public DateOnly OccurrenceDate { get; set; }

    public LectureStatus Status { get; set; } = LectureStatus.غير_محدد;

    public Guid Qr { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<LectureAttendance> AttendanceRecords { get; set; } = new List<LectureAttendance>();
}
