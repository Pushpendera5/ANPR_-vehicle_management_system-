# VMFRAM — Vehicle Management & Face Recognition Attendance Management

**Military / High-Security Establishment Automated Gate & Access Control System**

---

## 🛡️ Executive Summary

**VMFRAM** is an enterprise-grade, defense-ready security command web application designed for military cantonments, headquarters, and high-security defense installations. It unifies:

1. **Vehicle Access Management:** Automated Number Plate Recognition (ANPR) integration readiness, real-time vehicle ledger, driver and ownership validation, and automated boom barrier orchestration.
2. **Visitor Multi-Day Pass Management:** Strict clearance workflows, 4-day/5-day validity passes, host escort tracking, gate ingress/egress validation, and overstay alerts.
3. **Personnel Face Recognition Attendance:** Biometric face terminal ingestion, multi-shift scheduling, automated in/out calculation, grace periods, missing punch audits, and manual correction audit trails.
4. **Live Gate Operations & Simulation Console:** Interactive testing console simulating future hardware camera feeds, barrier arms, and biometric turnstiles with zero fake connectivity claims.
5. **Security Audit & Reporting:** Immutable audit trail, Excel/CSV exports, PDF reporting, and real-time SignalR notifications.
6. **Executive Light & Dark Themes:** Instant theme toggle with full light mode support for bright operational command posts and sunlit gate guard rooms.

---

## 🏛️ System Architecture

```mermaid
graph TB
    subgraph EdgeDevices["Edge Hardware & Field Devices"]
        Cams["CCTV / RTSP IP Cameras\n(Gate 1, 2, 3 & 4)"]
        BarrierHW["Boom Barriers & Relays\n(Digital I/O & Modbus Controllers)"]
        FaceTerminals["Mivanta Bioface Terminals\n(MSD50K Facial Turnstiles)"]
    end

    subgraph ANPRClient["Standalone ANPR Gate Client (Python / EXE)"]
        StreamEngine["Multi-Threaded RTSP Stream Engine\n(OpenCV VideoCapture)"]
        YOLO["YOLOv8 Plate Detector\n(ONNX / PyTorch Engine)"]
        LPRNet["Indian LPRNet Character Recognizer\n(CTC Greedy Decoder)"]
        ClientUI["CustomTkinter Dark Operator Console\n(Live 4-Gate Feed & Snapshots)"]
        APIClient["Backend Integration Client\n(Requests Session / JSON)"]
        
        StreamEngine --> YOLO
        YOLO -->|Cropped Plate Image| LPRNet
        LPRNet --> ClientUI
        ClientUI --> APIClient
    end

    subgraph BackendApp["ASP.NET Core 9 Clean Architecture Backend (Port: 5055)"]
        ApiLayer["API Layer & Middleware\n(Controllers, JWT Auth, Swagger)"]
        SignalRHub["SignalR DashboardHub\n(Real-Time WebSocket Push)"]
        BiofaceSvc["Mivanta Bioface Background Service\n(RFC-6455 WebSocket Server :7788)"]
        AppLayer["Application Layer\n(DTOs, CQRS/Services, Business Logic)"]
        DomainLayer["Domain Layer\n(Entities, Enums, GateRules, Auditing)"]
        InfraLayer["Infrastructure Layer\n(EF Core 9, SQL Repositories, Seeder)"]
        
        ApiLayer --> AppLayer
        BiofaceSvc --> SignalRHub
        AppLayer --> DomainLayer
        AppLayer --> InfraLayer
    end

    subgraph DatabaseTier["Database Tier"]
        MSSQL[("Microsoft SQL Server\nVMFRAM_DB")]
        InfraLayer --> MSSQL
    end

    subgraph FrontendApp["Frontend Command Center (Port: 5173)"]
        WebUI["React 19 + TypeScript + Vite + Tailwind v4\n(Light / Dark Defense Command UI)"]
        QueryClient["TanStack Query & Axios REST Client"]
        SignalRClient["SignalR Real-Time Listener\n(/hubs/dashboard)"]
        
        SignalRHub -.->|Live Telemetry / Gate Events| SignalRClient
        WebUI --> QueryClient
        QueryClient -->|REST API / HTTPS| ApiLayer
    end

    Cams --> StreamEngine
    APIClient -->|POST /api/v1/integration/anpr-events| ApiLayer
    ApiLayer -.->|Trigger Barrier / Relay Signal| BarrierHW
    FaceTerminals <-->|TCP / WebSocket Protocol :7788| BiofaceSvc
```

### Architectural Tiers Breakdown

1. **Edge Hardware & Surveillance Layer:** High-definition RTSP IP cameras stationed at all 4 entry/exit gates, physical boom barrier relays, and Mivanta Bioface-MSD50K biometric turnstiles.
2. **Edge AI ANPR Engine (Standalone Client):** Runs on local gate PCs. Extracts vehicle license plates using a custom-trained **YOLOv8** detector, crops bounding boxes, decodes alphanumeric characters via **Indian LPRNet OCR**, and logs OCR confidence scores with snapshots.
3. **Enterprise Backend & Device Gateway (ASP.NET Core 9):**
   - Clean Architecture separation (`Domain` -> `Application` -> `Infrastructure` -> `Api`).
   - Built-in **RFC-6455 WebSocket Server** listening on port `7788` for direct bi-directional hardware communication with Mivanta face terminals.
   - **SignalR `DashboardHub`** streaming instantaneous gate events, barrier commands, and live access ledgers.
4. **Command & Control Web Dashboard (React 19 + TypeScript):** Real-time monitoring console with military light/dark themes, role-based guard controls, manual override barrier levers, attendance sheets, and exportable PDF/Excel security reports.
5. **Relational Data Tier (Microsoft SQL Server):** Normalized relational schema (`VMFRAM_DB`) tracking permanent vehicle/personnel registries, movement ledgers, visitor passes, and immutable security audit logs.

### Technology Stack

| Layer | Technology |
|---|---|
| **Frontend** | React 19, TypeScript, Vite, Tailwind CSS v4, Lucide React, Recharts, TanStack Query |
| **Backend API** | ASP.NET Core 9 Web API, ASP.NET Core Identity, JWT Bearer Authentication, SignalR |
| **ANPR Camera Client** | Python 3.12, YOLOv8 Plate Detector (ONNX/PT), Indian LPRNet OCR, ONNXRuntime, CustomTkinter, PyInstaller |
| **Data Access** | Entity Framework Core 9, SQL Server Provider, Code-First Migrations |
| **Database** | Microsoft SQL Server (Local instance: `MSSQLSERVER`, DB: `VMFRAM_DB`) |
| **Testing** | xUnit, Moq, FluentAssertions (13 Unit & Integration Tests Passed) |

---

## 🚀 Quick Start Guide

### Prerequisites
- .NET 9 SDK
- Node.js (v20+) & npm
- Microsoft SQL Server (Local or Network Instance)

### 1. Database Setup & Migration
The database is pre-configured with EF Core migrations:
```powershell
cd C:\Users\hp\Desktop\VMS
dotnet ef database update --project src/backend/VMFRAM.Infrastructure/VMFRAM.Infrastructure.csproj --startup-project src/backend/VMFRAM.Api/VMFRAM.Api.csproj
```

### 2. Run Backend API
```powershell
cd C:\Users\hp\Desktop\VMS
dotnet run --project src/backend/VMFRAM.Api/VMFRAM.Api.csproj --urls "http://0.0.0.0:5055"
```
- API Base URL: `http://localhost:5055`
- Swagger Documentation: `http://localhost:5055/swagger`
- SignalR Hub: `http://localhost:5055/hubs/dashboard`

### 3. Run Frontend Web Application
```powershell
cd C:\Users\hp\Desktop\VMS\src\frontend\VMFRAM.Web
npm install
npm run dev
```
- Web Application URL: `http://localhost:5173`

### 4. Run ANPR Gate Camera Client (Python)
```powershell
cd C:\Users\hp\Desktop\VMS\src\camera-client
pip install -r requirements.txt
python app.py
```
Or simply double-click [`Run-GateCameraClient.bat`](file:///C:/Users/hp/Desktop/VMS/Run-GateCameraClient.bat) from the project root.

### 5. Build Standalone ANPR EXE
To compile a standalone Windows executable (`GateCameraClient.exe`):
```powershell
cd C:\Users\hp\Desktop\VMS\src\camera-client
python build_exe.py
```
Compiled output is placed in `src\camera-client\dist\GateCameraClient\` and can be launched via [`Launch-GateCameraClient-EXE.bat`](file:///C:/Users/hp/Desktop/VMS/Launch-GateCameraClient-EXE.bat).

---

## 🔑 Default Credentials & Role Hierarchy

| Role | Username | Password | Access Scope |
|---|---|---|---|
| **Super Admin** | `superadmin` | `********` | Full system access, audit logs, user management, system parameters |
| **Security Head** | `admin` | `*********` | Visitor approval, manual attendance correction, reports export |
| **Gate Operator** | `gateop` | `*********` | Gate check-in/out, live monitoring, barrier command simulation |

---

## 📋 Client Excel Masters Strict Mapping

### 1. Vehicle Master Mapping
- **Registration Master Scope:** Strictly manages permanent registration credentials: `Sr No`, `Vehicle Number`, `Vehicle Type`, `Owner Organisation`, `Owner Name`, `Mobile Number`, `Vehicle Status`.
- **Pure Registration Architecture:** Master tables do not display transactional movement timings (`In Time` / `Out Time`). All entry/exit movement logs, timestamps, OCR confidence, and barrier logs are centralized in the **Reports Module** (`/reports`) and Transaction Ledgers (`/transactions/movements`).

### 2. Visitor Master Mapping
- **Registration Master Scope:** `Token/Pass No`, `Visitor Name`, `Mobile Number`, `Organisation/Address`, `Identity Type & Number`, `Person to Meet`, `Purpose`, `Valid From`, `Valid To`, `Status`.
- **Pure Registration Architecture:** In Time and Out Time visit timestamps are strictly maintained in the **Reports Module** and Visitor Visits Ledger. Multi-day 4-day & 5-day validity passes with expiration alerts.

### 3. Employee Master Mapping
- **Registration Master Scope:** `Sr No`, `Army Number`, `Rank`, `Name`, `Unit/Branch`, `Appointment`, `Mobile Number`, `Clearance Status`, `Face Biometric Enrollment`.
- **Pure Registration Architecture:** Master records are pure personnel credentials. All daily first IN, last OUT biometric turnstile punches, working hours, and shift calculations reside in the **Reports Module** and Attendance Ledger.

---

## 📡 Live Hardware Integration & Simulation Mode

VMFRAM implements clear architectural boundaries for physical hardware SDKs:
- **Zero Fake SDK Claims:** The core web app exposes standard, documented REST API contracts for camera readers, face turnstiles, and boom barriers.
- **Simulated Environment:** All live test events generated in the Live Monitoring console are marked as `[SIMULATED]` in the database and audit trail.
- **SignalR Real-Time Telemetry:** Barrier movements, plate reads, and face recognitions stream instantly to connected operator consoles.

---

## 📁 Repository Structure

```
VMS/
├── VMFRAM.slnx                        # Solution file
├── README.md                          # Main project guide
├── Launch-GateCameraClient-EXE.bat    # 1-Click launcher for compiled ANPR client
├── Run-GateCameraClient.bat           # 1-Click launcher for Python ANPR client
├── docs/                              # Project documentation
│   ├── architecture_and_setup.md      # Detailed architectural specification
│   ├── hardware_integration_guide.md  # Future hardware onboarding checklist
│   └── feature_completion_matrix.md   # Requirement-by-requirement verification
├── src/
│   ├── backend/
│   │   ├── VMFRAM.Domain/             # Entities, Enums, BaseEntity
│   │   ├── VMFRAM.Application/        # DTOs, Service Interfaces, Results
│   │   ├── VMFRAM.Infrastructure/     # EF Core, SQL Server, Seeder, Services
│   │   ├── VMFRAM.IntegrationContracts/ # Hardware communication DTOs
│   │   └── VMFRAM.Api/                # Controllers, SignalR Hubs, Middleware
│   ├── frontend/
│   │   └── VMFRAM.Web/                # React 19 + TypeScript + Vite + Tailwind v4
│   └── camera-client/                 # Standalone ANPR Gate Client
│       ├── app.py                     # CustomTkinter 4-Gate Monitoring Desktop UI
│       ├── build_exe.py               # PyInstaller automated build script
│       ├── GateCameraClient.spec      # PyInstaller bundling spec
│       ├── core/                      # ANPR engine, LPRNet OCR, stream & API clients
│       ├── models/                    # YOLOv8 license plate detector (ONNX / PT)
│       └── checkpoints/               # Trained Indian plate LPRNet OCR weights
└── tests/
    └── VMFRAM.UnitTests/              # 13 xUnit Business Logic Tests
```
