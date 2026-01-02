using StudentAttendence.Domain.Entities;

namespace StudentAttendence.Application.Services;

public interface ISubjectService
{
    Task<IEnumerable<Subject>> GetAllAsync();
    Task<Subject?> GetByIdAsync(int id);
    Task<Subject> CreateAsync(Subject subject);
    Task UpdateAsync(Subject subject);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}

