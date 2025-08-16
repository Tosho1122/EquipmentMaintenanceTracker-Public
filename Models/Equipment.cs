using System.ComponentModel.DataAnnotations;

namespace Equipment_Maintenance_Tracker.Models;

/// <summary>
/// Represents a piece of equipment tracked in the maintenance system
/// </summary>
public class Equipment
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    [Required]
    [StringLength(100)]
    public string Location { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Manufacturer { get; set; }

    [StringLength(50)]
    public string? Model { get; set; }

    [StringLength(50)]
    public string? SerialNumber { get; set; }

    public DateTime InstallationDate { get; set; }

    public EquipmentStatus Status { get; set; } = EquipmentStatus.Operational;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public DateTime? LastMaintenanceDate { get; set; }

    public DateTime? NextMaintenanceDate { get; set; }

    // Related work orders for this equipment
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}

/// <summary>
/// Current operational status of equipment
/// </summary>
public enum EquipmentStatus
{
    Operational,
    MaintenanceRequired,
    OutOfService,
    Decommissioned
}