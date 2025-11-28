using StudentAttendence.Domain.Entities;
using StudentAttendence.Infrastructure.Repositories;

namespace StudentAttendence.Application.Services;

public class FacultyMemberService : IFacultyMemberService
{
    private readonly IRepository<FacultyMember> _repository;

    public FacultyMemberService(IRepository<FacultyMember> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<FacultyMember>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<FacultyMember?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<FacultyMember> CreateAsync(FacultyMember facultyMember)
    {
        facultyMember.CreatedAt = DateTime.UtcNow;
        return await _repository.AddAsync(facultyMember);
    }

    public async Task UpdateAsync(FacultyMember facultyMember)
    {
        facultyMember.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(facultyMember);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}

