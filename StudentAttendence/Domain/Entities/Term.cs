using System.ComponentModel.DataAnnotations;
using StudentAttendence.Domain.Enums;

namespace StudentAttendence.Domain.Entities;

public class Term
{
    public int Id { get; set; }

    [Required(ErrorMessage = "سنة البداية مطلوبة")]
    [Range(2000, 2100, ErrorMessage = "سنة البداية غير صحيحة")]
    public int BeginYear { get; set; }

    [Required(ErrorMessage = "سنة النهاية مطلوبة")]
    public int EndYear { get; set; }

    [Required(ErrorMessage = "نوع الفصل مطلوب")]
    public TermType TermType { get; set; } = TermType.خريف;

    // يتم توليده تلقائياً من النظام (مثل 2526-1 أو 2526-2)
    [StringLength(10, ErrorMessage = "كود الترم يجب ألا يتجاوز 10 أحرف")]
    public string Code { get; set; } = string.Empty;

    [Display(Name = "تاريخ بداية الفصل")]
    public DateTime? StartAt { get; set; }

    [Display(Name = "تاريخ نهاية الفصل")]
    public DateTime? EndAt { get; set; }

    /// <summary>بعد اعتماد الجدول تُنشأ محاضرات ScheduledLecture؛ يُعاد إلى false عند أي تعديل على TermGroupSchedule.</summary>
    public bool SchedulePosted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // علاقات
    public ICollection<TermStudent> TermStudents { get; set; } = new List<TermStudent>();
    public ICollection<SubjectTerm> SubjectTerms { get; set; } = new List<SubjectTerm>();
    public ICollection<ScheduledLecture> ScheduledLectures { get; set; } = new List<ScheduledLecture>();
}

