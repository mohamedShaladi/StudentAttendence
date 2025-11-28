using System.ComponentModel.DataAnnotations;
using StudentAttendence.Domain.Enums;

namespace StudentAttendence.Domain.Entities;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "الاسم الأول مطلوب")]
    [StringLength(100, ErrorMessage = "الاسم الأول يجب ألا يتجاوز 100 حرف")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "اسم العائلة مطلوب")]
    [StringLength(100, ErrorMessage = "اسم العائلة يجب ألا يتجاوز 100 حرف")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الطالب مطلوب")]
    [StringLength(50, ErrorMessage = "رقم الطالب يجب ألا يتجاوز 50 حرف")]
    public string StudentNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
    [StringLength(200, ErrorMessage = "البريد الإلكتروني يجب ألا يتجاوز 200 حرف")]
    public string Email { get; set; } = string.Empty;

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

    public string FullName => $"{FirstName} {LastName}";
}

