namespace StudentAttendence.Application.Services;

public class ScheduleApprovalResult
{
    public bool RegeneratedFullTerm { get; set; }
    public int LecturesCreated { get; set; }
    public string Message { get; set; } = string.Empty;
}
