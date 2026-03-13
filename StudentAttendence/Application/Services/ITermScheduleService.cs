using StudentAttendence.Domain.Entities;

namespace StudentAttendence.Application.Services;

public interface ITermScheduleService
{
    Task<List<TermGroupSchedule>> GetTermScheduleAsync(int termId);
    Task<TermGroupSchedule> AddScheduleSlotAsync(TermGroupSchedule slot);
    Task RemoveScheduleSlotAsync(int scheduleId);
}
