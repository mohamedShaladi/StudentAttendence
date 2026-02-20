namespace StudentAttendence.Domain.Entities;

/// <summary>
/// Explicit join entity between a Term and a Student.
/// Each record represents one student enrolled in one term.
/// </summary>
public class TermStudent
{
    public int Id { get; set; }

    public int TermId { get; set; }
    public Term Term { get; set; } = default!;

    public int StudentId { get; set; }
    public Student Student { get; set; } = default!;

    // Subject-group assignments for this student within this term
    public ICollection<TermStudentSubjectGroup> SubjectGroups { get; set; } = new List<TermStudentSubjectGroup>();
}
