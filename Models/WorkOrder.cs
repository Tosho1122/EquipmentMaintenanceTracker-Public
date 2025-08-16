using System.ComponentModel.DataAnnotations;

namespace Equipment_Maintenance_Tracker.Models;

/// <summary>
/// Represents a maintenance work order for equipment
/// </summary>
public class WorkOrder
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public WorkOrderType Type { get; set; }

    public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;

    public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Open;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public DateTime? ScheduledDate { get; set; }

    public DateTime? CompletedDate { get; set; }

    [StringLength(100)]
    public string? AssignedTo { get; set; }

    [StringLength(500)]
    public string? CompletionNotes { get; set; }

    public decimal? EstimatedCost { get; set; }

    public decimal? ActualCost { get; set; }

    public int EquipmentId { get; set; }
    // Navigation property to associated equipment
    public Equipment Equipment { get; set; } = null!;
}

/// <summary>
/// Type of maintenance work being performed
/// </summary>
public enum WorkOrderType
{
    Preventive,
    Corrective,
    Emergency,
    Inspection,
    Calibration
}

/// <summary>
/// Priority level for work order completion
/// </summary>
public enum WorkOrderPriority
{
    Low,
    Medium,
    High,
    Critical
}

/// <summary>
/// Current status of the work order
/// </summary>
public enum WorkOrderStatus
{
    Open,
    InProgress,
    OnHold,
    Completed,
    Cancelled
}