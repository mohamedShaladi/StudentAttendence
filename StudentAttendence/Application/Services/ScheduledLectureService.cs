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

    public async Task<List<ScheduledLecture>> GetLecturesForFacultyInRangeAsync(
        int termId, int facultyMemberId, DateOnly from, DateOnly to)
    {
        return await _db.ScheduledLectures
            .AsNoTracking()
            .Include(l => l.TermGroupSchedule)
                .ThenInclude(s => s!.Room)
            .Include(l => l.TermGroupSchedule)
                .ThenInclude(s => s!.TermGroup)
                    .ThenInclude(tg => tg!.SubjectTerm)
                        .ThenInclude(st => st!.Subject)
            .Where(l => l.TermId == termId
                && l.OccurrenceDate >= from
                && l.OccurrenceDate <= to
                && l.TermGroupSchedule!.TermGroup!.FacultyMemberId == facultyMemberId)
            .OrderBy(l => l.OccurrenceDate)
            .ThenBy(l => l.TermGroupSchedule!.StartTime)
            .ToListAsync();
    }

    public async Task InvalidateSchedulePostingAsync(int termId)
    {
        var term = await _db.Terms.FindAsync(termId);
        if (term == null || !term.SchedulePosted)
            return;

        term.SchedulePosted = false;
        term.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<ScheduleApprovalResult> ApproveScheduleForTermAsync(int termId, DateOnly approveFromDate)
    {
        var term = await _db.Terms.FindAsync(termId);
        if (term == null)
            throw new InvalidOperationException($"لم يتم العثور على الفصل برقم {termId}");

        if (term.StartAt is null || term.EndAt is null)
            throw new InvalidOperationException("حدد تاريخ بداية ونهاية الفصل قبل اعتماد الجدول.");

        var termStart = DateOnly.FromDateTime(term.StartAt.Value.ToUniversalTime());
        var termEnd = DateOnly.FromDateTime(term.EndAt.Value.ToUniversalTime());

        if (termEnd < termStart)
            throw new InvalidOperationException("نطاق تواريخ الفصل غير صالح.");

        if (approveFromDate < termStart || approveFromDate > termEnd)
            throw new InvalidOperationException($"تاريخ الاعتماد يجب أن يكون بين {termStart:yyyy-MM-dd} و {termEnd:yyyy-MM-dd}.");

        var schedules = await _db.TermGroupSchedules
            .Include(s => s.TermGroup)
                .ThenInclude(tg => tg!.SubjectTerm)
            .Where(s => s.TermGroup!.SubjectTerm!.TermId == termId)
            .ToListAsync();

        if (schedules.Count == 0)
            throw new InvalidOperationException("لا توجد فترات مسجلة في الجدول الدراسي لهذا الفصل.");

        var hadExistingLectures = await _db.ScheduledLectures.AnyAsync(l => l.TermId == termId);

        DateOnly generateFrom;
        bool fullTerm;

        if (hadExistingLectures)
        {
            generateFrom = termStart;
            fullTerm = true;
        }
        else
        {
            generateFrom = approveFromDate;
            fullTerm = false;
        }

        var existingInRange = await _db.ScheduledLectures
            .Where(l => l.TermId == termId
                && l.OccurrenceDate >= generateFrom
                && l.OccurrenceDate <= termEnd)
            .ToListAsync();

        var unspecifiedToRemove = existingInRange
            .Where(l => l.Status == LectureStatus.غير_محدد)
            .ToList();
        if (unspecifiedToRemove.Count > 0)
            _db.ScheduledLectures.RemoveRange(unspecifiedToRemove);

        var keptKeys = existingInRange
            .Where(l => l.Status != LectureStatus.غير_محدد)
            .Select(l => (l.TermGroupScheduleId, l.OccurrenceDate))
            .ToHashSet();

        var built = BuildLectures(termId, generateFrom, termEnd, schedules);
        var lectures = built
            .Where(l => !keptKeys.Contains((l.TermGroupScheduleId, l.OccurrenceDate)))
            .ToList();

        term.SchedulePosted = true;
        term.UpdatedAt = DateTime.UtcNow;
        if (lectures.Count > 0)
            _db.ScheduledLectures.AddRange(lectures);
        await _db.SaveChangesAsync();

        var preservedCount = keptKeys.Count;
        var message = fullTerm
            ? $"يوجد محاضرات سابقة لهذا الفصل. تم الاحتفاظ بـ {preservedCount} محاضرة (حالتها غير «غير محدد») وإضافة {lectures.Count} محاضرة جديدة من {termStart:yyyy-MM-dd} إلى {termEnd:yyyy-MM-dd}."
            : $"تم اعتماد الجدول وإنشاء {lectures.Count} محاضرة من {generateFrom:yyyy-MM-dd} إلى {termEnd:yyyy-MM-dd}.";

        return new ScheduleApprovalResult
        {
            RegeneratedFullTerm = fullTerm,
            LecturesCreated = lectures.Count,
            Message = message
        };
    }

    public async Task UpdateLectureStatusAsync(int lectureId, LectureStatus status)
    {
        var lec = await _db.ScheduledLectures.FindAsync(lectureId);
        if (lec == null)
            throw new InvalidOperationException("المحاضرة غير موجودة.");

        lec.Status = status;
        await _db.SaveChangesAsync();
    }

    public async Task<FacultyLectureDetailDto?> GetFacultyLectureDetailAsync(int lectureId, int facultyMemberId)
    {
        if (lectureId <= 0)
            return null;

        var lec = await LoadLectureForDetailAsync(lectureId);
        if (lec?.TermGroupSchedule?.TermGroup == null
            || lec.TermGroupSchedule.TermGroup.FacultyMemberId != facultyMemberId)
            return null;

        return await MapLectureDetailAsync(lec, lectureId);
    }

    public async Task<FacultyLectureDetailDto?> GetLectureDetailAsync(int lectureId)
    {
        if (lectureId <= 0)
            return null;

        var lec = await LoadLectureForDetailAsync(lectureId);
        if (lec?.TermGroupSchedule?.TermGroup == null)
            return null;

        return await MapLectureDetailAsync(lec, lectureId);
    }

    public Task MarkLectureAsCompletedAsync(int lectureId, int facultyMemberId)
        => MarkLectureAsCompletedCoreAsync(lectureId, facultyMemberId);

    public Task MarkLectureAsCompletedAsync(int lectureId)
        => MarkLectureAsCompletedCoreAsync(lectureId, facultyMemberId: null);

    public Task SetLectureAttendanceAsync(int attendanceId, bool attended, int facultyMemberId)
        => SetLectureAttendanceCoreAsync(attendanceId, attended, facultyMemberId);

    public Task SetLectureAttendanceAsync(int attendanceId, bool attended)
        => SetLectureAttendanceCoreAsync(attendanceId, attended, facultyMemberId: null);

    public async Task<QrAttendanceResult> RecordAttendanceByQrAsync(int studentId, string qrPayload)
    {
        if (!LectureQrCodeHelper.TryParsePayload(qrPayload, out var lectureId, out var qrGuid))
        {
            return new QrAttendanceResult
            {
                Success = false,
                Message = "رمز QR غير صالح."
            };
        }

        var lec = await _db.ScheduledLectures
            .Include(l => l.TermGroupSchedule)
                .ThenInclude(s => s!.TermGroup)
                    .ThenInclude(tg => tg!.SubjectTerm)
                        .ThenInclude(st => st!.Subject)
            .FirstOrDefaultAsync(l => l.Id == lectureId && l.Qr == qrGuid);

        if (lec == null)
        {
            return new QrAttendanceResult
            {
                Success = false,
                Message = "المحاضرة غير موجودة أو الرمز غير صحيح."
            };
        }

        const LectureStatus cancelledStatus = (LectureStatus)1;
        if (lec.Status == cancelledStatus)
        {
            return new QrAttendanceResult
            {
                Success = false,
                Message = "هذه المحاضرة ملغاة ولا يمكن تسجيل الحضور."
            };
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (lec.OccurrenceDate != today)
        {
            return new QrAttendanceResult
            {
                Success = false,
                Message = $"تسجيل الحضور متاح فقط في يوم المحاضرة ({lec.OccurrenceDate:yyyy-MM-dd})."
            };
        }

        var termGroupId = lec.TermGroupSchedule!.TermGroupId;
        var subjectName = lec.TermGroupSchedule.TermGroup!.SubjectTerm!.Subject!.Name;

        var enrollment = await _db.TermStudentSubjectGroups
            .Include(sg => sg.TermStudent)
            .FirstOrDefaultAsync(sg =>
                sg.TermGroupId == termGroupId
                && sg.TermStudent!.StudentId == studentId
                && sg.TermStudent.TermId == lec.TermId);

        if (enrollment == null)
        {
            return new QrAttendanceResult
            {
                Success = false,
                Message = "أنت غير مسجل في مجموعة هذه المحاضرة."
            };
        }

        await EnsureLectureAttendanceRecordsAsync(lec);

        var attendance = await _db.LectureAttendances
            .FirstOrDefaultAsync(a =>
                a.ScheduledLectureId == lectureId
                && a.TermStudentSubjectGroupId == enrollment.Id);

        if (attendance == null)
        {
            return new QrAttendanceResult
            {
                Success = false,
                Message = "تعذر إنشاء سجل الحضور."
            };
        }

        if (attendance.Attended)
        {
            return new QrAttendanceResult
            {
                Success = true,
                AlreadyAttended = true,
                SubjectName = subjectName,
                Message = "تم تسجيل حضورك مسبقاً."
            };
        }

        attendance.Attended = true;
        await _db.SaveChangesAsync();

        return new QrAttendanceResult
        {
            Success = true,
            SubjectName = subjectName,
            Message = "تم تسجيل حضورك بنجاح."
        };
    }

    private async Task<ScheduledLecture?> LoadLectureForDetailAsync(int lectureId)
        => await _db.ScheduledLectures
            .AsNoTracking()
            .AsSplitQuery()
            .Include(l => l.Term)
            .Include(l => l.TermGroupSchedule)
                .ThenInclude(s => s!.Room)
            .Include(l => l.TermGroupSchedule)
                .ThenInclude(s => s!.TermGroup)
                    .ThenInclude(tg => tg!.FacultyMember)
            .Include(l => l.TermGroupSchedule)
                .ThenInclude(s => s!.TermGroup)
                    .ThenInclude(tg => tg!.SubjectTerm)
                        .ThenInclude(st => st!.Subject)
            .FirstOrDefaultAsync(l => l.Id == lectureId);

    private async Task<FacultyLectureDetailDto> MapLectureDetailAsync(ScheduledLecture lec, int lectureId)
    {
        var sch = lec.TermGroupSchedule!;
        var tg = sch.TermGroup!;
        var subj = tg.SubjectTerm!.Subject!;
        var term = lec.Term!;

        var attendance = await _db.LectureAttendances
            .AsNoTracking()
            .Include(a => a.TermStudentSubjectGroup)
                .ThenInclude(sg => sg!.TermStudent)
                    .ThenInclude(ts => ts!.Student)
            .Where(a => a.ScheduledLectureId == lectureId)
            .OrderBy(a => a.TermStudentSubjectGroup!.TermStudent!.Student!.FullName)
            .Select(a => new LectureAttendanceItemDto
            {
                Id = a.Id,
                TermStudentSubjectGroupId = a.TermStudentSubjectGroupId,
                StudentFullName = a.TermStudentSubjectGroup!.TermStudent!.Student!.FullName,
                StudentNumber = a.TermStudentSubjectGroup.TermStudent.Student!.StudentNumber,
                Attended = a.Attended
            })
            .ToListAsync();

        return new FacultyLectureDetailDto
        {
            LectureId = lec.Id,
            TermId = lec.TermId,
            TermLabel = $"{term.TermType} — {term.BeginYear}/{term.EndYear}",
            OccurrenceDate = lec.OccurrenceDate,
            DayName = GetDayNameAr(lec.OccurrenceDate.DayOfWeek),
            PeriodLabel = FormatPeriodLabel(sch.StartTime, sch.EndTime),
            SubjectName = subj.Name,
            SubjectSymbol = subj.Symbol,
            GroupLabel = GetGroupNameLabel(tg.GroupName),
            FacultyName = tg.FacultyMember?.FullName ?? "—",
            RoomName = sch.Room?.Name,
            Status = lec.Status,
            Qr = lec.Qr,
            Attendance = attendance
        };
    }

    private async Task MarkLectureAsCompletedCoreAsync(int lectureId, int? facultyMemberId)
    {
        var lec = await _db.ScheduledLectures
            .Include(l => l.TermGroupSchedule)
                .ThenInclude(s => s!.TermGroup)
            .FirstOrDefaultAsync(l => l.Id == lectureId
                && (!facultyMemberId.HasValue || l.TermGroupSchedule!.TermGroup!.FacultyMemberId == facultyMemberId.Value));
        if (lec == null)
            throw new InvalidOperationException("المحاضرة غير موجودة أو لا تملك صلاحية الوصول إليها.");

        await EnsureLectureAttendanceRecordsAsync(lec);
    }

    private async Task EnsureLectureAttendanceRecordsAsync(ScheduledLecture lec)
    {
        if (lec.TermGroupSchedule == null)
        {
            lec = await _db.ScheduledLectures
                .Include(l => l.TermGroupSchedule)
                .FirstAsync(l => l.Id == lec.Id);
        }

        const LectureStatus completedStatus = (LectureStatus)2;
        if (lec.Status != completedStatus)
            lec.Status = completedStatus;

        var lectureId = lec.Id;
        var termGroupId = lec.TermGroupSchedule!.TermGroupId;
        var enrollmentIds = await _db.TermStudentSubjectGroups
            .Where(sg => sg.TermGroupId == termGroupId)
            .Select(sg => sg.Id)
            .ToListAsync();

        var existingIds = await _db.LectureAttendances
            .Where(a => a.ScheduledLectureId == lectureId)
            .Select(a => a.TermStudentSubjectGroupId)
            .ToListAsync();

        var existingSet = existingIds.ToHashSet();
        foreach (var sgId in enrollmentIds.Where(id => !existingSet.Contains(id)))
        {
            _db.LectureAttendances.Add(new LectureAttendance
            {
                ScheduledLectureId = lectureId,
                TermStudentSubjectGroupId = sgId,
                Attended = false
            });
        }

        await _db.SaveChangesAsync();
    }

    public async Task<List<StudentTermOptionDto>> GetStudentTermsAsync(int studentId)
    {
        var rows = await _db.TermStudents
            .AsNoTracking()
            .Where(ts => ts.StudentId == studentId)
            .Select(ts => new
            {
                ts.TermId,
                ts.Term!.TermType,
                ts.Term.BeginYear,
                ts.Term.EndYear
            })
            .OrderByDescending(t => t.BeginYear)
            .ThenByDescending(t => t.TermType)
            .ToListAsync();

        return rows.Select(t => new StudentTermOptionDto
        {
            TermId = t.TermId,
            Label = $"{t.TermType} — {t.BeginYear}/{t.EndYear}"
        }).ToList();
    }

    public async Task<StudentAttendanceSummaryDto> GetStudentAttendanceAsync(int studentId, int termId)
    {
        var rows = await _db.LectureAttendances
            .AsNoTracking()
            .Where(a => a.TermStudentSubjectGroup!.TermStudent!.StudentId == studentId
                && a.ScheduledLecture!.TermId == termId)
            .Select(a => new
            {
                a.Id,
                a.Attended,
                a.ScheduledLecture!.OccurrenceDate,
                StartTime = a.ScheduledLecture.TermGroupSchedule!.StartTime,
                EndTime = a.ScheduledLecture.TermGroupSchedule.EndTime,
                RoomName = a.ScheduledLecture.TermGroupSchedule.Room != null
                    ? a.ScheduledLecture.TermGroupSchedule.Room.Name
                    : null,
                SubjectName = a.ScheduledLecture.TermGroupSchedule.TermGroup!.SubjectTerm!.Subject!.Name,
                SubjectSymbol = a.ScheduledLecture.TermGroupSchedule.TermGroup.SubjectTerm.Subject.Symbol,
                GroupName = a.ScheduledLecture.TermGroupSchedule.TermGroup.GroupName,
                TermType = a.ScheduledLecture.Term!.TermType,
                BeginYear = a.ScheduledLecture.Term.BeginYear,
                EndYear = a.ScheduledLecture.Term.EndYear
            })
            .OrderByDescending(x => x.OccurrenceDate)
            .ThenByDescending(x => x.StartTime)
            .ToListAsync();

        var items = rows.Select(r => new StudentAttendanceItemDto
        {
            AttendanceId = r.Id,
            OccurrenceDate = r.OccurrenceDate,
            DayName = GetDayNameAr(r.OccurrenceDate.DayOfWeek),
            PeriodLabel = FormatPeriodLabel(r.StartTime, r.EndTime),
            SubjectName = r.SubjectName,
            SubjectSymbol = r.SubjectSymbol,
            GroupLabel = GetGroupNameLabel(r.GroupName),
            RoomName = r.RoomName,
            TermLabel = $"{r.TermType} — {r.BeginYear}/{r.EndYear}",
            Attended = r.Attended
        }).ToList();

        return new StudentAttendanceSummaryDto
        {
            PresentCount = items.Count(i => i.Attended),
            AbsentCount = items.Count(i => !i.Attended),
            Present = items.Where(i => i.Attended).ToList(),
            Absent = items.Where(i => !i.Attended).ToList()
        };
    }

    public async Task EnsureAttendanceForEnrollmentAsync(int termStudentSubjectGroupId, int termGroupId)
    {
        var scheduleIds = await _db.TermGroupSchedules
            .Where(s => s.TermGroupId == termGroupId)
            .Select(s => s.Id)
            .ToListAsync();

        if (scheduleIds.Count == 0)
            return;

        var lectureIds = await _db.ScheduledLectures
            .Where(l => scheduleIds.Contains(l.TermGroupScheduleId))
            .Select(l => l.Id)
            .ToListAsync();

        if (lectureIds.Count == 0)
            return;

        var existingLectureIds = await _db.LectureAttendances
            .Where(a => a.TermStudentSubjectGroupId == termStudentSubjectGroupId)
            .Select(a => a.ScheduledLectureId)
            .ToListAsync();

        var existingSet = existingLectureIds.ToHashSet();
        var added = false;
        foreach (var lectureId in lectureIds.Where(id => !existingSet.Contains(id)))
        {
            _db.LectureAttendances.Add(new LectureAttendance
            {
                ScheduledLectureId = lectureId,
                TermStudentSubjectGroupId = termStudentSubjectGroupId,
                Attended = false
            });
            added = true;
        }

        if (added)
            await _db.SaveChangesAsync();
    }

    private async Task SetLectureAttendanceCoreAsync(int attendanceId, bool attended, int? facultyMemberId)
    {
        var att = await _db.LectureAttendances
            .Include(a => a.ScheduledLecture)
                .ThenInclude(l => l.TermGroupSchedule)
                    .ThenInclude(s => s!.TermGroup)
            .FirstOrDefaultAsync(a => a.Id == attendanceId);

        if (att == null)
            throw new InvalidOperationException("سجل الحضور غير موجود.");

        if (facultyMemberId.HasValue
            && att.ScheduledLecture.TermGroupSchedule!.TermGroup!.FacultyMemberId != facultyMemberId.Value)
            throw new InvalidOperationException("لا تملك صلاحية تعديل هذا السجل.");

        att.Attended = attended;
        await _db.SaveChangesAsync();
    }

    private static string FormatPeriodLabel(TimeSpan start, TimeSpan end)
    {
        static string F(TimeSpan t)
        {
            var h = t.Hours;
            var m = t.Minutes;
            var isPm = h >= 12;
            var h12 = h % 12;
            if (h12 == 0) h12 = 12;
            return $"{h12}:{m:D2} {(isPm ? "م" : "ص")}";
        }

        return $"{F(start)} – {F(end)}";
    }

    private static string GetDayNameAr(DayOfWeek day) => day switch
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

    private static string GetGroupNameLabel(Domain.Enums.GroupName gn) => gn switch
    {
        Domain.Enums.GroupName.المجموعة_أ => "المجموعة أ",
        Domain.Enums.GroupName.المجموعة_ب => "المجموعة ب",
        Domain.Enums.GroupName.المجموعة_ج => "المجموعة ج",
        _ => gn.ToString()
    };

    private static List<ScheduledLecture> BuildLectures(
        int termId,
        DateOnly from,
        DateOnly to,
        List<TermGroupSchedule> schedules)
    {
        var lectures = new List<ScheduledLecture>();
        for (var d = from; d <= to; d = d.AddDays(1))
        {
            var dow = d.DayOfWeek;
            foreach (var sch in schedules.Where(s => s.DayOfWeek == dow))
            {
                lectures.Add(new ScheduledLecture
                {
                    TermId = termId,
                    TermGroupScheduleId = sch.Id,
                    OccurrenceDate = d,
                    Status = LectureStatus.غير_محدد,
                    Qr = Guid.NewGuid()
                });
            }
        }

        return lectures;
    }
}
