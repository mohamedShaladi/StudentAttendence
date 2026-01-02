using StudentAttendence.Domain.Entities;

namespace StudentAttendence.Application.Services;

public interface ITermService
{
    Task<IEnumerable<Term>> GetAllAsync();
    Task<Term?> GetByIdAsync(int id);
    Task<Term?> GetByIdWithStudentsAsync(int id);
    Task<Term> CreateAsync(Term term);
    Task DeleteAsync(int id);
    Task SetStudentAssignmentAsync(int termId, int studentId, bool assigned);
    Task<bool> ExistsAsync(int id);
}

