using System.ComponentModel.DataAnnotations;
using StudentAttendence.Domain.Enums;

namespace StudentAttendence.Domain.Entities;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "الاسم الكامل مطلوب")]
    [StringLength(200, ErrorMessage = "الاسم الكامل يجب ألا يتجاوز 200 حرف")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الطالب مطلوب")]
    [StringLength(50, ErrorMessage = "رقم الطالب يجب ألا يتجاوز 50 حرف")]
    public string StudentNumber { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
    [StringLength(200, ErrorMessage = "البريد الإلكتروني يجب ألا يتجاوز 200 حرف")]
    public string? Email { get; set; }

    [StringLength(20, ErrorMessage = "رقم الهاتف يجب ألا يتجاوز 20 رقم")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "القسم مطلوب")]
    [StringLength(100, ErrorMessage = "القسم يجب ألا يتجاوز 100 حرف")]
    public string Department { get; set; } = string.Empty;

    [Required(ErrorMessage = "حالة الدراسة مطلوبة")]
    public StudyStatus StudyStatus { get; set; } = StudyStatus.مستمر;

    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public string PasswordHash { get; set; } = string.Empty;
    public bool MustChangePassword { get; set; } = true;

    // علاقات
    public ICollection<TermStudent> TermStudents { get; set; } = new List<TermStudent>();
}

