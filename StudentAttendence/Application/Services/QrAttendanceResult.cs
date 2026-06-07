namespace StudentAttendence.Application.Services;

public class QrAttendanceResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public string? SubjectName { get; set; }
    public bool AlreadyAttended { get; set; }
}
