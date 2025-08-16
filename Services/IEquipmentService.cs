using Equipment_Maintenance_Tracker.Models;

namespace Equipment_Maintenance_Tracker.Services;

/// <summary>
/// Interface for equipment data operations
/// </summary>
public interface IEquipmentService
{
    Task<IEnumerable<Equipment>> GetAllEquipmentAsync();
    Task<Equipment?> GetEquipmentByIdAsync(int id);
    Task<IEnumerable<Equipment>> SearchEquipmentAsync(string? searchTerm, EquipmentStatus? status);
    Task<Equipment> CreateEquipmentAsync(Equipment equipment);
    Task<Equipment> UpdateEquipmentAsync(Equipment equipment);
    Task<bool> DeleteEquipmentAsync(int id);
    Task<bool> EquipmentExistsAsync(int id);
}