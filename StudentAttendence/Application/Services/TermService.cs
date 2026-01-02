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

    public TermService(IRepository<Term> repository, ApplicationDbContext db)
    {
        _repository = repository;
        _db = db;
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
            .Include(t => t.Students)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Term> CreateAsync(Term term)
    {
        // Server-side: enforce EndYear = BeginYear + 1 and compute Code like 2526-1
        term.EndYear = term.BeginYear + 1;
        term.Code = BuildTermCode(term.BeginYear, term.TermType);
        term.CreatedAt = DateTime.UtcNow;

        return await _repository.AddAsync(term);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task SetStudentAssignmentAsync(int termId, int studentId, bool assigned)
    {
        var term = await _db.Terms
            .Include(t => t.Students)
            .FirstOrDefaultAsync(t => t.Id == termId);

        if (term == null) return;

        var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == studentId);
        if (student == null) return;

        var exists = term.Students.Any(s => s.Id == studentId);

        if (assigned && !exists)
        {
            term.Students.Add(student);
        }
        else if (!assigned && exists)
        {
            var toRemove = term.Students.First(s => s.Id == studentId);
            term.Students.Remove(toRemove);
        }

        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }

    private static string BuildTermCode(int beginYear, TermType termType)
    {
        var endYear = beginYear + 1;
        return $"{beginYear % 100:00}{endYear % 100:00}-{(int)termType}";
    }
}

