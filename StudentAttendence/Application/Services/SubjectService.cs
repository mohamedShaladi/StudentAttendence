using StudentAttendence.Domain.Entities;
using StudentAttendence.Infrastructure.Repositories;

namespace StudentAttendence.Application.Services;

public class SubjectService : ISubjectService
{
    private readonly IRepository<Subject> _repository;

    public SubjectService(IRepository<Subject> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Subject>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Subject?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Subject> CreateAsync(Subject subject)
    {
        subject.CreatedAt = DateTime.UtcNow;
        return await _repository.AddAsync(subject);
    }

    public async Task UpdateAsync(Subject subject)
    {
        subject.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(subject);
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

