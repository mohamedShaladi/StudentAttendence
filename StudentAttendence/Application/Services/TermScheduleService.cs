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

        var weeklyHours = await _db.TermGroups
            .Where(tg => tg.Id == slot.TermGroupId)
            .Select(tg => tg.SubjectTerm.Subject.WeeklyHours)
            .FirstOrDefaultAsync();

        var existingSlots = await _db.TermGroupSchedules
            .Where(s => s.TermGroupId == slot.TermGroupId)
            .Select(s => new { s.StartTime, s.EndTime })
            .ToListAsync();

        var existingMinutes = existingSlots.Sum(s => (s.EndTime - s.StartTime).TotalMinutes);
        var newSlotMinutes = (slot.EndTime - slot.StartTime).TotalMinutes;
        var maxMinutes = weeklyHours * 60.0;

        if (existingMinutes + newSlotMinutes > maxMinutes)
        {
            var totalHours = (existingMinutes + newSlotMinutes) / 60.0;
            throw new InvalidOperationException(
                $"إجمالي ساعات الجدول للمجموعة ({totalHours:0.#}) يتجاوز الساعات الأسبوعية للمادة ({weeklyHours})");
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
        await InvalidateSchedulePostingAsync(termId);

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
        var slot = await _db.TermGroupSchedules
            .Include(s => s.TermGroup)
                .ThenInclude(tg => tg!.SubjectTerm)
            .FirstOrDefaultAsync(s => s.Id == scheduleId);

        if (slot != null)
        {
            var termId = slot.TermGroup!.SubjectTerm!.TermId;
            _db.TermGroupSchedules.Remove(slot);
            await _db.SaveChangesAsync();
            await InvalidateSchedulePostingAsync(termId);
        }
    }

    private async Task InvalidateSchedulePostingAsync(int termId)
    {
        var term = await _db.Terms.FindAsync(termId);
        if (term == null || !term.SchedulePosted)
            return;

        term.SchedulePosted = false;
        term.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}
