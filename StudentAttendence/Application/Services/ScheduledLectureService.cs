using Microsoft.EntityFrameworkCore;
using StudentAttendence.Domain.Entities;
using StudentAttendence.Domain.Enums;
using StudentAttendence.Infrastructure.Data;

namespace StudentAttendence.Application.Services;

public class ScheduledLectureService : IScheduledLectureService
{
    private readonly ApplicationDbContext _db;

    public ScheduledLectureService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<ScheduledLecture>> GetLecturesInRangeAsync(int termId, DateOnly from, DateOnly to)
    {
        return await _db.ScheduledLectures
            .AsNoTracking()
            .Include(l => l.TermGroupSchedule)
                .ThenInclude(s => s!.Room)
            .Include(l => l.TermGroupSchedule)
                .ThenInclude(s => s!.TermGroup)
                    .ThenInclude(tg => tg!.FacultyMember)
            .Include(l => l.TermGroupSchedule)
                .ThenInclude(s => s!.TermGroup)
                    .ThenInclude(tg => tg!.SubjectTerm)
                        .ThenInclude(st => st!.Subject)
            .Where(l => l.TermId == termId && l.OccurrenceDate >= from && l.OccurrenceDate <= to)
            .OrderBy(l => l.OccurrenceDate)
            .ThenBy(l => l.TermGroupSchedule!.StartTime)
            .ToListAsync();
    }

    public async Task PostScheduleForTermAsync(int termId)
    {
        var term = await _db.Terms.FindAsync(termId);
        if (term == null)
            throw new InvalidOperationException($"لم يتم العثور على الفصل برقم {termId}");

        if (term.SchedulePosted)
            throw new InvalidOperationException("تم نشر جدول المحاضرات لهذا الفصل مسبقاً.");

        if (term.StartAt is null || term.EndAt is null)
            throw new InvalidOperationException("حدد تاريخ بداية ونهاية الفصل قبل نشر الجدول.");

        var schedules = await _db.TermGroupSchedules
            .Include(s => s.TermGroup)
                .ThenInclude(tg => tg!.SubjectTerm)
            .Where(s => s.TermGroup!.SubjectTerm!.TermId == termId)
            .ToListAsync();

        if (schedules.Count == 0)
            throw new InvalidOperationException("لا توجد فترات مسجلة في الجدول الدراسي لهذا الفصل.");

        var start = DateOnly.FromDateTime(term.StartAt.Value.ToUniversalTime());
        var end = DateOnly.FromDateTime(term.EndAt.Value.ToUniversalTime());

        if (end < start)
            throw new InvalidOperationException("نطاق تواريخ الفصل غير صالح.");

        var lectures = new List<ScheduledLecture>();
        for (var d = start; d <= end; d = d.AddDays(1))
        {
            var dow = d.DayOfWeek;
            foreach (var sch in schedules.Where(s => s.DayOfWeek == dow))
            {
                lectures.Add(new ScheduledLecture
                {
                    TermId = termId,
                    TermGroupScheduleId = sch.Id,
                    OccurrenceDate = d,
                    Status = LectureStatus.غير_محدد
                });
            }
        }

        term.SchedulePosted = true;
        term.UpdatedAt = DateTime.UtcNow;
        _db.ScheduledLectures.AddRange(lectures);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateLectureStatusAsync(int lectureId, LectureStatus status)
    {
        var lec = await _db.ScheduledLectures.FindAsync(lectureId);
        if (lec == null)
            throw new InvalidOperationException("المحاضرة غير موجودة.");

        lec.Status = status;
        await _db.SaveChangesAsync();
    }
}
