using Equipment_Maintenance_Tracker.Models;
using Microsoft.EntityFrameworkCore;

namespace Equipment_Maintenance_Tracker.Data;

/// <summary>
/// Database context for equipment maintenance tracking system
/// </summary>
public class MaintenanceDbContext : DbContext
{
    public MaintenanceDbContext(DbContextOptions<MaintenanceDbContext> options) : base(options)
    {
    }

    public DbSet<Equipment> Equipment { get; set; }
    public DbSet<WorkOrder> WorkOrders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Equipment entity relationships and constraints
        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Location).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.Manufacturer).HasMaxLength(50);
            entity.Property(e => e.Model).HasMaxLength(50);
            entity.Property(e => e.SerialNumber).HasMaxLength(50);
            entity.Property(e => e.Status).HasConversion<string>();
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Location);
        });

        // Configure WorkOrder entity relationships and constraints
        modelBuilder.Entity<WorkOrder>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.Property(w => w.Title).IsRequired().HasMaxLength(100);
            entity.Property(w => w.Description).HasMaxLength(500);
            entity.Property(w => w.AssignedTo).HasMaxLength(100);
            entity.Property(w => w.CompletionNotes).HasMaxLength(500);
            entity.Property(w => w.Type).HasConversion<string>();
            entity.Property(w => w.Priority).HasConversion<string>();
            entity.Property(w => w.Status).HasConversion<string>();
            entity.Property(w => w.EstimatedCost).HasColumnType("decimal(18,2)");
            entity.Property(w => w.ActualCost).HasColumnType("decimal(18,2)");
            
            // Configure relationship with Equipment
            entity.HasOne(w => w.Equipment)
                  .WithMany(e => e.WorkOrders)
                  .HasForeignKey(w => w.EquipmentId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
            entity.HasIndex(w => w.EquipmentId);
            entity.HasIndex(w => w.Status);
            entity.HasIndex(w => w.CreatedDate);
        });
    }
}