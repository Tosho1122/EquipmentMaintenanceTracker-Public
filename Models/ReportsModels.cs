namespace Equipment_Maintenance_Tracker.Models;

/// <summary>
/// Contains all data needed for the dashboard view
/// </summary>
public class DashboardData
{
    public DashboardMetrics Metrics { get; set; } = new();
    public IEnumerable<EquipmentStatusData> EquipmentStatusData { get; set; } = new List<EquipmentStatusData>();
    public IEnumerable<WorkOrderStatusData> WorkOrderStatusData { get; set; } = new List<WorkOrderStatusData>();
    public IEnumerable<WorkOrder> RecentWorkOrders { get; set; } = new List<WorkOrder>();
    public IEnumerable<Equipment> EquipmentRequiringMaintenance { get; set; } = new List<Equipment>();
}

/// <summary>
/// Key performance indicators for maintenance operations
/// </summary>
public class DashboardMetrics
{
    public int TotalEquipment { get; set; }
    public int OperationalEquipment { get; set; }
    public int EquipmentRequiringMaintenance { get; set; }
    public int OutOfServiceEquipment { get; set; }
    
    public int TotalWorkOrders { get; set; }
    public int OpenWorkOrders { get; set; }
    public int InProgressWorkOrders { get; set; }
    public int CompletedWorkOrders { get; set; }
    public int OverdueWorkOrders { get; set; }
    
    public decimal TotalEstimatedCost { get; set; }
    public decimal TotalActualCost { get; set; }
    public decimal AverageCostPerWorkOrder { get; set; }
    
    public double AverageCompletionTimeInDays { get; set; }
    public int WorkOrdersCompletedThisMonth { get; set; }
}

/// <summary>
/// Equipment count grouped by status for reporting
/// </summary>
public class EquipmentStatusData
{
    public EquipmentStatus Status { get; set; }
    public int Count { get; set; }
    public double Percentage { get; set; }
}

/// <summary>
/// Work order count grouped by status for reporting
/// </summary>
public class WorkOrderStatusData
{
    public WorkOrderStatus Status { get; set; }
    public int Count { get; set; }
    public double Percentage { get; set; }
}

public class MonthlyWorkOrderData
{
    public DateTime Month { get; set; }
    public int Created { get; set; }
    public int Completed { get; set; }
    public decimal TotalCost { get; set; }
}

/// <summary>
/// Financial analysis data for maintenance costs
/// </summary>
public class CostAnalysisData
{
    public decimal TotalEstimatedCost { get; set; }
    public decimal TotalActualCost { get; set; }
    public decimal CostVariance { get; set; }
    public double CostVariancePercentage { get; set; }
    public decimal AverageCostPerWorkOrder { get; set; }
    public IEnumerable<WorkOrderTypeCostData> CostByType { get; set; } = new List<WorkOrderTypeCostData>();
}

public class WorkOrderTypeCostData
{
    public WorkOrderType Type { get; set; }
    public decimal TotalCost { get; set; }
    public int Count { get; set; }
    public decimal AverageCost { get; set; }
}

public class EquipmentMaintenanceData
{
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int TotalWorkOrders { get; set; }
    public int OpenWorkOrders { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public int DaysUntilNextMaintenance { get; set; }
    public decimal TotalMaintenanceCost { get; set; }
}