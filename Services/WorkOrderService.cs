using Equipment_Maintenance_Tracker.Data;
using Equipment_Maintenance_Tracker.Models;
using Microsoft.EntityFrameworkCore;

namespace Equipment_Maintenance_Tracker.Services;

/// <summary>
/// Service for managing work order data operations
/// </summary>
public class WorkOrderService : IWorkOrderService
{
    private readonly MaintenanceDbContext _context;

    public WorkOrderService(MaintenanceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WorkOrder>> GetAllWorkOrdersAsync()
    {
        return await _context.WorkOrders
            .Include(w => w.Equipment)
            .OrderByDescending(w => w.CreatedDate)
            .ToListAsync();
    }

    public async Task<WorkOrder?> GetWorkOrderByIdAsync(int id)
    {
        return await _context.WorkOrders
            .Include(w => w.Equipment)
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<IEnumerable<WorkOrder>> GetWorkOrdersByEquipmentIdAsync(int equipmentId)
    {
        return await _context.WorkOrders
            .Include(w => w.Equipment)
            .Where(w => w.EquipmentId == equipmentId)
            .OrderByDescending(w => w.CreatedDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<WorkOrder>> SearchWorkOrdersAsync(string? searchTerm, WorkOrderStatus? status, WorkOrderPriority? priority, int? equipmentId)
    {
        var query = _context.WorkOrders.Include(w => w.Equipment).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(w => w.Title.Contains(searchTerm) ||
                                   (w.Description != null && w.Description.Contains(searchTerm)) ||
                                   (w.AssignedTo != null && w.AssignedTo.Contains(searchTerm)) ||
                                   w.Equipment.Name.Contains(searchTerm));
        }

        if (status.HasValue)
        {
            query = query.Where(w => w.Status == status.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(w => w.Priority == priority.Value);
        }

        if (equipmentId.HasValue)
        {
            query = query.Where(w => w.EquipmentId == equipmentId.Value);
        }

        return await query.OrderByDescending(w => w.CreatedDate).ToListAsync();
    }

    public async Task<WorkOrder> CreateWorkOrderAsync(WorkOrder workOrder)
    {
        workOrder.CreatedDate = DateTime.Now;
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();
        return workOrder;
    }

    public async Task<WorkOrder> UpdateWorkOrderAsync(WorkOrder workOrder)
    {
        // Auto-set completion date when status changes to completed
        if (workOrder.Status == WorkOrderStatus.Completed && workOrder.CompletedDate == null)
        {
            workOrder.CompletedDate = DateTime.Now;
        }
        
        _context.Entry(workOrder).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return workOrder;
    }

    public async Task<bool> DeleteWorkOrderAsync(int id)
    {
        var workOrder = await _context.WorkOrders.FindAsync(id);
        if (workOrder == null)
        {
            return false;
        }

        _context.WorkOrders.Remove(workOrder);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> WorkOrderExistsAsync(int id)
    {
        return await _context.WorkOrders.AnyAsync(w => w.Id == id);
    }

    public async Task<IEnumerable<WorkOrder>> GetOverdueWorkOrdersAsync()
    {
        return await _context.WorkOrders
            .Include(w => w.Equipment)
            .Where(w => w.ScheduledDate.HasValue && 
                       w.ScheduledDate < DateTime.Now && 
                       w.Status != WorkOrderStatus.Completed && 
                       w.Status != WorkOrderStatus.Cancelled)
            .OrderBy(w => w.ScheduledDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<WorkOrder>> GetWorkOrdersByStatusAsync(WorkOrderStatus status)
    {
        return await _context.WorkOrders
            .Include(w => w.Equipment)
            .Where(w => w.Status == status)
            .OrderByDescending(w => w.CreatedDate)
            .ToListAsync();
    }

    public async Task<int> GetWorkOrderCountByEquipmentIdAsync(int equipmentId)
    {
        return await _context.WorkOrders
            .CountAsync(w => w.EquipmentId == equipmentId);
    }
}