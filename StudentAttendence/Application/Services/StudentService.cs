using Microsoft.EntityFrameworkCore;
using StudentAttendence.Domain.Entities;
using StudentAttendence.Infrastructure.Data;
using StudentAttendence.Infrastructure.Repositories;

namespace StudentAttendence.Application.Services;

public class StudentService : IStudentService
{
    private readonly IRepository<Student> _repository;
    private readonly ApplicationDbContext _context;

    public StudentService(IRepository<Student> repository, ApplicationDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    /// <summary>
    /// Loads a student with all navigation properties needed for the dashboard:
    /// TermStudents → Term, SubjectGroups → TermGroup → SubjectTerm → Subject
    /// </summary>
    public async Task<Student?> GetStudentWithDetailsAsync(int id)
    {
        return await _context.Students
            .Include(s => s.TermStudents)
                .ThenInclude(ts => ts.Term)
            .Include(s => s.TermStudents)
                .ThenInclude(ts => ts.SubjectGroups)
                    .ThenInclude(sg => sg.TermGroup)
                        .ThenInclude(tg => tg.SubjectTerm)
                            .ThenInclude(st => st.Subject)
            .Include(s => s.TermStudents)
                .ThenInclude(ts => ts.SubjectGroups)
                    .ThenInclude(sg => sg.TermGroup)
                        .ThenInclude(tg => tg.Schedules)
                            .ThenInclude(sch => sch.Room)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Student> CreateAsync(Student student)
    {
        student.CreatedAt = DateTime.UtcNow;
        return await _repository.AddAsync(student);
    }

    public async Task UpdateAsync(Student student)
    {
        student.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(student);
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
