using System.ComponentModel.DataAnnotations;

namespace StudentAttendence.Domain.Entities;

public class TermGroupSchedule
{
    public int Id { get; set; }

    public int TermGroupId { get; set; }
    public TermGroup TermGroup { get; set; } = default!;

    [Required]
    public DayOfWeek DayOfWeek { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }

    public int? RoomId { get; set; }
    public Room? Room { get; set; }
}
