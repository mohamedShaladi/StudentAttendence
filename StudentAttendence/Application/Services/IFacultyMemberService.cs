using StudentAttendence.Domain.Entities;

namespace StudentAttendence.Application.Services;

public interface IFacultyMemberService
{
    Task<IEnumerable<FacultyMember>> GetAllAsync();
    Task<FacultyMember?> GetByIdAsync(int id);
    Task<FacultyMember> CreateAsync(FacultyMember facultyMember);
    Task UpdateAsync(FacultyMember facultyMember);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}

