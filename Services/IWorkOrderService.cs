using Equipment_Maintenance_Tracker.Models;

namespace Equipment_Maintenance_Tracker.Services;

/// <summary>
/// Interface for work order data operations
/// </summary>
public interface IWorkOrderService
{
    Task<IEnumerable<WorkOrder>> GetAllWorkOrdersAsync();
    Task<WorkOrder?> GetWorkOrderByIdAsync(int id);
    Task<IEnumerable<WorkOrder>> GetWorkOrdersByEquipmentIdAsync(int equipmentId);
    Task<IEnumerable<WorkOrder>> SearchWorkOrdersAsync(string? searchTerm, WorkOrderStatus? status, WorkOrderPriority? priority, int? equipmentId);
    Task<WorkOrder> CreateWorkOrderAsync(WorkOrder workOrder);
    Task<WorkOrder> UpdateWorkOrderAsync(WorkOrder workOrder);
    Task<bool> DeleteWorkOrderAsync(int id);
    Task<bool> WorkOrderExistsAsync(int id);
    Task<IEnumerable<WorkOrder>> GetOverdueWorkOrdersAsync();
    Task<IEnumerable<WorkOrder>> GetWorkOrdersByStatusAsync(WorkOrderStatus status);
    Task<int> GetWorkOrderCountByEquipmentIdAsync(int equipmentId);
}