using Equipment_Maintenance_Tracker.Data;
using Equipment_Maintenance_Tracker.Models;
using Microsoft.EntityFrameworkCore;

namespace Equipment_Maintenance_Tracker.Services;

/// <summary>
/// Service for generating maintenance reports and analytics
/// </summary>
public class ReportsService : IReportsService
{
    private readonly MaintenanceDbContext _context;

    public ReportsService(MaintenanceDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardData> GetDashboardDataAsync()
    {
        // Load all data in one go to avoid concurrency issues
        var equipment = await _context.Equipment.ToListAsync();
        var workOrders = await _context.WorkOrders
            .Include(w => w.Equipment)
            .ToListAsync();
        var now = DateTime.Now;

        var completedWorkOrders = workOrders.Where(w => w.Status == WorkOrderStatus.Completed).ToList();
        
        // Calculate metrics
        var metrics = new DashboardMetrics
        {
            TotalEquipment = equipment.Count,
            OperationalEquipment = equipment.Count(e => e.Status == EquipmentStatus.Operational),
            EquipmentRequiringMaintenance = equipment.Count(e => e.Status == EquipmentStatus.MaintenanceRequired),
            OutOfServiceEquipment = equipment.Count(e => e.Status == EquipmentStatus.OutOfService),
            
            TotalWorkOrders = workOrders.Count,
            OpenWorkOrders = workOrders.Count(w => w.Status == WorkOrderStatus.Open),
            InProgressWorkOrders = workOrders.Count(w => w.Status == WorkOrderStatus.InProgress),
            CompletedWorkOrders = workOrders.Count(w => w.Status == WorkOrderStatus.Completed),
            OverdueWorkOrders = workOrders.Count(w => w.ScheduledDate.HasValue && w.ScheduledDate < now && 
                                                     w.Status != WorkOrderStatus.Completed && w.Status != WorkOrderStatus.Cancelled),
            
            TotalEstimatedCost = workOrders.Sum(w => w.EstimatedCost ?? 0),
            TotalActualCost = workOrders.Sum(w => w.ActualCost ?? 0),
            AverageCostPerWorkOrder = workOrders.Count > 0 ? workOrders.Average(w => w.ActualCost ?? w.EstimatedCost ?? 0) : 0,
            
            WorkOrdersCompletedThisMonth = completedWorkOrders.Count(w => w.CompletedDate?.Month == now.Month && w.CompletedDate?.Year == now.Year)
        };

        if (completedWorkOrders.Any())
        {
            var completionTimes = completedWorkOrders
                .Where(w => w.CompletedDate.HasValue)
                .Select(w => (w.CompletedDate!.Value - w.CreatedDate).TotalDays);
            
            metrics.AverageCompletionTimeInDays = completionTimes.Any() ? completionTimes.Average() : 0;
        }

        // Calculate equipment status distribution
        var equipmentStatusData = Enum.GetValues<EquipmentStatus>()
            .Select(status => new EquipmentStatusData
            {
                Status = status,
                Count = equipment.Count(e => e.Status == status),
                Percentage = equipment.Count > 0 ? (double)equipment.Count(e => e.Status == status) / equipment.Count * 100 : 0
            })
            .Where(data => data.Count > 0);

        // Calculate work order status distribution
        var workOrderStatusData = Enum.GetValues<WorkOrderStatus>()
            .Select(status => new WorkOrderStatusData
            {
                Status = status,
                Count = workOrders.Count(w => w.Status == status),
                Percentage = workOrders.Count > 0 ? (double)workOrders.Count(w => w.Status == status) / workOrders.Count * 100 : 0
            })
            .Where(data => data.Count > 0);

        // Get recent work orders
        var recentWorkOrders = workOrders
            .OrderByDescending(w => w.CreatedDate)
            .Take(10);

        // Get equipment requiring maintenance
        var equipmentRequiringMaintenance = equipment
            .Where(e => e.Status == EquipmentStatus.MaintenanceRequired ||
                       (e.NextMaintenanceDate.HasValue && e.NextMaintenanceDate <= now.AddDays(30)))
            .OrderBy(e => e.NextMaintenanceDate);

        return new DashboardData
        {
            Metrics = metrics,
            EquipmentStatusData = equipmentStatusData,
            WorkOrderStatusData = workOrderStatusData,
            RecentWorkOrders = recentWorkOrders,
            EquipmentRequiringMaintenance = equipmentRequiringMaintenance
        };
    }

    public async Task<IEnumerable<MonthlyWorkOrderData>> GetMonthlyWorkOrderTrendsAsync(int months = 12)
    {
        var cutoffDate = DateTime.Now.AddMonths(-months);
        var workOrders = await _context.WorkOrders
            .Where(w => w.CreatedDate >= cutoffDate)
            .ToListAsync();

        return Enumerable.Range(0, months)
            .Select(i => DateTime.Now.AddMonths(-i))
            .Select(month => new MonthlyWorkOrderData
            {
                Month = new DateTime(month.Year, month.Month, 1),
                Created = workOrders.Count(w => w.CreatedDate.Month == month.Month && w.CreatedDate.Year == month.Year),
                Completed = workOrders.Count(w => w.CompletedDate?.Month == month.Month && w.CompletedDate?.Year == month.Year),
                TotalCost = workOrders
                    .Where(w => w.CreatedDate.Month == month.Month && w.CreatedDate.Year == month.Year)
                    .Sum(w => w.ActualCost ?? w.EstimatedCost ?? 0)
            })
            .OrderBy(d => d.Month);
    }

    public async Task<CostAnalysisData> GetCostAnalysisAsync()
    {
        var workOrders = await _context.WorkOrders.ToListAsync();
        
        var totalEstimated = workOrders.Sum(w => w.EstimatedCost ?? 0);
        var totalActual = workOrders.Sum(w => w.ActualCost ?? 0);
        var variance = totalActual - totalEstimated;

        var costByType = Enum.GetValues<WorkOrderType>()
            .Select(type => 
            {
                var typeOrders = workOrders.Where(w => w.Type == type).ToList();
                var totalCost = typeOrders.Sum(w => w.ActualCost ?? w.EstimatedCost ?? 0);
                return new WorkOrderTypeCostData
                {
                    Type = type,
                    Count = typeOrders.Count,
                    TotalCost = totalCost,
                    AverageCost = typeOrders.Count > 0 ? totalCost / typeOrders.Count : 0
                };
            })
            .Where(data => data.Count > 0);

        return new CostAnalysisData
        {
            TotalEstimatedCost = totalEstimated,
            TotalActualCost = totalActual,
            CostVariance = variance,
            CostVariancePercentage = totalEstimated > 0 ? (double)variance / (double)totalEstimated * 100 : 0,
            AverageCostPerWorkOrder = workOrders.Count > 0 ? workOrders.Average(w => w.ActualCost ?? w.EstimatedCost ?? 0) : 0,
            CostByType = costByType
        };
    }

    public async Task<IEnumerable<EquipmentMaintenanceData>> GetEquipmentMaintenanceOverviewAsync()
    {
        var equipment = await _context.Equipment
            .Include(e => e.WorkOrders)
            .ToListAsync();

        return equipment.Select(e => new EquipmentMaintenanceData
        {
            EquipmentId = e.Id,
            EquipmentName = e.Name,
            Location = e.Location,
            TotalWorkOrders = e.WorkOrders.Count,
            OpenWorkOrders = e.WorkOrders.Count(w => w.Status == WorkOrderStatus.Open || w.Status == WorkOrderStatus.InProgress),
            LastMaintenanceDate = e.LastMaintenanceDate,
            NextMaintenanceDate = e.NextMaintenanceDate,
            DaysUntilNextMaintenance = e.NextMaintenanceDate.HasValue ? 
                (int)(e.NextMaintenanceDate.Value - DateTime.Now).TotalDays : -1,
            TotalMaintenanceCost = e.WorkOrders.Sum(w => w.ActualCost ?? w.EstimatedCost ?? 0)
        });
    }
}