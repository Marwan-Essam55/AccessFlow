[![Live Demo](https://img.shields.io/badge/Live_Demo-Vercel-000000?style=for-the-badge&logo=vercel&logoColor=white)](https://access-flow-client.vercel.app)
[![Live API](https://img.shields.io/badge/API_Docs-Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)](https://accessflow.runasp.net/swagger)

> **Live Demo:** [https://access-flow-client.vercel.app](https://access-flow-client.vercel.app) *(Includes one-click demo logins for Employee, Manager, and IT roles)*  
> **Live API (Swagger):** [https://accessflow.runasp.net/swagger](https://accessflow.runasp.net/swagger)  
> **Frontend Repository:** [AccessFlow-Client (Angular + Tailwind + SignalR)](https://github.com/Marwan-Essam55/AccessFlow-Client)

# AccessFlow — Just-In-Time Role-Based Access Control (RBAC) API

A backend Web API built with **ASP.NET Core (.NET)**, **Entity Framework Core**, **SQL Server**, **JWT Authentication**, and **SignalR** implementing a **Just-In-Time (JIT) Access Management System**.

Instead of granting permanent access to sensitive company resources, employees request time-bound permissions that pass through a multi-stage approval workflow (**Employee → Direct Manager → IT Provisioning**), with real-time enforcement, emergency revocation, full audit logging, and live SignalR notifications.

---

## Key Features

- **JWT Authentication & Claims-Based RBAC:** ASP.NET Core Identity with signed JWT tokens carrying `NameIdentifier`, `Email`, `Name`, and `Role` claims (`Employee`, `Manager`, `IT`).
- **Optimized Resource Catalog:** Hierarchical `Category → Resource → Permission` catalog fetched in a single SQL query using EF Core `.AsNoTracking()` and `IQueryable` projection.
- **3-Stage Approval Workflow:**
  - `PendingManager`: Employee submits a time-bound request with justification (blocks duplicate open requests or overlapping active grants with `409 Conflict`).
  - `PendingIT`: Only the employee's **direct manager** (`ManagerId`) can approve or reject (`403 Forbidden` for unauthorized managers).
  - `Provisioned`: IT reviews manager-approved requests and activates a time-bound `AccessGrant`.
- **Real-Time Enforcement & Emergency Revocation:** Protected endpoints (e.g., `/api/reports/complaints`) dynamically validate active grants on every request. IT (or the direct Manager) can revoke grants immediately, blocking access instantly.
- **Audit Trail with Filtering & Pagination:** Lifecycle events (`RequestCreated`, `ManagerApproved`, `ManagerRejected`, `ItProvisioned`, `ItRejected`, `GrantRevoked`) are automatically recorded and queryable by IT.
- **Real-Time Notifications (SignalR):** Pushes live alerts via `/hubs/notifications` to individual users (`Clients.User`) and the IT group (`Clients.Group("IT")`), supporting JWT authentication over WebSocket query strings.
- **Production-Ready API Practices:** Layered architecture (`Controllers → Services → DTOs → EF Core`), unified `ServiceResult<T>`, global `ExceptionHandlingMiddleware`, and CORS configuration for SPA frontends.

---

## Tech Stack

- **Framework:** ASP.NET Core Web API (.NET)
- **ORM & Database:** Entity Framework Core, SQL Server
- **Security:** ASP.NET Core Identity, JWT Bearer Authentication
- **Real-Time:** ASP.NET Core SignalR
- **Documentation:** Swagger / OpenAPI (with Bearer Auth)

---

## System Diagrams

### Entity Relationship Diagram (ERD)
![AccessFlow ERD](AccessFlowAPI/docs/erd.png)

### Use Case Diagram
![AccessFlow Use Case](AccessFlowAPI/docs/usecase.png)

### End-to-End Request & Enforcement Flow
![AccessFlow Sequence Diagram](AccessFlowAPI/docs/sequence.png)

---

## API Endpoints

### Authentication (`/api/Auth`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/Auth/login` | Public | Authenticate and receive JWT token |
| `GET` | `/api/Auth/me` | Authenticated | Return current user details from JWT claims |

### Resource Catalog (`/api/Resources`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/Resources/catalog` | Authenticated | Fetch nested Category → Resource → Permission tree |

### Access Requests (`/api/access-requests`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/access-requests` | `Employee` | Submit a new time-bound access request |
| `GET` | `/api/access-requests/my` | Authenticated | View current user's submitted requests |
| `GET` | `/api/access-requests/pending-manager` | `Manager` | View pending requests for direct employees |
| `POST` | `/api/access-requests/{id}/manager-decision` | `Manager` | Approve or reject a direct employee's request |
| `GET` | `/api/access-requests/pending-it` | `IT` | View manager-approved requests awaiting provisioning |
| `POST` | `/api/access-requests/{id}/it-decision` | `IT` | Provision an `AccessGrant` or reject the request |

### Access Grants (`/api/access-grants`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/access-grants/my` | Authenticated | View current user's grants and active status |
| `GET` | `/api/access-grants/active` | `IT` | Monitor all currently active grants across the company |
| `POST` | `/api/access-grants/{id}/revoke` | `IT`, `Manager` | Immediately revoke an active grant (Manager restricted to direct reports) |

### Protected Resource Demo (`/api/reports`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/reports/complaints` | Active Grant Required | Returns report data (`200 OK`) only if user holds an active `Read` grant on `complaints-report`; otherwise `403 Forbidden` |

### Audit Trail (`/api/audit-events`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/audit-events` | `IT` | Paginated audit log with optional `requestId` and `eventType` filters |

### SignalR Hub
| Protocol | Endpoint | Auth | Event Name |
| :--- | :--- | :--- | :--- |
| WebSocket / SignalR | `/hubs/notifications` | JWT (`?access_token=...`) | `ReceiveNotification` |

---

## Project Structure

```text
AccessFlow/                  # Domain Entities, Relationships, AppDbContext & Migrations
AccessFlowAPI/
├── Common/                  # ServiceResult<T>, AuditEventTypes
├── Controllers/             # Auth, Resources, AccessRequests, AccessGrants, Reports, AuditEvents
├── Data/                    # DbSeeder (roles, demo users, resource catalog)
├── docs/                    # ERD, Use Case, and Sequence diagrams
├── DTOs/                    # Request/Response models grouped by feature
├── Hubs/                    # NotificationHub (SignalR)
├── Middleware/              # ExceptionHandlingMiddleware
├── Services/                # Business logic & Interfaces
└── Program.cs               # DI, JWT, SignalR, CORS, Swagger pipeline
```

---

## Getting Started

### Prerequisites
- .NET SDK (8.0+)
- SQL Server / LocalDB

### Setup & Run
1. Clone the repository:
   ```bash
   git clone https://github.com/Marwan-Essam55/AccessFlow.git
   cd AccessFlow
   ```
2. Configure your connection string and JWT settings in `AccessFlowAPI/appsettings.json`.
3. Apply EF Core migrations:
   ```bash
   dotnet ef database update --project AccessFlow --startup-project AccessFlowAPI
   ```
4. Run the API:
   ```bash
   dotnet run --project AccessFlowAPI
   ```
5. Open Swagger UI at `https://localhost:<port>/swagger`. On first startup, `DbSeeder` automatically seeds roles, demo accounts, and the resource catalog.

### Demo Accounts (Seeded)
| Role | Email | Password | Relationship |
| :--- | :--- | :--- | :--- |
| `Employee` | `ahmed.emp@accessflow.com` | `Pass@1234` | Direct report of Manager |
| `Manager` | `sara.manager@accessflow.com` | `Pass@1234` | Direct Manager of Employee |
| `IT` | `omar.it@accessflow.com` | `Pass@1234` | IT Administrator |

---

## Author
**Marwan Essam** — [GitHub](https://github.com/Marwan-Essam55) | [LinkedIn](https://www.linkedin.com/in/Marwan-Essam55)
