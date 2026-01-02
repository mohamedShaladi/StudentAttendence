using System.ComponentModel.DataAnnotations;

namespace StudentAttendence.Domain.Enums;

public enum GroupName
{
    [Display(Name = "المجموعة أ")]
    المجموعة_أ = 1,

    [Display(Name = "المجموعة ب")]
    المجموعة_ب = 2,

    [Display(Name = "المجموعة ج")]
    المجموعة_ج = 3
}

