using CRM.API.DTOs.Dashboard;

namespace CRM.API.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardResponseDto> GetDashboardDataAsync(int userId, string role);
    }
}
