namespace StudentAttendence.Domain.Entities;

/// <summary>
/// Assigns a TermStudent to a specific TermGroup for a given subject in the term.
/// One record per (TermStudent, SubjectTerm) — a student is in exactly one group per subject.
/// </summary>
public class TermStudentSubjectGroup
{
    public int Id { get; set; }

    public int TermStudentId { get; set; }
    public TermStudent TermStudent { get; set; } = default!;

    public int TermGroupId { get; set; }
    public TermGroup TermGroup { get; set; } = default!;
}
