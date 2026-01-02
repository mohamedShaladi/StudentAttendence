using Microsoft.EntityFrameworkCore;
using StudentAttendence.Domain.Entities;
using StudentAttendence.Domain.Enums;
using StudentAttendence.Infrastructure.Data;

namespace StudentAttendence.Application.Services;

public class SubjectTermService : ISubjectTermService
{
    private readonly ApplicationDbContext _db;

    public SubjectTermService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<SubjectTerm>> GetByTermAsync(int termId)
    {
        return await _db.SubjectTerms
            .Include(st => st.Subject)
            .Include(st => st.Groups)
                .ThenInclude(g => g.FacultyMember)
            .Where(st => st.TermId == termId)
            .OrderBy(st => st.Subject.Symbol)
            .ToListAsync();
    }

    public async Task<SubjectTerm?> GetByIdAsync(int subjectTermId)
    {
        return await _db.SubjectTerms
            .Include(st => st.Subject)
            .Include(st => st.Term)
            .Include(st => st.Groups)
                .ThenInclude(g => g.FacultyMember)
            .FirstOrDefaultAsync(st => st.Id == subjectTermId);
    }

    public async Task<SubjectTerm> CreateAsync(int termId, int subjectId, List<(GroupName groupName, int facultyMemberId)> groups)
    {
        if (groups.Count < 1)
            throw new InvalidOperationException("يجب إضافة مجموعة واحدة على الأقل");

        // prevent duplicates in memory
        if (groups.Select(g => g.groupName).Distinct().Count() != groups.Count)
            throw new InvalidOperationException("لا يمكن تكرار اسم المجموعة لنفس المادة في نفس الترم");

        var exists = await _db.SubjectTerms.AnyAsync(st => st.TermId == termId && st.SubjectId == subjectId);
        if (exists)
            throw new InvalidOperationException("هذه المادة مضافة مسبقاً لهذا الترم");

        var stEntity = new SubjectTerm
        {
            TermId = termId,
            SubjectId = subjectId,
        };

        foreach (var g in groups)
        {
            stEntity.Groups.Add(new TermGroup
            {
                GroupName = g.groupName,
                FacultyMemberId = g.facultyMemberId
            });
        }

        _db.SubjectTerms.Add(stEntity);
        await _db.SaveChangesAsync();

        return (await GetByIdAsync(stEntity.Id))!;
    }

    public async Task UpdateGroupsAsync(int subjectTermId, List<(int? id, GroupName groupName, int facultyMemberId)> groups)
    {
        if (groups.Count < 1)
            throw new InvalidOperationException("يجب إضافة مجموعة واحدة على الأقل");

        if (groups.Select(g => g.groupName).Distinct().Count() != groups.Count)
            throw new InvalidOperationException("لا يمكن تكرار اسم المجموعة لنفس المادة في نفس الترم");

        var stEntity = await _db.SubjectTerms
            .Include(st => st.Groups)
            .FirstOrDefaultAsync(st => st.Id == subjectTermId);

        if (stEntity == null)
            throw new InvalidOperationException("المادة غير موجودة داخل الترم");

        // remove deleted groups
        var incomingIds = groups.Where(g => g.id.HasValue).Select(g => g.id!.Value).ToHashSet();
        var toRemove = stEntity.Groups.Where(g => !incomingIds.Contains(g.Id)).ToList();
        foreach (var g in toRemove)
            _db.TermGroups.Remove(g);

        // upsert
        foreach (var g in groups)
        {
            if (g.id.HasValue)
            {
                var existing = stEntity.Groups.FirstOrDefault(x => x.Id == g.id.Value);
                if (existing == null) continue;
                existing.GroupName = g.groupName;
                existing.FacultyMemberId = g.facultyMemberId;
            }
            else
            {
                stEntity.Groups.Add(new TermGroup
                {
                    GroupName = g.groupName,
                    FacultyMemberId = g.facultyMemberId
                });
            }
        }

        await _db.SaveChangesAsync();
    }
}

