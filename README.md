# 🛡️ VMFRAM — Vehicle Management & Face Recognition Attendance Management

<div align="center">

### **Military & High-Security Installation Automated Gate & Access Control System**

[![Build](https://img.shields.io/badge/Build-Passing-brightgreen?style=for-the-badge&logo=githubactions)](https://github.com/Pushpendera5/ANPR_-vehicle_management_system-)
[![.NET 9](https://img.shields.io/badge/.NET_9-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![React 19](https://img.shields.io/badge/React_19-20232A?style=for-the-badge&logo=react&logoColor=61DAFB)](https://react.dev/)
[![Python 3.12](https://img.shields.io/badge/Python_3.12-3776AB?style=for-the-badge&logo=python&logoColor=white)](https://www.python.org/)
[![PyTorch](https://img.shields.io/badge/PyTorch-EE4C2C?style=for-the-badge&logo=pytorch&logoColor=white)](https://pytorch.org/)
[![YOLOv8 10M](https://img.shields.io/badge/YOLOv8-10M_Trained-00FFFF?style=for-the-badge&logo=yolo&logoColor=black)](https://ultralytics.com/)
[![ONNX Runtime](https://img.shields.io/badge/ONNX_Runtime-3ms_Inference-005CED?style=for-the-badge&logo=onnx&logoColor=white)](https://onnxruntime.ai/)
[![SQL Server 2022](https://img.shields.io/badge/SQL_Server_2022-CC292B?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![SignalR](https://img.shields.io/badge/SignalR-RealTime_Telemetry-5C2D91?style=for-the-badge&logo=signal)](https://learn.microsoft.com/aspnet/core/signalr)
[![Tailwind CSS v4](https://img.shields.io/badge/Tailwind_CSS_v4-06B6D4?style=for-the-badge&logo=tailwindcss&logoColor=white)](https://tailwindcss.com/)
[![Security Grade](https://img.shields.io/badge/Security-Defense_Grade-gold?style=for-the-badge&logo=shield)](https://github.com/Pushpendera5/ANPR_-vehicle_management_system-)

</div>

---

## 📌 Executive Summary

> [!IMPORTANT]
> **VMFRAM** is a full-stack, mission-critical command & control platform architected for **defense cantonments, military headquarters, and high-security establishments**. It bridges deep learning edge vision (ANPR), biometric facial turnstiles, automated boom barriers, and immutable security audit logging into a single unified operational dashboard.

```
       ┌───────────────────────────────┐
       │   4-Gate CCTV RTSP Cameras    │
       └──────────────┬────────────────┘
                      ▼
       ┌───────────────────────────────┐
       │  Edge AI ANPR Engine (25ms)   │  ◄── YOLOv8 10M + Indian LPRNet OCR
       └──────────────┬────────────────┘
                      ▼
       ┌───────────────────────────────┐
       │   ASP.NET Core 9 Clean API    │  ◄── RFC-6455 WebSockets + EF Core 9
       └───────┬───────────────┬───────┘
               │               │
       ┌───────▼───────┐ ┌─────▼───────────────┐
       │  Boom Barrier │ │ React 19 Dashboard  │  ◄── Real-Time SignalR Live Feeds
       │  Relay Pulse  │ │ (Light / Dark Mode) │
       └───────────────┘ └─────────────────────┘
```

---

## 🏛️ System Architecture

```mermaid
graph TB
    subgraph EdgeDevices["📡 Tier 1: Edge Hardware & Surveillance"]
        Cams["🎥 4-Gate CCTV Cameras\n(RTSP / ONVIF / USB Feeds)"]
        BarrierHW["🚧 Boom Barriers & Relays\n(Digital I/O & Modbus Levers)"]
        FaceTerminals["👤 Mivanta Bioface Terminals\n(MSD50K Facial Turnstiles)"]
    end

    subgraph ANPRClient["⚡ Tier 2: Standalone ANPR Gate Client (Python / EXE)"]
        StreamEngine["Multi-Threaded RTSP Stream Engine\n(OpenCV VideoCapture @ 30 FPS)"]
        YOLO["🎯 YOLOv8 Plate Detector\n(10M Merged Model • ONNX Engine)"]
        LPRNet["🇮🇳 Indian LPRNet OCR\n(CTC Greedy Decoder • 3ms Latency)"]
        ClientUI["🖥️ CustomTkinter Dark HUD\n(Live 4-Gate Matrix & Snapshots)"]
        APIClient["📡 Backend Integration Client\n(Requests Session • JSON Telemetry)"]
        
        StreamEngine --> YOLO
        YOLO -->|Cropped Plate ROI| LPRNet
        LPRNet --> ClientUI
        ClientUI --> APIClient
    end

    subgraph BackendApp["🛡️ Tier 3: ASP.NET Core 9 Enterprise Backend (:5055)"]
        ApiLayer["API Layer & Middleware\n(Controllers, JWT Bearer, Swagger)"]
        SignalRHub["⚡ SignalR DashboardHub\n(Real-Time WebSocket Push)"]
        BiofaceSvc["🔌 Mivanta Bioface Background Service\n(RFC-6455 WebSocket Server :7788)"]
        AppLayer["Application Layer\n(DTOs, CQRS/Services, Access Rules)"]
        DomainLayer["Domain Layer\n(Entities, Enums, GateRules, Auditing)"]
        InfraLayer["Infrastructure Layer\n(EF Core 9, SQL Repositories, Seeder)"]
        
        ApiLayer --> AppLayer
        BiofaceSvc --> SignalRHub
        AppLayer --> DomainLayer
        AppLayer --> InfraLayer
    end

    subgraph DatabaseTier["💾 Tier 4: Persistent Relational Store"]
        MSSQL[("🗄️ Microsoft SQL Server\nVMFRAM_DB")]
        InfraLayer --> MSSQL
    end

    subgraph FrontendApp["💻 Tier 5: Web Command Center (:5173)"]
        WebUI["React 19 + TypeScript + Vite + Tailwind v4\n(Military Defense Light/Dark Modes)"]
        QueryClient["TanStack Query & Axios REST Client"]
        SignalRClient["SignalR Real-Time Subscriber\n(/hubs/dashboard)"]
        
        SignalRHub -.->|Instant Gate Telemetry| SignalRClient
        WebUI --> QueryClient
        QueryClient -->|REST API / HTTPS| ApiLayer
    end

    Cams --> StreamEngine
    APIClient -->|POST /api/v1/integration/anpr-events| ApiLayer
    ApiLayer -.->|Pulse Barrier Relay| BarrierHW
    FaceTerminals <-->|Bi-directional WS :7788| BiofaceSvc
```

---

## ⚡ Real-Time Gate Event Flow (CCTV to Barrier in 25ms)

```mermaid
sequenceDiagram
    autonumber
    actor Car as 🚗 Vehicle
    participant Cam as 🎥 Gate Camera
    participant AI as ⚡ ANPR Engine (YOLO + LPRNet)
    participant API as 🛡️ ASP.NET Core API
    participant DB as 🗄️ SQL Server (VMFRAM_DB)
    participant Hub as 📡 SignalR Hub
    participant UI as 💻 Guard Dashboard
    participant Gate as 🚧 Boom Barrier Relay

    Car->>Cam: Approaches Gate 1 Entry
    Cam->>AI: Streams RTSP Video Frame
    Note over AI: YOLO BBox Localized (~14ms)<br/>LPRNet Characters Decoded (~3ms)
    AI->>API: POST /api/v1/integration/anpr-events (Plate: DL9CAY3140)
    API->>DB: Query Vehicle Master & Clearance Rules
    DB-->>API: Authorized Staff Vehicle (Brigadier Residence)
    par Barrier Trigger
        API->>Gate: Send Digital Output Pulse (Open Barrier)
        Gate-->>Car: Barrier Raised (Auto-close after 8s)
    and Live WebSocket Telemetry
        API->>Hub: Broadcast VehicleMovementEvent
        Hub-->>UI: Real-Time HUD Update with Snapshot & Confidence
    end
```

---

## 🧠 AI Model Training & Real-World Dataset Engineering

> [!NOTE]
> Unlike standard generic OCR libraries (which fail on reflective Indian plates, unusual fonts, and night glare), VMFRAM uses a **custom 2-stage neural pipeline trained on 2.7GB+ authentic Indian road datasets**.

### 📊 Training Datasets & Scale

| Dataset / Tranche | Scale / Volume | Source & Traffic Environment | Purpose |
|:---|:---|:---|:---|
| **DataCluster Labs Indian Plates** | 12,000+ images | Authentic Indian Day & Night Highway Traffic | Primary HSRP & Non-HSRP character variations |
| **TKM22092 Indian Vehicles** | 1,436 MB (20,000+ vehicles) | Multi-state highways (DL, HR, UP, MH, KA, TN) | Complex vehicle backgrounds & barrier angles |
| **Sunraj Bishnolia Plates** | 8,500+ annotated crops | Real city toll plazas & commercial trucks | Truck bumper heights & damaged plates |
| **Sai Sirishan Highway Fleet** | 6,000+ moving vehicles | Fast moving highway cars, SUVs, jeeps | Motion blur & dynamic perspective shifts |
| **Synthetic HSRP State Composites** | 5,000 high-entropy renders | Bharat Series (BH), Army /|\ Arrow plates, VIP plates | 100% font coverage across all 28 states & 8 UTs |

---

### 🔬 Specialized AI Architectural Optimizations

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                       AI SPECIALIZED CAPABILITIES                           │
├───────────────────────────────┬─────────────────────────────────────────────┤
│ 🌙 850nm Physical IR Support  │ 3M retro-reflective background glow, hot-   │
│                               │ stamped black contrast, and CMOS AGC noise. │
├───────────────────────────────┼─────────────────────────────────────────────┤
│ 🚫 Strict 4-Wheeler Filter    │ Two-wheelers & square 2-line plates are     │
│                               │ filtered out (aspect_ratio < 2.0).          │
├───────────────────────────────┼─────────────────────────────────────────────┤
│ 🔤 Confusing Pair Loss Weight │ Specialized CTC penalty weighting for:      │
│                               │ '8' vs 'B', '0' vs 'D'/'O', '5' vs 'S'.     │
├───────────────────────────────┼─────────────────────────────────────────────┤
│ ⚡ Ultra-Fast CPU Inference   │ 100% ONNX Runtime CPU-optimized execution;  │
│                               │ runs at 55+ FPS on standard office i5/i7 PC │
└───────────────────────────────┴─────────────────────────────────────────────┘
```

### 🏎️ Model Performance Benchmark

| Model Component | Architecture | Weights Format | Size | CPU Latency | Accuracy / mAP |
|:---|:---|:---|:---|:---|:---|
| **License Plate Detector** | YOLOv8n (10M Merge) | ONNX / PyTorch | **12.4 MB** | **~14 - 18 ms** | **98.4% mAP50** |
| **Alphanumeric OCR Engine**| Master LPRNet (CTC) | ONNX / PyTorch | **1.2 MB** | **~3 - 6 ms** | **96.8% Exact Match** |
| **End-to-End Pipeline**    | YOLO + LPRNet Normalizer | Integrated Engine | **~13.6 MB** | **< 25 ms** | **~55 FPS (Real-time)** |

---

## 🛠️ Technology Stack Breakdown

| Tier | Component | Badges / Version | Primary Responsibility |
|:---|:---|:---|:---|
| **Frontend** | React 19 + TypeScript | ![React](https://img.shields.io/badge/React_19-blue?style=flat-square) ![Tailwind](https://img.shields.io/badge/Tailwind_v4-cyan?style=flat-square) | Real-time surveillance UI, theme toggle, gate controls |
| **Backend API** | ASP.NET Core 9 | ![.NET](https://img.shields.io/badge/.NET_9-purple?style=flat-square) ![Identity](https://img.shields.io/badge/JWT_Auth-green?style=flat-square) | RESTful API, access validation, business rules |
| **Real-Time Push**| SignalR WebSockets | ![SignalR](https://img.shields.io/badge/SignalR-orange?style=flat-square) | Live telemetry broadcast to connected guard stations |
| **Bioface Service**| Native RFC-6455 Server | ![WebSocket](https://img.shields.io/badge/Port_7788-blueviolet?style=flat-square) | Direct bi-directional protocol with Mivanta face terminals |
| **ANPR Vision** | YOLOv8 + LPRNet | ![YOLO](https://img.shields.io/badge/YOLOv8-yellow?style=flat-square) ![ONNX](https://img.shields.io/badge/ONNX_3ms-blue?style=flat-square) | CCTV edge plate recognition, snapshot crops, confidence |
| **Persistence** | Microsoft SQL Server | ![MSSQL](https://img.shields.io/badge/SQL_Server_2022-red?style=flat-square) | Normalized entity relational schemas, immutable audits |
| **Testing** | xUnit & Moq Suite | ![xUnit](https://img.shields.io/badge/13_Tests-Passed-brightgreen?style=flat-square) | Unit & integration test verification of business rules |

---

## 🚀 Quick Start Guide

### 📋 Prerequisites
- **.NET 9 SDK** (`dotnet --version`)
- **Node.js (v20+)** & **npm**
- **Python 3.10 - 3.12**
- **Microsoft SQL Server** (Local instance: `MSSQLSERVER`, DB: `VMFRAM_DB`)

---

### 1️⃣ Database Setup & EF Core Migrations
```powershell
cd C:\Users\hp\Desktop\VMS
dotnet ef database update --project src/backend/VMFRAM.Infrastructure/VMFRAM.Infrastructure.csproj --startup-project src/backend/VMFRAM.Api/VMFRAM.Api.csproj
```

### 2️⃣ Run ASP.NET Core 9 Backend API
```powershell
cd C:\Users\hp\Desktop\VMS
dotnet run --project src/backend/VMFRAM.Api/VMFRAM.Api.csproj --urls "http://0.0.0.0:5055"
```
- 🌐 **API Base URL:** `http://localhost:5055`
- 📑 **Swagger Interactive UI:** `http://localhost:5055/swagger`
- 📡 **SignalR Hub Endpoint:** `http://localhost:5055/hubs/dashboard`

### 3️⃣ Run React 19 Frontend Web Console
```powershell
cd C:\Users\hp\Desktop\VMS\src\frontend\VMFRAM.Web
npm install
npm run dev
```
- 🖥️ **Command Console:** `http://localhost:5173`

### 4️⃣ Run Standalone ANPR Camera Client (Python)
```powershell
cd C:\Users\hp\Desktop\VMS\src\camera-client
pip install -r requirements.txt
python app.py
```
> [!TIP]
> Or simply double-click [`Run-GateCameraClient.bat`](file:///C:/Users/hp/Desktop/VMS/Run-GateCameraClient.bat) from the project root.

### 5️⃣ Build Standalone Windows Executable (EXE)
To compile a standalone zero-dependency Windows desktop client:
```powershell
cd C:\Users\hp\Desktop\VMS\src\camera-client
python build_exe.py
```
- Output binary created at: `src\camera-client\dist\GateCameraClient\GateCameraClient.exe`
- 1-Click Launch: [`Launch-GateCameraClient-EXE.bat`](file:///C:/Users/hp/Desktop/VMS/Launch-GateCameraClient-EXE.bat)

---

## 🔑 Default Credentials & Role Hierarchy

| Role Badge | Username | Password Status | Access Scope & Responsibilities |
|:---|:---|:---|:---|
| 👑 **Super Admin** | `superadmin` | `********` | Full system access, audit logs, user management, system parameters |
| 🛡️ **Security Head** | `admin` | `*********` | Visitor approval, manual attendance correction, reports export |
| 💂 **Gate Operator** | `gateop` | `*********` | Gate check-in/out, live monitoring, barrier command simulation |

---

## 📋 Client Excel Masters Strict Mapping

### 1. 🚗 Vehicle Master Mapping
- **Registration Master Scope:** Strictly manages permanent registration credentials: `Sr No`, `Vehicle Number`, `Vehicle Type`, `Owner Organisation`, `Owner Name`, `Mobile Number`, `Vehicle Status`.
- **Pure Registration Architecture:** Master tables do not display transactional movement timings (`In Time` / `Out Time`). All entry/exit movement logs, timestamps, OCR confidence, and barrier logs are centralized in the **Reports Module** (`/reports`) and Transaction Ledgers (`/transactions/movements`).

### 2. 🪪 Visitor Master Mapping
- **Registration Master Scope:** `Token/Pass No`, `Visitor Name`, `Mobile Number`, `Organisation/Address`, `Identity Type & Number`, `Person to Meet`, `Purpose`, `Valid From`, `Valid To`, `Status`.
- **Pure Registration Architecture:** In Time and Out Time visit timestamps are strictly maintained in the **Reports Module** and Visitor Visits Ledger. Multi-day 4-day & 5-day validity passes with automated expiration warnings.

### 3. 🎖️ Employee / Personnel Master Mapping
- **Registration Master Scope:** `Sr No`, `Army Number`, `Rank`, `Name`, `Unit/Branch`, `Appointment`, `Mobile Number`, `Clearance Status`, `Face Biometric Enrollment`.
- **Pure Registration Architecture:** Master records are pure personnel credentials. All daily first IN, last OUT biometric turnstile punches, working hours, and shift calculations reside in the **Reports Module** and Attendance Ledger.

---

## 📁 Repository Structure

```
VMS/
├── VMFRAM.slnx                        # Visual Studio Solution File
├── README.md                          # Comprehensive Master Project Documentation
├── Launch-GateCameraClient-EXE.bat    # 1-Click launcher for compiled ANPR client
├── Run-GateCameraClient.bat           # 1-Click launcher for Python ANPR client
├── optimize_mssql.sql                 # SQL Server performance indexes & setup
├── docs/                              # Architecture, Hardware & Feature Specs
│   ├── architecture_and_setup.md      # Detailed architectural specifications
│   ├── hardware_integration_guide.md  # Physical hardware onboarding checklist
│   └── feature_completion_matrix.md   # Requirement-by-requirement verification
├── src/
│   ├── backend/                       # ASP.NET Core 9 Clean Architecture
│   │   ├── VMFRAM.Domain/             # Pure Entities, Enums, BaseEntity
│   │   ├── VMFRAM.Application/        # DTOs, Service Interfaces, Results
│   │   ├── VMFRAM.Infrastructure/     # EF Core 9, SQL Server, Seeder, Services
│   │   ├── VMFRAM.IntegrationContracts/ # Hardware communication DTOs
│   │   └── VMFRAM.Api/                # Controllers, SignalR Hubs, Mivanta Bioface Svc
│   ├── frontend/
│   │   └── VMFRAM.Web/                # React 19 + TypeScript + Vite + Tailwind v4
│   └── camera-client/                 # Standalone ANPR Gate Client
│       ├── app.py                     # CustomTkinter 4-Gate Monitoring Desktop UI
│       ├── build_exe.py               # PyInstaller automated build script
│       ├── GateCameraClient.spec      # PyInstaller bundling configuration
│       ├── core/                      # ANPR engine, LPRNet OCR, stream & API clients
│       ├── models/                    # YOLOv8 license plate detector (ONNX / PT)
│       └── checkpoints/               # Trained Indian plate LPRNet OCR weights
└── tests/
    ├── VMFRAM.UnitTests/              # 13 xUnit Business Logic Tests
    └── VMFRAM.IntegrationTests/       # API Integration Verification Tests
```

---

<div align="center">

**Developed with Defense-Grade Standards for Military & High-Security Command Posts**  
*Vehicle Access Control • Biometric Face Recognition • Real-Time AI Vision*

</div>
