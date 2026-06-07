using StudentAttendence.Domain.Entities;
using StudentAttendence.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using StudentAttendence.Infrastructure.Data;
using StudentAttendence.Infrastructure.Repositories;

namespace StudentAttendence.Application.Services;

public class TermService : ITermService
{
    private readonly IRepository<Term> _repository;
    private readonly ApplicationDbContext _db;
    private readonly IScheduledLectureService _scheduledLectureService;

    public TermService(
        IRepository<Term> repository,
        ApplicationDbContext db,
        IScheduledLectureService scheduledLectureService)
    {
        _repository = repository;
        _db = db;
        _scheduledLectureService = scheduledLectureService;
    }

    public async Task<IEnumerable<Term>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Term?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Term?> GetByIdWithStudentsAsync(int id)
    {
        return await _db.Terms
            .Include(t => t.TermStudents)
                .ThenInclude(ts => ts.Student)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Term> CreateAsync(Term term)
    {
        if (term.StartAt is null || term.EndAt is null)
            throw new InvalidOperationException("تاريخ بداية الفصل وتاريخ نهاية الفصل مطلوبان.");

        if (term.EndAt < term.StartAt)
            throw new InvalidOperationException("تاريخ نهاية الفصل يجب أن يكون في أو بعد تاريخ البداية.");

        term.EndYear = term.BeginYear + 1;
        term.Code = BuildTermCode(term.BeginYear, term.TermType);
        term.CreatedAt = DateTime.UtcNow;
        return await _repository.AddAsync(term);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task UpdateTermDatesAsync(int termId, DateTime? startAt, DateTime? endAt)
    {
        if (startAt is null || endAt is null)
            throw new InvalidOperationException("تاريخ بداية الفصل وتاريخ نهاية الفصل مطلوبان.");

        if (endAt < startAt)
            throw new InvalidOperationException("تاريخ نهاية الفصل يجب أن يكون في أو بعد تاريخ البداية.");

        var term = await _db.Terms.FindAsync(termId);
        if (term == null)
            throw new InvalidOperationException($"لم يتم العثور على الفصل برقم {termId}");

        term.StartAt = startAt;
        term.EndAt = endAt;
        term.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }

    // ─── TermStudent ────────────────────────────────────────────────────────────

    /// <summary>
    /// Returns all TermStudents for a given term, including student info and
    /// their subject-group assignments (with TermGroup → SubjectTerm → Subject).
    /// </summary>
    public async Task<List<TermStudent>> GetTermStudentsAsync(int termId)
    {
        return await _db.TermStudents
            .Where(ts => ts.TermId == termId)
            .Include(ts => ts.Student)
            .Include(ts => ts.SubjectGroups)
                .ThenInclude(sg => sg.TermGroup)
                    .ThenInclude(tg => tg.SubjectTerm)
                        .ThenInclude(st => st.Subject)
            .OrderBy(ts => ts.Student.FullName)
            .ToListAsync();
    }

    /// <summary>
    /// Assigns or removes a student from a term.
    /// Returns the TermStudent record if assigned, null if removed.
    /// </summary>
    public async Task<TermStudent?> SetTermStudentAsync(int termId, int studentId, bool assigned)
    {
        var existing = await _db.TermStudents
            .Include(ts => ts.SubjectGroups)
            .FirstOrDefaultAsync(ts => ts.TermId == termId && ts.StudentId == studentId);

        if (assigned && existing == null)
        {
            var ts = new TermStudent { TermId = termId, StudentId = studentId };
            _db.TermStudents.Add(ts);
            await _db.SaveChangesAsync();
            return ts;
        }
        else if (!assigned && existing != null)
        {
            _db.TermStudents.Remove(existing);
            await _db.SaveChangesAsync();
            return null;
        }

        return existing;
    }

    // ─── TermStudentSubjectGroup ─────────────────────────────────────────────────

    /// <summary>
    /// Sets (or clears) the group assignment for a student within a specific subject in the term.
    /// termGroupId = null means "remove the assignment for this subject".
    /// Otherwise the student is moved to the given termGroupId (old assignment for same subject is removed first).
    /// </summary>
    public async Task SetTermStudentSubjectGroupAsync(int termStudentId, int subjectTermId, int? termGroupId)
    {
        // Find all groups that belong to this subjectTerm
        var subjectTermGroupIds = await _db.TermGroups
            .Where(tg => tg.SubjectTermId == subjectTermId)
            .Select(tg => tg.Id)
            .ToListAsync();

        // Remove any existing assignment for this student+subjectTerm
        var existing = await _db.TermStudentSubjectGroups
            .Where(sg => sg.TermStudentId == termStudentId
                      && subjectTermGroupIds.Contains(sg.TermGroupId))
            .ToListAsync();

        if (existing.Count > 0)
        {
            var existingEnrollmentIds = existing.Select(e => e.Id).ToList();
            var attendanceToRemove = await _db.LectureAttendances
                .Where(a => existingEnrollmentIds.Contains(a.TermStudentSubjectGroupId))
                .ToListAsync();
            if (attendanceToRemove.Count > 0)
                _db.LectureAttendances.RemoveRange(attendanceToRemove);

            _db.TermStudentSubjectGroups.RemoveRange(existing);
        }

        TermStudentSubjectGroup? newEnrollment = null;
        if (termGroupId.HasValue && subjectTermGroupIds.Contains(termGroupId.Value))
        {
            newEnrollment = new TermStudentSubjectGroup
            {
                TermStudentId = termStudentId,
                TermGroupId = termGroupId.Value
            };
            _db.TermStudentSubjectGroups.Add(newEnrollment);
        }

        await _db.SaveChangesAsync();

        if (newEnrollment != null)
        {
            await _scheduledLectureService.EnsureAttendanceForEnrollmentAsync(
                newEnrollment.Id,
                newEnrollment.TermGroupId);
        }
    }

    // ─── Helpers ─────────────────────────────────────────────────────────────────

    private static string BuildTermCode(int beginYear, TermType termType)
    {
        var endYear = beginYear + 1;
        return $"{beginYear % 100:00}{endYear % 100:00}-{(int)termType}";
    }
}
