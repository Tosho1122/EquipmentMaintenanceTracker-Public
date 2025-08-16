using Equipment_Maintenance_Tracker.Data;
using Equipment_Maintenance_Tracker.Models;
using Microsoft.EntityFrameworkCore;

namespace Equipment_Maintenance_Tracker.Services;

/// <summary>
/// Service for managing equipment data operations
/// </summary>
public class EquipmentService : IEquipmentService
{
    private readonly MaintenanceDbContext _context;

    public EquipmentService(MaintenanceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Equipment>> GetAllEquipmentAsync()
    {
        return await _context.Equipment
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<Equipment?> GetEquipmentByIdAsync(int id)
    {
        return await _context.Equipment
            .Include(e => e.WorkOrders)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<Equipment>> SearchEquipmentAsync(string? searchTerm, EquipmentStatus? status)
    {
        var query = _context.Equipment.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(e => e.Name.Contains(searchTerm) || 
                                   e.Location.Contains(searchTerm) ||
                                   (e.Description != null && e.Description.Contains(searchTerm)));
        }

        if (status.HasValue)
        {
            query = query.Where(e => e.Status == status.Value);
        }

        return await query.OrderBy(e => e.Name).ToListAsync();
    }

    public async Task<Equipment> CreateEquipmentAsync(Equipment equipment)
    {
        equipment.CreatedDate = DateTime.Now;
        _context.Equipment.Add(equipment);
        await _context.SaveChangesAsync();
        return equipment;
    }

    public async Task<Equipment> UpdateEquipmentAsync(Equipment equipment)
    {
        _context.Entry(equipment).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return equipment;
    }

    public async Task<bool> DeleteEquipmentAsync(int id)
    {
        var equipment = await _context.Equipment.FindAsync(id);
        if (equipment == null)
        {
            return false;
        }

        _context.Equipment.Remove(equipment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EquipmentExistsAsync(int id)
    {
        return await _context.Equipment.AnyAsync(e => e.Id == id);
    }
}