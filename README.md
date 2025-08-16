# Equipment Maintenance Tracker

A comprehensive web application for tracking equipment maintenance schedules, work orders, and asset management built with ASP.NET Core and Blazor Server.

## Features

- **Equipment Management**: Track equipment inventory with detailed information including location, manufacturer, model, and maintenance schedules
- **Work Order System**: Create, assign, and track maintenance work orders with different types (Preventive, Corrective, Emergency, Inspection, Calibration)
- **Dashboard & Reports**: Real-time analytics and reporting with maintenance metrics, cost analysis, and equipment status overview
- **Status Tracking**: Monitor equipment operational status and maintenance requirements
- **Search & Filter**: Advanced search capabilities across equipment and work orders

## Technology Stack

- **Backend**: ASP.NET Core 8.0
- **Frontend**: Blazor Server
- **Database**: SQL Server with Entity Framework Core
- **UI Framework**: Bootstrap 5
- **Icons**: Bootstrap Icons

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository
2. Update the connection string in `appsettings.json` if needed
3. Run the application:
   ```bash
   dotnet run
   ```
4. The database will be automatically created and seeded with sample data on first run

### Database Setup

The application uses Entity Framework Code First migrations. The database is automatically created and seeded with sample equipment and work orders when the application starts.

## Project Structure

- **Models**: Entity models for Equipment, WorkOrder, and reporting data
- **Data**: DbContext and seed data configuration
- **Services**: Business logic layer with interfaces and implementations
- **Components**: Blazor pages and components for the UI
- **Migrations**: Entity Framework database migrations

## Key Entities

### Equipment
- Basic information (Name, Description, Location)
- Manufacturer details (Manufacturer, Model, Serial Number)
- Maintenance tracking (Installation Date, Last/Next Maintenance)
- Status management (Operational, Maintenance Required, Out of Service, Decommissioned)

### Work Order
- Work details (Title, Description, Type, Priority)
- Scheduling (Created Date, Scheduled Date, Completed Date)
- Assignment and completion tracking
- Cost tracking (Estimated vs Actual costs)
- Equipment association

## Usage

1. **View Dashboard**: Get an overview of all equipment and work order metrics
2. **Manage Equipment**: Add, edit, and track equipment in your inventory
3. **Create Work Orders**: Schedule maintenance tasks and track their completion
4. **Generate Reports**: Analyze maintenance trends, costs, and equipment performance

## Sample Data

The application includes comprehensive sample data with:
- 14 pieces of equipment across different categories (HVAC, generators, elevators, etc.)
- 15 work orders in various states (completed, in progress, open, overdue)
- Realistic maintenance schedules and cost data