using System.ComponentModel.DataAnnotations;

namespace StudentAttendence.Domain.Entities;

public class Room
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public int Capacity { get; set; }
}
