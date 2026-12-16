using StudentAttendence.Domain.Entities;
using StudentAttendence.Domain.Enums;

namespace StudentAttendence.Application.Services;

public interface IScheduledLectureService
{
    Task<List<ScheduledLecture>> GetLecturesInRangeAsync(int termId, DateOnly from, DateOnly to);
    Task<List<ScheduledLecture>> GetLecturesForFacultyInRangeAsync(int termId, int facultyMemberId, DateOnly from, DateOnly to);
    Task<ScheduleApprovalResult> ApproveScheduleForTermAsync(int termId, DateOnly approveFromDate);
    Task InvalidateSchedulePostingAsync(int termId);
    Task UpdateLectureStatusAsync(int lectureId, LectureStatus status);
    Task<FacultyLectureDetailDto?> GetFacultyLectureDetailAsync(int lectureId, int facultyMemberId);
    Task<FacultyLectureDetailDto?> GetLectureDetailAsync(int lectureId);
    Task MarkLectureAsCompletedAsync(int lectureId, int facultyMemberId);
    Task MarkLectureAsCompletedAsync(int lectureId);
    Task SetLectureAttendanceAsync(int attendanceId, bool attended, int facultyMemberId);
    Task SetLectureAttendanceAsync(int attendanceId, bool attended);
    Task<QrAttendanceResult> RecordAttendanceByQrAsync(int studentId, string qrPayload);
    /// <summary>Creates attendance rows for an enrollment on all existing lectures of the term group.</summary>
    Task EnsureAttendanceForEnrollmentAsync(int termStudentSubjectGroupId, int termGroupId);
    Task<List<StudentTermOptionDto>> GetStudentTermsAsync(int studentId);
    Task<StudentAttendanceSummaryDto> GetStudentAttendanceAsync(int studentId, int termId);
}
