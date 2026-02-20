using StudentAttendence.Domain.Entities;

namespace StudentAttendence.Application.Services;

public interface ITermService
{
    Task<IEnumerable<Term>> GetAllAsync();
    Task<Term?> GetByIdAsync(int id);
    Task<Term?> GetByIdWithStudentsAsync(int id);
    Task<Term> CreateAsync(Term term);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);

    // TermStudent management
    Task<List<TermStudent>> GetTermStudentsAsync(int termId);
    Task<TermStudent?> SetTermStudentAsync(int termId, int studentId, bool assigned);

    // TermStudentSubjectGroup management
    Task SetTermStudentSubjectGroupAsync(int termStudentId, int subjectTermId, int? termGroupId);
}
