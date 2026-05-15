using StudentAttendence.Domain.Entities;
using StudentAttendence.Domain.Enums;

namespace StudentAttendence.Application.Services;

public interface IScheduledLectureService
{
    Task<List<ScheduledLecture>> GetLecturesInRangeAsync(int termId, DateOnly from, DateOnly to);
    Task PostScheduleForTermAsync(int termId);
    Task UpdateLectureStatusAsync(int lectureId, LectureStatus status);
}
