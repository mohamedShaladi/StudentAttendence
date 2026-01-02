using StudentAttendence.Domain.Entities;

namespace StudentAttendence.Domain.Entities;

// مادة داخل ترم (Offering)
public class SubjectTerm
{
    public int Id { get; set; }

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = default!;

    public int TermId { get; set; }
    public Term Term { get; set; } = default!;

    public ICollection<TermGroup> Groups { get; set; } = new List<TermGroup>();
}

