# Equipment Maintenance Tracker - 1 Week Project Specification

## Project Overview
A simplified Blazor Server web application demonstrating core maintenance tracking functionality. Focus on clean code, essential features, and professional presentation.

## Simplified Requirements

### Core Features (MVP Only)
- **Equipment List**: View and manage equipment catalog
- **Work Orders**: Create and track maintenance tasks
- **Simple Dashboard**: Key metrics and overdue items
- **Basic Search**: Find equipment and work orders

### Data Models (Simplified)
```
Equipment
- Id, Name, Location, Status (Active/Inactive)

WorkOrder  
- Id, EquipmentId, Title, Priority (Low/Medium/High), 
  Status (Open/InProgress/Completed), CreatedDate, DueDate, Notes
```

## Technology Stack
- Blazor Server + Bootstrap 5
- Entity Framework Core + SQL Server LocalDB
- No authentication (focus on core functionality)

---

# 1-Week Implementation Plan

## Day 1-2: Foundation (Weekend/Start)
**Goal**: Basic project setup and Equipment management

### Tasks:
- [ ] Create Blazor Server project
- [ ] Set up EF models and DbContext
- [ ] Create database with sample data
- [ ] Build Equipment pages (List, Create, Edit)
- [ ] Basic responsive layout

**Output**: Working equipment CRUD operations

## Day 3-4: Work Orders (Mid-week)
**Goal**: Core work order functionality

### Tasks:
- [ ] Create Work Order CRUD pages
- [ ] Implement status dropdown and updates
- [ ] Add equipment selection dropdown
- [ ] Basic validation and error handling
- [ ] Link work orders to equipment

**Output**: Complete work order management

## Day 5-6: Dashboard & Polish (End week)
**Goal**: Dashboard and user experience

### Tasks:
- [ ] Create dashboard with metrics (total equipment, open work orders, overdue items)
- [ ] Add search functionality
- [ ] Improve UI styling and responsiveness
- [ ] Add sample data for demo
- [ ] Basic error handling

**Output**: Functional maintenance tracker with dashboard

## Day 7: Documentation & Demo Prep
**Goal**: Portfolio ready

### Tasks:
- [ ] Code cleanup and comments
- [ ] Write README with setup instructions
- [ ] Prepare demo scenarios
- [ ] Screenshot key features
- [ ] Test on different screen sizes

**Output**: Portfolio-ready project

## Success Criteria (1 Week)
✅ Equipment and Work Order CRUD operations  
✅ Status tracking workflow  
✅ Simple dashboard with key metrics  
✅ Responsive design  
✅ Clean, professional code  
✅ Demo-ready with sample data  
✅ GitHub repository with documentation  

## Features to Skip (Can mention as "future enhancements")
- User authentication
- Complex reporting
- Maintenance scheduling/recurring tasks
- File uploads
- Advanced filtering
- Email notifications

## Notes
This focused approach gives you a solid, demonstrable application that shows all the key skills Canadian Natural is looking for while being completely achievable in one week!