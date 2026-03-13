using System.ComponentModel.DataAnnotations;
using StudentAttendence.Domain.Enums;

namespace StudentAttendence.Domain.Entities;

public class TermGroup
{
    public int Id { get; set; }

    public int SubjectTermId { get; set; }
    public SubjectTerm SubjectTerm { get; set; } = default!;

    [Required]
    public GroupName GroupName { get; set; }

    public int FacultyMemberId { get; set; }
    public FacultyMember FacultyMember { get; set; } = default!;

    public ICollection<TermStudentSubjectGroup> StudentAssignments { get; set; } = new List<TermStudentSubjectGroup>();
    public ICollection<TermGroupSchedule> Schedules { get; set; } = new List<TermGroupSchedule>();
}

