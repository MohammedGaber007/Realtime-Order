# Customer Order Tracking Dashboard

Small web application to manage customers and simulate live order generation.
New orders appear in real time on the customer dashboard without manual refresh.

## Tech Stack
- **Backend:** .NET 8, EF Core, SignalR, SQL Server
- **Frontend:** Angular 20, RxJS, Angular Material
- **Realtime:** SignalR

---

## Features
### Customer Management (CRUD)
- Create / Edit / Delete / List customers
- Customer fields: `Id`, `Name`, `Email`, `IsActive`, `CreatedAt`
- When a customer is deleted → all related orders are deleted (cascade)

### Background Order Simulation
- When a customer is created, a recurring background job generates a random order **every 1 minute**
- Order fields: `OrderId`, `Description`, `Amount`, `CreatedAt`, `CustomerId`
- When the customer is deleted, generation stops (customer no longer exists)

### Real-time Updates
- Dashboard auto-updates when new orders are created using **SignalR**
- Each customer card shows:
  - Total orders count
  - Latest order time
  - Button to open Orders page

### Orders Page
- Paginated list (latest first)
- Filter by date and/or amount
- Auto-update mode toggle (ON/OFF) to test realtime updates vs manual refresh

---

## Project Structure

### Backend (Clean Architecture)
Typical layout:
- `OrderTracking.Domain`  
  Entities, domain rules
- `OrderTracking.Application`  
  Use cases, services, interfaces
- `OrderTracking.Infrastructure`  
  EF Core DbContext, repositories, background worker
- `OrderTracking.Api`  
  Controllers, SignalR hubs, DI setup

### Frontend (Angular 20)
- `src/app/core`  
  API services + SignalR realtime service
- `src/app/pages/dashboard`  
  Customers dashboard
- `src/app/pages/orders`  
  Orders list + filters + paginator

---

## Prerequisites
- .NET 8 SDK
- Node.js (LTS recommended)
- Angular CLI
- SQL Server (LocalDB or full SQL Server)

---

## Setup Instructions

### 1) Backend Setup
1. Configure connection string in:
   - `OrderTracking.Api/appsettings.json`

2. Apply EF migrations:
```bash
cd backend/OrderTracking.Api
dotnet ef database update

Backend should start on:

https://localhost:7290

Swagger:

https://localhost:7290/swagger

Frontend runs on:

http://localhost:4200


Dashboard Realtime

Open: http://localhost:4200/dashboard

Make sure there is at least one active customer in DB

Wait 1 minute → dashboard card should update automatically:

TotalOrdersCount increments

LatestOrderTime changes

Orders Page

From dashboard open orders for a customer

Check:

Pagination works

Filters work

Toggle Auto-update

ON: new orders appear automatically

OFF: new orders only after reload

API Endpoints (Examples)
Customers

GET /api/customers/dashboard

POST /api/customers

PUT /api/customers/{id}

DELETE /api/customers/{id}

Orders

GET /api/customers/{id}/orders?page=1&pageSize=10

Filters:

from=2026-02-12T00:00:00Z

to=2026-02-12T23:59:59Z

minAmount=100

maxAmount=200

SignalR Hub

Hub URL: /hubs/orders

Events:

OrderCreated

Notes

Order generation happens every 1 minute (can be adjusted in worker config for faster demo).

Orders are generated only for existing customers.

Deleting a customer removes orders and stops generation for that customer.

Submission

Includes:

Backend + Frontend code

Sql backup

sql script

README (this file)
