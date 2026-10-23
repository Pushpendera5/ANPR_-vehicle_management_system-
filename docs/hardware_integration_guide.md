# VMFRAM — Hardware Integration & Future SDK Onboarding Guide

**Author:** VMFRAM Security Engineering Team  
**Classification:** REST & SignalR Integration Contract Guide  

---

## 1. Architectural Boundary Overview

In accordance with enterprise military software design, **physical hardware SDKs (C/C++ DLLs, COM objects, proprietary Windows drivers)** must never be compiled directly into the central cloud/server web application. Instead, future on-premise hardware services communicate with VMFRAM via **Authenticated REST Contracts** and **SignalR WebSockets**.

```
+------------------------------------+           +----------------------------------+
| Physical Hardware Device           |           | VMFRAM Web API Central Server    |
| - Hikvision / Dahua ANPR Camera   |           | (ASP.NET Core 9 / SQL Server)    |
| - ZKTeco ProFace Turnstile        |           |                                  |
| - Magnetic Autocontrol Barrier     |           |                                  |
+-----------------+------------------+           +-----------------+----------------+
                  |                                                ^
                  v                                                |
+-----------------+------------------+                             |
| On-Premise Gate Edge Service       |                             |
| (Local Windows C# Service or C++   |--- HTTPS POST /events ----->|
| Windows Service wrapping local SDK)|<-- SignalR / WebSocket -----+
+------------------------------------+
```

---

## 2. Ingestion Contracts & Endpoints

### 2.1 ANPR Ingress / Egress Camera Contract

**Endpoint:** `POST /api/v1/integration/anpr-events`  
**Authentication:** Header `X-Device-Key: <SecureGateToken>` or Bearer JWT  

#### Request Body
```json
{
  "gateId": "d1e8c1b2-1111-4000-8000-000000000001",
  "deviceCode": "CAM-G01-IN",
  "plateNumber": "DL01AB1234",
  "confidence": 96.5,
  "captureTime": "2026-10-11T22:30:00Z",
  "imageUrl": "/captures/20261011/dl01ab1234.jpg",
  "direction": "IN"
}
```

#### Backend Processing Logic
1. Normalizes plate number (uppercase, strips invalid special characters).
2. Lookups vehicle in `Vehicles` table.
3. Evaluates access rules:
   - Must be active (`IsActive == true`).
   - Must not be expired.
   - If attempting `IN`, checks if already recorded inside (prevents pass-back).
4. If authorized:
   - Emits Barrier Open command.
   - Logs `VehicleMovements` transaction record.
   - Derives updated `InTime` for vehicle master views.
   - Broadcasts real-time SignalR event to connected operator dashboards.
5. If denied:
   - Keeps barrier down.
   - Records `AccessDecisionLog` with rejection reason.
   - Triggers operator alert banner on dashboard.

---

### 2.2 Face Recognition Biometric Turnstile Contract

**Endpoint:** `POST /api/v1/integration/face-events`  
**Authentication:** Header `X-Device-Key: <SecureTurnstileToken>` or Bearer JWT  

#### Request Body
```json
{
  "gateId": "d1e8c1b2-1111-4000-8000-000000000001",
  "deviceCode": "FACE-G01-PED",
  "armyNumber": "IC-61245P",
  "confidence": 98.2,
  "direction": "IN",
  "captureTime": "2026-10-11T08:05:00Z"
}
```

#### Backend Processing Logic
1. Queries `Employees` table by Army Number.
2. Validates employment authorization status.
3. Records `AttendanceEvent` immutable log.
4. Updates or creates `AttendanceSession` for current calendar day:
   - Evaluates assigned `Shift` parameters.
   - Calculates `isLate` if arrival exceeds grace threshold.
   - Computes total working hours upon `OUT` punch.
5. Pushes attendance counter increment to SignalR `DashboardHub`.

---

### 2.3 Boom Barrier Automation & Relay Control Contract

**Endpoint:** `POST /api/v1/integration/barrier-commands`  
**Authentication:** Bearer JWT (Authorized Supervisor or Operator)  

#### Request Body
```json
{
  "gateId": "d1e8c1b2-1111-4000-8000-000000000001",
  "deviceId": "b1e8c1b2-1111-4000-8000-000000000004",
  "commandType": "OPEN",
  "reason": "Authorized vehicle clearance DL01AB1234"
}
```

#### Response
```json
{
  "success": true,
  "data": {
    "commandId": "cmd-827361-99",
    "gateId": "d1e8c1b2-1111-4000-8000-000000000001",
    "command": "OPEN",
    "status": "EXECUTED",
    "timestamp": "2026-10-11T22:30:02Z"
  },
  "message": "Barrier OPEN command executed"
}
```

---

## 3. Device Health & Heartbeat Protocol

**Endpoint:** `POST /api/v1/integration/devices/{deviceId}/heartbeat`  

#### Request Body
```json
{
  "ipAddress": "192.168.10.101",
  "firmwareVersion": "v4.2.1-patch2",
  "cpuUsagePercent": 14.5,
  "memoryUsagePercent": 32.0,
  "status": "Online",
  "lastErrorMessage": null
}
```

- If heartbeat is missed for > 120 seconds, backend auto-flags device as `Degraded` or `Offline`.
- Live device dashboard alerts technicians with device IP, location, and ping latency.

---

## 4. Hardware Vendor Integration Checklist

| Step | Vendor Model | Integration Protocol | Status |
|---|---|---|---|
| **1** | Hikvision / Dahua ANPR | HTTP Webhook / ISAPI Push | ✅ Contract Ready |
| **2** | ZKTeco ProFace X / SpeedFace | Push Protocol / ADMS REST | ✅ Contract Ready |
| **3** | Magnetic Autocontrol Toll Barrier | Moxa IP Relay / Modbus TCP | ✅ Contract Ready |
| **4** | Suprema FaceStation 2 | BioStar 2 REST API | ✅ Contract Ready |
| **5** | Gate Guard Handheld Scanner | Android / React PWA Barcode | ✅ Contract Ready |
