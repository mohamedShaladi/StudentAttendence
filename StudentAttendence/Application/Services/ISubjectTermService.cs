using StudentAttendence.Domain.Entities;
using StudentAttendence.Domain.Enums;

namespace StudentAttendence.Application.Services;

public interface ISubjectTermService
{
    Task<List<SubjectTerm>> GetByTermAsync(int termId);

    Task<SubjectTerm> CreateAsync(int termId, int subjectId, List<(GroupName groupName, int facultyMemberId)> groups);

    Task<SubjectTerm?> GetByIdAsync(int subjectTermId);

    Task UpdateGroupsAsync(int subjectTermId, List<(int? id, GroupName groupName, int facultyMemberId)> groups);
}

