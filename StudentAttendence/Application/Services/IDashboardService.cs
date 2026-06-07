namespace StudentAttendence.Application.Services;

public interface IDashboardService
{
    Task<AdminDashboardDto> GetAdminDashboardAsync();
    Task<DailyDashboardChartsDto> GetDailyChartsAsync(DateOnly date);
}
