using Microsoft.EntityFrameworkCore;
using StudentAttendence.Domain.Entities;
using StudentAttendence.Infrastructure.Data;

namespace StudentAttendence.Application.Services;

public class TermScheduleService : ITermScheduleService
{
    private readonly ApplicationDbContext _db;

    public TermScheduleService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<TermGroupSchedule>> GetTermScheduleAsync(int termId)
    {
        return await _db.TermGroupSchedules
            .Include(s => s.Room)
            .Include(s => s.TermGroup)
                .ThenInclude(tg => tg.SubjectTerm)
                    .ThenInclude(st => st.Subject)
            .Include(s => s.TermGroup)
                .ThenInclude(tg => tg.FacultyMember)
            .Where(s => s.TermGroup.SubjectTerm.TermId == termId)
            .OrderBy(s => s.DayOfWeek)
            .ThenBy(s => s.StartTime)
            .ToListAsync();
    }

    public async Task<TermGroupSchedule> AddScheduleSlotAsync(TermGroupSchedule slot)
    {
        // Find the TermId for this group first so EF Core doesn't try to evaluate slot.TermGroup... remotely
        var termId = await _db.TermGroups
            .Where(tg => tg.Id == slot.TermGroupId)
            .Select(tg => tg.SubjectTerm.TermId)
            .FirstOrDefaultAsync();

        if (termId == 0)
        {
            throw new InvalidOperationException("المجموعة غير موجودة");
        }

        // Check for overlaps in the same room ONLY if a room is assigned.
        if (slot.RoomId.HasValue)
        {
            var overlappingInRoom = await _db.TermGroupSchedules
                .AnyAsync(s => s.RoomId == slot.RoomId 
                            && s.TermGroup.SubjectTerm.TermId == termId 
                            && s.DayOfWeek == slot.DayOfWeek
                            && s.StartTime < slot.EndTime 
                            && s.EndTime > slot.StartTime);
                            
            if (overlappingInRoom)
            {
                throw new InvalidOperationException("يوجد تعارض في هذه القاعة في نفس الوقت المختار");
            }
        }

        _db.TermGroupSchedules.Add(slot);
        await _db.SaveChangesAsync();

        return (await _db.TermGroupSchedules
            .Include(s => s.Room)
            .Include(s => s.TermGroup)
                .ThenInclude(tg => tg.SubjectTerm)
                    .ThenInclude(st => st.Subject)
            .Include(s => s.TermGroup)
                .ThenInclude(tg => tg.FacultyMember)
            .FirstOrDefaultAsync(s => s.Id == slot.Id))!;
    }

    public async Task RemoveScheduleSlotAsync(int scheduleId)
    {
        var slot = await _db.TermGroupSchedules.FindAsync(scheduleId);
        if (slot != null)
        {
            _db.TermGroupSchedules.Remove(slot);
            await _db.SaveChangesAsync();
        }
    }
}
