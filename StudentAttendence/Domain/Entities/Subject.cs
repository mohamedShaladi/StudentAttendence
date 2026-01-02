using System.ComponentModel.DataAnnotations;

namespace StudentAttendence.Domain.Entities;

public class Subject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "رمز المادة مطلوب")]
    [StringLength(50, ErrorMessage = "رمز المادة يجب ألا يتجاوز 50 حرف")]
    public string Symbol { get; set; } = string.Empty;

    [Required(ErrorMessage = "اسم المادة مطلوب")]
    [StringLength(200, ErrorMessage = "اسم المادة يجب ألا يتجاوز 200 حرف")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "عدد الوحدات الدراسية مطلوب")]
    [Range(1, 5, ErrorMessage = "عدد الوحدات الدراسية لا يتجاوز 5")]
    public int Units { get; set; }

    [Required(ErrorMessage = "عدد الساعات الاسبوعية مطلوب")]
    [Range(1, 40, ErrorMessage = "عدد الساعات الاسبوعية يجب أن يكون بين 1 و 40")]
    public int WeeklyHours { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // علاقات
    public ICollection<SubjectTerm> SubjectTerms { get; set; } = new List<SubjectTerm>();
}

