using Equipment_Maintenance_Tracker.Models;

namespace Equipment_Maintenance_Tracker.Data;

/// <summary>
/// Seeds database with sample equipment and work order data
/// </summary>
public static class SeedData
{
    public static void Initialize(MaintenanceDbContext context)
    {
        if (context.Equipment.Any())
        {
            return; // Database has been seeded
        }

        var equipment = new List<Equipment>
        {
            new Equipment
            {
                Name = "HVAC Unit A1",
                Description = "Main building air conditioning unit",
                Location = "Building A - Roof",
                Manufacturer = "Carrier",
                Model = "50TC-A06",
                SerialNumber = "CAR123456",
                InstallationDate = new DateTime(2020, 3, 15),
                Status = EquipmentStatus.Operational,
                LastMaintenanceDate = new DateTime(2024, 6, 1),
                NextMaintenanceDate = new DateTime(2024, 12, 1)
            },
            new Equipment
            {
                Name = "Generator G1",
                Description = "Emergency backup generator",
                Location = "Building B - Basement",
                Manufacturer = "Caterpillar",
                Model = "C18",
                SerialNumber = "CAT789012",
                InstallationDate = new DateTime(2019, 8, 22),
                Status = EquipmentStatus.Operational,
                LastMaintenanceDate = new DateTime(2024, 5, 15),
                NextMaintenanceDate = new DateTime(2024, 11, 15)
            },
            new Equipment
            {
                Name = "Elevator E1",
                Description = "Main passenger elevator",
                Location = "Building A - Central",
                Manufacturer = "Otis",
                Model = "Gen2",
                SerialNumber = "OTIS345678",
                InstallationDate = new DateTime(2018, 11, 10),
                Status = EquipmentStatus.MaintenanceRequired,
                LastMaintenanceDate = new DateTime(2024, 4, 20),
                NextMaintenanceDate = new DateTime(2024, 10, 20)
            },
            new Equipment
            {
                Name = "Fire Pump FP1",
                Description = "Main fire suppression pump",
                Location = "Building C - Pump Room",
                Manufacturer = "Grundfos",
                Model = "NK 150-315",
                SerialNumber = "GRU901234",
                InstallationDate = new DateTime(2021, 1, 5),
                Status = EquipmentStatus.Operational,
                LastMaintenanceDate = new DateTime(2024, 7, 10),
                NextMaintenanceDate = new DateTime(2025, 1, 10)
            },
            new Equipment
            {
                Name = "Chiller CH1",
                Description = "Central cooling system chiller",
                Location = "Building A - Mechanical Room",
                Manufacturer = "Trane",
                Model = "RTAA",
                SerialNumber = "TRA567890",
                InstallationDate = new DateTime(2017, 5, 18),
                Status = EquipmentStatus.OutOfService,
                LastMaintenanceDate = new DateTime(2024, 3, 8),
                NextMaintenanceDate = new DateTime(2024, 9, 8)
            },
            new Equipment
            {
                Name = "Boiler B1",
                Description = "Main building heating boiler",
                Location = "Building A - Boiler Room",
                Manufacturer = "Viessmann",
                Model = "Vitocrossal 300",
                SerialNumber = "VIE123789",
                InstallationDate = new DateTime(2019, 9, 12),
                Status = EquipmentStatus.Operational,
                LastMaintenanceDate = new DateTime(2024, 7, 22),
                NextMaintenanceDate = new DateTime(2024, 10, 22)
            },
            new Equipment
            {
                Name = "Compressor C1",
                Description = "Industrial air compressor",
                Location = "Building B - Workshop",
                Manufacturer = "Atlas Copco",
                Model = "GA 30",
                SerialNumber = "ATL456123",
                InstallationDate = new DateTime(2020, 6, 8),
                Status = EquipmentStatus.MaintenanceRequired,
                LastMaintenanceDate = new DateTime(2024, 5, 30),
                NextMaintenanceDate = new DateTime(2024, 8, 30)
            },
            new Equipment
            {
                Name = "UPS Unit U1",
                Description = "Uninterruptible power supply for server room",
                Location = "Building C - IT Room",
                Manufacturer = "APC",
                Model = "Smart-UPS RT",
                SerialNumber = "APC789456",
                InstallationDate = new DateTime(2021, 4, 14),
                Status = EquipmentStatus.Operational,
                LastMaintenanceDate = new DateTime(2024, 6, 18),
                NextMaintenanceDate = new DateTime(2024, 12, 18)
            },
            new Equipment
            {
                Name = "Conveyor Belt CB1",
                Description = "Main production line conveyor",
                Location = "Building D - Production Floor",
                Manufacturer = "Dorner",
                Model = "2200 Series",
                SerialNumber = "DOR321654",
                InstallationDate = new DateTime(2018, 2, 26),
                Status = EquipmentStatus.Operational,
                LastMaintenanceDate = new DateTime(2024, 7, 5),
                NextMaintenanceDate = new DateTime(2024, 10, 5)
            },
            new Equipment
            {
                Name = "Crane CR1",
                Description = "Overhead bridge crane 10-ton capacity",
                Location = "Building D - High Bay",
                Manufacturer = "Konecranes",
                Model = "CXT",
                SerialNumber = "KON987321",
                InstallationDate = new DateTime(2016, 11, 3),
                Status = EquipmentStatus.MaintenanceRequired,
                LastMaintenanceDate = new DateTime(2024, 4, 12),
                NextMaintenanceDate = new DateTime(2024, 8, 12)
            },
            new Equipment
            {
                Name = "Packaging Machine PM1",
                Description = "Automated packaging and sealing machine",
                Location = "Building D - Packaging Area",
                Manufacturer = "Bosch",
                Model = "SVE 2532 D",
                SerialNumber = "BSH654987",
                InstallationDate = new DateTime(2022, 1, 18),
                Status = EquipmentStatus.Operational,
                LastMaintenanceDate = new DateTime(2024, 8, 1),
                NextMaintenanceDate = new DateTime(2024, 11, 1)
            },
            new Equipment
            {
                Name = "Water Treatment WT1",
                Description = "Industrial water treatment and filtration system",
                Location = "Building C - Utility Room",
                Manufacturer = "Culligan",
                Model = "Aqua-Cleer",
                SerialNumber = "CUL741852",
                InstallationDate = new DateTime(2020, 10, 7),
                Status = EquipmentStatus.Operational,
                LastMaintenanceDate = new DateTime(2024, 7, 15),
                NextMaintenanceDate = new DateTime(2024, 10, 15)
            },
            new Equipment
            {
                Name = "Security System SS1",
                Description = "Building access control and monitoring system",
                Location = "Building A - Security Office",
                Manufacturer = "Honeywell",
                Model = "Pro-Watch",
                SerialNumber = "HON159753",
                InstallationDate = new DateTime(2021, 8, 25),
                Status = EquipmentStatus.Operational,
                LastMaintenanceDate = new DateTime(2024, 6, 30),
                NextMaintenanceDate = new DateTime(2024, 12, 30)
            },
            new Equipment
            {
                Name = "Loading Dock LD1",
                Description = "Hydraulic loading dock leveler",
                Location = "Building B - Loading Bay",
                Manufacturer = "Kelley",
                Model = "Air-Powered",
                SerialNumber = "KEL369258",
                InstallationDate = new DateTime(2019, 3, 20),
                Status = EquipmentStatus.Decommissioned,
                LastMaintenanceDate = new DateTime(2024, 2, 14),
                NextMaintenanceDate = null
            }
        };

        context.Equipment.AddRange(equipment);
        context.SaveChanges();

        // Add some sample work orders
        var workOrders = new List<WorkOrder>
        {
            new WorkOrder
            {
                Title = "Quarterly HVAC Inspection",
                Description = "Routine quarterly inspection and filter replacement",
                Type = WorkOrderType.Preventive,
                Priority = WorkOrderPriority.Medium,
                Status = WorkOrderStatus.Completed,
                CreatedDate = new DateTime(2024, 6, 1),
                ScheduledDate = new DateTime(2024, 6, 5),
                CompletedDate = new DateTime(2024, 6, 5),
                AssignedTo = "John Smith",
                CompletionNotes = "All filters replaced, system running normally",
                EstimatedCost = 150.00m,
                ActualCost = 145.00m,
                EquipmentId = equipment[0].Id
            },
            new WorkOrder
            {
                Title = "Elevator Cable Inspection",
                Description = "Annual safety inspection of elevator cables and mechanisms",
                Type = WorkOrderType.Inspection,
                Priority = WorkOrderPriority.High,
                Status = WorkOrderStatus.Open,
                CreatedDate = new DateTime(2024, 8, 10),
                ScheduledDate = new DateTime(2024, 8, 20),
                AssignedTo = "Mike Johnson",
                EstimatedCost = 500.00m,
                EquipmentId = equipment[2].Id
            },
            new WorkOrder
            {
                Title = "Chiller Repair",
                Description = "Compressor failure - requires replacement",
                Type = WorkOrderType.Corrective,
                Priority = WorkOrderPriority.Critical,
                Status = WorkOrderStatus.InProgress,
                CreatedDate = new DateTime(2024, 8, 5),
                ScheduledDate = new DateTime(2024, 8, 15),
                AssignedTo = "Sarah Wilson",
                EstimatedCost = 2500.00m,
                EquipmentId = equipment[4].Id
            },
            new WorkOrder
            {
                Title = "Generator Monthly Test",
                Description = "Monthly load bank test and oil level check",
                Type = WorkOrderType.Preventive,
                Priority = WorkOrderPriority.Medium,
                Status = WorkOrderStatus.Completed,
                CreatedDate = new DateTime(2024, 7, 15),
                ScheduledDate = new DateTime(2024, 7, 20),
                CompletedDate = new DateTime(2024, 7, 20),
                AssignedTo = "Tom Davis",
                CompletionNotes = "Test completed successfully, oil topped off",
                EstimatedCost = 200.00m,
                ActualCost = 185.00m,
                EquipmentId = equipment[1].Id
            },
            new WorkOrder
            {
                Title = "Boiler Annual Inspection",
                Description = "Annual safety inspection and certification",
                Type = WorkOrderType.Inspection,
                Priority = WorkOrderPriority.High,
                Status = WorkOrderStatus.Completed,
                CreatedDate = new DateTime(2024, 7, 22),
                ScheduledDate = new DateTime(2024, 7, 25),
                CompletedDate = new DateTime(2024, 7, 25),
                AssignedTo = "Mike Johnson",
                CompletionNotes = "Passed inspection, certification renewed",
                EstimatedCost = 350.00m,
                ActualCost = 325.00m,
                EquipmentId = equipment[5].Id
            },
            new WorkOrder
            {
                Title = "Compressor Belt Replacement",
                Description = "Replace worn drive belt and check alignment",
                Type = WorkOrderType.Corrective,
                Priority = WorkOrderPriority.Medium,
                Status = WorkOrderStatus.Open,
                CreatedDate = new DateTime(2024, 8, 12),
                ScheduledDate = new DateTime(2024, 8, 25),
                AssignedTo = "John Smith",
                EstimatedCost = 75.00m,
                EquipmentId = equipment[6].Id
            },
            new WorkOrder
            {
                Title = "UPS Battery Test",
                Description = "Quarterly battery capacity test and health check",
                Type = WorkOrderType.Preventive,
                Priority = WorkOrderPriority.Low,
                Status = WorkOrderStatus.Completed,
                CreatedDate = new DateTime(2024, 6, 18),
                ScheduledDate = new DateTime(2024, 6, 20),
                CompletedDate = new DateTime(2024, 6, 20),
                AssignedTo = "Alex Chen",
                CompletionNotes = "All batteries tested within acceptable range",
                EstimatedCost = 100.00m,
                ActualCost = 95.00m,
                EquipmentId = equipment[7].Id
            },
            new WorkOrder
            {
                Title = "Conveyor Lubrication",
                Description = "Lubricate bearings and check belt tension",
                Type = WorkOrderType.Preventive,
                Priority = WorkOrderPriority.Low,
                Status = WorkOrderStatus.InProgress,
                CreatedDate = new DateTime(2024, 8, 10),
                ScheduledDate = new DateTime(2024, 8, 18),
                AssignedTo = "Lisa Brown",
                EstimatedCost = 50.00m,
                EquipmentId = equipment[8].Id
            },
            new WorkOrder
            {
                Title = "Crane Safety Inspection",
                Description = "Monthly safety inspection - OVERDUE",
                Type = WorkOrderType.Inspection,
                Priority = WorkOrderPriority.Critical,
                Status = WorkOrderStatus.Open,
                CreatedDate = new DateTime(2024, 7, 1),
                ScheduledDate = new DateTime(2024, 8, 1),
                AssignedTo = "Dave Martinez",
                EstimatedCost = 400.00m,
                EquipmentId = equipment[9].Id
            },
            new WorkOrder
            {
                Title = "Packaging Machine Calibration",
                Description = "Calibrate sensors and weight measurements",
                Type = WorkOrderType.Calibration,
                Priority = WorkOrderPriority.Medium,
                Status = WorkOrderStatus.Completed,
                CreatedDate = new DateTime(2024, 8, 1),
                ScheduledDate = new DateTime(2024, 8, 5),
                CompletedDate = new DateTime(2024, 8, 5),
                AssignedTo = "Emma Wilson",
                CompletionNotes = "Calibration completed, accuracy within spec",
                EstimatedCost = 300.00m,
                ActualCost = 275.00m,
                EquipmentId = equipment[10].Id
            },
            new WorkOrder
            {
                Title = "Water Treatment Filter Change",
                Description = "Replace main filtration cartridges",
                Type = WorkOrderType.Preventive,
                Priority = WorkOrderPriority.Medium,
                Status = WorkOrderStatus.Open,
                CreatedDate = new DateTime(2024, 8, 14),
                ScheduledDate = new DateTime(2024, 8, 20),
                AssignedTo = "Robert Johnson",
                EstimatedCost = 120.00m,
                EquipmentId = equipment[11].Id
            },
            new WorkOrder
            {
                Title = "Security System Software Update",
                Description = "Update firmware and test all access points",
                Type = WorkOrderType.Preventive,
                Priority = WorkOrderPriority.Low,
                Status = WorkOrderStatus.OnHold,
                CreatedDate = new DateTime(2024, 8, 8),
                ScheduledDate = new DateTime(2024, 8, 22),
                AssignedTo = "Kevin Lee",
                EstimatedCost = 0.00m,
                EquipmentId = equipment[12].Id
            },
            new WorkOrder
            {
                Title = "Loading Dock Decommission",
                Description = "Final shutdown and removal documentation",
                Type = WorkOrderType.Corrective,
                Priority = WorkOrderPriority.Low,
                Status = WorkOrderStatus.Cancelled,
                CreatedDate = new DateTime(2024, 7, 30),
                AssignedTo = "Mark Taylor",
                EstimatedCost = 500.00m,
                EquipmentId = equipment[13].Id
            },
            new WorkOrder
            {
                Title = "Fire Pump Weekly Test",
                Description = "Weekly automated test cycle",
                Type = WorkOrderType.Preventive,
                Priority = WorkOrderPriority.High,
                Status = WorkOrderStatus.Completed,
                CreatedDate = new DateTime(2024, 8, 5),
                ScheduledDate = new DateTime(2024, 8, 7),
                CompletedDate = new DateTime(2024, 8, 7),
                AssignedTo = "Tom Davis",
                CompletionNotes = "Test cycle completed successfully",
                EstimatedCost = 25.00m,
                ActualCost = 25.00m,
                EquipmentId = equipment[3].Id
            }
        };

        context.WorkOrders.AddRange(workOrders);
        context.SaveChanges();
    }
}