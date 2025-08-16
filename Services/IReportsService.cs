using Equipment_Maintenance_Tracker.Models;

namespace Equipment_Maintenance_Tracker.Services;

/// <summary>
/// Interface for reports and analytics operations
/// </summary>
public interface IReportsService
{
    Task<DashboardData> GetDashboardDataAsync();
    Task<IEnumerable<MonthlyWorkOrderData>> GetMonthlyWorkOrderTrendsAsync(int months = 12);
    Task<CostAnalysisData> GetCostAnalysisAsync();
    Task<IEnumerable<EquipmentMaintenanceData>> GetEquipmentMaintenanceOverviewAsync();
}