using Microsoft.EntityFrameworkCore;
using StudentAttendence.Domain.Enums;
using StudentAttendence.Infrastructure.Data;

namespace StudentAttendence.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _db;

    public DashboardService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<AdminDashboardDto> GetAdminDashboardAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        var dto = new AdminDashboardDto
        {
            TotalStudents = await _db.Students.CountAsync(),
            TotalFaculty = await _db.FacultyMembers.CountAsync(),
            TotalSubjects = await _db.Subjects.CountAsync(),
            TotalTerms = await _db.Terms.CountAsync(),
            TotalRooms = await _db.Rooms.CountAsync(),
            TotalLectures = await _db.ScheduledLectures.CountAsync(),
            CompletedLectures = await _db.ScheduledLectures
                .CountAsync(l => l.Status == LectureStatus.منجزة),
            TodayLectures = await _db.ScheduledLectures
                .CountAsync(l => l.OccurrenceDate == today)
        };

        var todayAttendance = await _db.LectureAttendances
            .AsNoTracking()
            .Where(a => a.ScheduledLecture!.OccurrenceDate == today)
            .GroupBy(a => a.Attended)
            .Select(g => new { Attended = g.Key, Count = g.Count() })
            .ToListAsync();

        dto.TodayPresentCount = todayAttendance.Where(x => x.Attended).Sum(x => x.Count);
        dto.TodayAttendanceSlots = todayAttendance.Sum(x => x.Count);

        var currentTerm = await _db.Terms
            .AsNoTracking()
            .OrderByDescending(t => t.BeginYear)
            .ThenByDescending(t => t.TermType)
            .FirstOrDefaultAsync();

        if (currentTerm != null)
        {
            var termId = currentTerm.Id;
            var termAttendance = await _db.LectureAttendances
                .AsNoTracking()
                .Where(a => a.ScheduledLecture!.TermId == termId)
                .GroupBy(a => a.Attended)
                .Select(g => new { Attended = g.Key, Count = g.Count() })
                .ToListAsync();

            var termPresent = termAttendance.Where(x => x.Attended).Sum(x => x.Count);
            var termTotal = termAttendance.Sum(x => x.Count);

            dto.CurrentTerm = new CurrentTermSummaryDto
            {
                TermId = termId,
                Label = $"{currentTerm.TermType} — {currentTerm.BeginYear}/{currentTerm.EndYear}",
                SchedulePosted = currentTerm.SchedulePosted,
                EnrolledStudents = await _db.TermStudents.CountAsync(ts => ts.TermId == termId),
                SubjectCount = await _db.SubjectTerms.CountAsync(st => st.TermId == termId),
                GroupCount = await _db.TermGroups
                    .CountAsync(g => g.SubjectTerm!.TermId == termId),
                LectureCount = await _db.ScheduledLectures.CountAsync(l => l.TermId == termId),
                CompletedLectures = await _db.ScheduledLectures
                    .CountAsync(l => l.TermId == termId && l.Status == LectureStatus.منجزة),
                AttendanceRate = termTotal == 0 ? 0 : Math.Round(100.0 * termPresent / termTotal, 1)
            };
        }

        var recentRaw = await _db.ScheduledLectures
            .AsNoTracking()
            .Where(l => l.Status == LectureStatus.منجزة)
            .OrderByDescending(l => l.OccurrenceDate)
            .Take(8)
            .Select(l => new
            {
                l.OccurrenceDate,
                SubjectName = l.TermGroupSchedule!.TermGroup!.SubjectTerm!.Subject!.Name,
                GroupName = l.TermGroupSchedule.TermGroup.GroupName,
                FacultyName = l.TermGroupSchedule.TermGroup.FacultyMember!.FullName,
                Present = l.AttendanceRecords.Count(a => a.Attended),
                Total = l.AttendanceRecords.Count
            })
            .ToListAsync();

        dto.RecentLectures = recentRaw
            .Select(x => new RecentLectureReportDto
            {
                OccurrenceDate = x.OccurrenceDate,
                SubjectName = x.SubjectName,
                GroupLabel = GetGroupNameLabel(x.GroupName),
                FacultyName = x.FacultyName,
                PresentCount = x.Present,
                TotalCount = x.Total,
                Rate = x.Total == 0 ? 0 : Math.Round(100.0 * x.Present / x.Total, 1)
            })
            .ToList();

        return dto;
    }

    public async Task<DailyDashboardChartsDto> GetDailyChartsAsync(DateOnly date)
    {
        var dto = new DailyDashboardChartsDto { Date = date };

        dto.DayLectures = await _db.ScheduledLectures
            .CountAsync(l => l.OccurrenceDate == date);

        var dayAttendance = await _db.LectureAttendances
            .AsNoTracking()
            .Where(a => a.ScheduledLecture!.OccurrenceDate == date)
            .GroupBy(a => a.Attended)
            .Select(g => new { Attended = g.Key, Count = g.Count() })
            .ToListAsync();

        dto.TotalAttendancePresent = dayAttendance.Where(x => x.Attended).Sum(x => x.Count);
        dto.TotalAttendanceSlots = dayAttendance.Sum(x => x.Count);
        dto.OverallAttendanceRate = dto.TotalAttendanceSlots == 0
            ? 0
            : Math.Round(100.0 * dto.TotalAttendancePresent / dto.TotalAttendanceSlots, 1);

        dto.AttendanceOverview =
        [
            new ChartSliceDto { Label = "حاضر", Value = dto.TotalAttendancePresent, Color = "#198754" },
            new ChartSliceDto { Label = "غائب", Value = dto.TotalAttendanceSlots - dto.TotalAttendancePresent, Color = "#dc3545" }
        ];

        var subjectRows = await _db.LectureAttendances
            .AsNoTracking()
            .Where(a => a.ScheduledLecture!.OccurrenceDate == date)
            .GroupBy(a => a.ScheduledLecture!.TermGroupSchedule!.TermGroup!.SubjectTerm!.Subject!.Name)
            .Select(g => new
            {
                Subject = g.Key,
                Present = g.Count(a => a.Attended),
                Total = g.Count()
            })
            .OrderByDescending(x => x.Present)
            .Take(8)
            .ToListAsync();

        var subjectPalette = new[] { "#0b3d91", "#198754", "#fd7e14", "#6f42c1", "#0dcaf0", "#dc3545" };
        dto.AttendanceBySubject = subjectRows
            .Select((x, i) => new ChartSliceDto
            {
                Label = x.Total == 0
                    ? x.Subject
                    : $"{x.Subject} ({Math.Round(100.0 * x.Present / x.Total, 0)}%)",
                Value = x.Present,
                Color = subjectPalette[i % subjectPalette.Length]
            })
            .ToList();

        dto.LecturesByStatus = await _db.ScheduledLectures
            .AsNoTracking()
            .Where(l => l.OccurrenceDate == date)
            .GroupBy(l => l.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .Select(x => new ChartSliceDto
            {
                Label = GetLectureStatusLabel(x.Status),
                Value = x.Count,
                Color = GetLectureStatusColor(x.Status)
            })
            .ToListAsync();

        return dto;
    }

    private static string GetGroupNameLabel(Domain.Enums.GroupName gn) => gn switch
    {
        Domain.Enums.GroupName.المجموعة_أ => "المجموعة أ",
        Domain.Enums.GroupName.المجموعة_ب => "المجموعة ب",
        Domain.Enums.GroupName.المجموعة_ج => "المجموعة ج",
        _ => gn.ToString()
    };

    private static string GetLectureStatusColor(LectureStatus status) => status switch
    {
        LectureStatus.منجزة => "#198754",
        LectureStatus.غير_منجزة => "#dc3545",
        _ => "#6c757d"
    };

    private static string GetLectureStatusLabel(LectureStatus status) => status switch
    {
        LectureStatus.غير_محدد => "غير محدد",
        LectureStatus.غير_منجزة => "غير منجزة",
        LectureStatus.منجزة => "منجزة",
        _ => status.ToString()
    };
}
