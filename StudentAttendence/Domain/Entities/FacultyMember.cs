using System.ComponentModel.DataAnnotations;

namespace StudentAttendence.Domain.Entities;

public class FacultyMember
{
    [Display(Name = "الرقم الاكديمي")]
    [Range(1, int.MaxValue, ErrorMessage = "الرقم الاكديمي مطلوب")]
    public int Id { get; set; }

    [Required(ErrorMessage = "الاسم الكامل مطلوب")]
    [StringLength(200, ErrorMessage = "الاسم الكامل يجب ألا يتجاوز 200 حرف")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
    [StringLength(200, ErrorMessage = "البريد الإلكتروني يجب ألا يتجاوز 200 حرف")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "رقم الهاتف يجب ألا يتجاوز 20 رقم")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "القسم مطلوب")]
    [StringLength(100, ErrorMessage = "القسم يجب ألا يتجاوز 100 حرف")]
    public string Department { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "المنصب يجب ألا يتجاوز 50 حرف")]
    public string Title { get; set; } = string.Empty; // مثل: أستاذ، أستاذ مساعد، محاضر

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public string PasswordHash { get; set; } = string.Empty;
    public bool MustChangePassword { get; set; } = true;
}

