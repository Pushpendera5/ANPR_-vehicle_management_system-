export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors?: string[];
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface Vehicle {
  id: string;
  srNo: number;
  vehicleNumber: string;
  originalVehicleNumber: string;
  ownerOrganisation: string;
  ownerName: string;
  mobileNumber: string;
  vehicleType: string;
  vehicleStatus: string;
  inTime?: string | null;
  outTime?: string | null;
  isInside: boolean;
  deactivationReason?: string | null;
  deactivatedBy?: string | null;
  deactivatedAt?: string | null;
  createdAt: string;
}

export interface VehicleMovement {
  id: string;
  vehicleId?: string | null;
  vehicleNumber: string;
  gateId?: string | null;
  gateName: string;
  gateLocation?: string | null;
  direction: string;
  movementTime: string;
  driverName?: string | null;
  driverMobile?: string | null;
  decision: string;
  decisionReason?: string | null;
  barrierStatus: string;
  confidenceScore?: number | null;
  plateImageUrl?: string | null;
  isSimulated: boolean;
  recordedBy: string;
  ownerName?: string | null;
  ownerOrganisation?: string | null;
  vehicleType?: string | null;
}

export interface Visitor {
  id: string;
  srNo: number;
  name: string;
  idNumber: string;
  idType: string;
  mobileNumber: string;
  purpose: string;
  meetingWithWhom: string;
  hostDepartment?: string | null;
  inTime?: string | null;
  outTime?: string | null;
  authorizationStatus: string;
  permissionValidFrom: string;
  permissionValidUntil: string;
  visitorStatus: string;
  isCurrentlyInside: boolean;
  isExpiringSoon: boolean;
  isExpired: boolean;
  photoUrl?: string | null;
  remarks?: string | null;
  createdAt: string;
}

export interface VisitorVisit {
  id: string;
  visitorId: string;
  visitorName: string;
  visitorIdNumber: string;
  visitNumber: string;
  passNumber: string;
  gateId?: string | null;
  gateName: string;
  gateLocation?: string | null;
  hostName: string;
  purpose: string;
  inTime: string;
  outTime?: string | null;
  status: string;
  enteredBy: string;
  exitedBy?: string | null;
  vehicleNumber?: string | null;
  remarks?: string | null;
  idType?: string | null;
  mobileNumber?: string | null;
  hostDepartment?: string | null;
}

export interface Employee {
  id: string;
  srNo: number;
  armyNumber: string;
  rank: string;
  name: string;
  unitBranch: string;
  appointment: string;
  inTime?: string | null;
  outTime?: string | null;
  mobileNumber: string;
  authorizationStatus: string;
  employeeStatus: string;
  faceEnrollmentReference?: string | null;
  faceEnrollmentStatus: string;
  faceSyncAt?: string | null;
  departmentId?: string | null;
  departmentName?: string | null;
  shiftId?: string | null;
  shiftName?: string | null;
  deactivationReason?: string | null;
  createdAt: string;
}

export interface AttendanceSession {
  id: string;
  employeeId: string;
  armyNumber: string;
  employeeName: string;
  rank: string;
  unitBranch: string;
  appointment?: string | null;
  date: string;
  shiftName?: string | null;
  firstInTime?: string | null;
  lastOutTime?: string | null;
  totalHoursWorked: number;
  status: string;
  isLate: boolean;
  isEarlyDeparture: boolean;
  isMissingOut: boolean;
  isCorrected: boolean;
  correctionReason?: string | null;
}

export interface AttendanceEvent {
  id: string;
  employeeId: string;
  armyNumber: string;
  employeeName: string;
  rank: string;
  direction: string;
  eventTime: string;
  gateName?: string | null;
  gateLocation?: string | null;
  deviceCode?: string | null;
  confidenceScore?: number | null;
  isSimulated: boolean;
}

export interface Gate {
  id: string;
  gateNumber: string;
  gateName: string;
  gateType: string;
  location: string;
  isActive: boolean;
  description?: string | null;
}

export interface Department {
  id: string;
  unitCode: string;
  unitName: string;
  headOfUnit?: string | null;
  contactNumber?: string | null;
  isActive: boolean;
}

export interface Shift {
  id: string;
  shiftName: string;
  startTime: string;
  endTime: string;
  gracePeriodMinutes: number;
  lateThresholdMinutes: number;
  earlyDepartureMinutes: number;
  isOvernight: boolean;
  isActive: boolean;
}

export interface Device {
  id: string;
  deviceCode: string;
  deviceName: string;
  deviceType: string;
  ipAddress: string;
  port: number;
  location: string;
  gateId?: string | null;
  gateName?: string | null;
  vendorModel: string;
  direction: string; // "IN", "OUT", "Both"
  relayChannel?: string | null;
  pulseDurationMs?: number | null;
  communicationProtocol?: string | null;
  rtspUrl?: string | null;
  channelId?: string | null;
  configuredStatus: string;
  onlineStatus: string;
  lastSeenAt?: string | null;
  syncStatus: string;
  lastError?: string | null;
  isSimulated: boolean;
}

export interface Lane {
  id: string;
  laneName: string;
  direction: string; // "IN", "OUT"
  location: string;
  gateId?: string | null;
  gateName?: string | null;
  cameraIp: string;
  cameraPort: number;
  cameraUsername?: string | null;
  cameraPassword?: string | null;
  controllerIp: string;
  controllerPort: number;
  relayChannel: string;
  pulseDurationMs: number;
  onlineStatus: string;
  isActive: boolean;
  createdAt: string;
}

export interface DashboardSummary {
  totalRegisteredVehicles: number;
  vehiclesCurrentlyInside: number;
  vehiclesEnteredToday: number;
  vehiclesExitedToday: number;
  totalRegisteredVisitors: number;
  visitorsCurrentlyInside: number;
  permissionsExpiringSoon: number;
  pendingVisitorApprovals: number;
  totalRegisteredEmployees: number;
  employeesPresentToday: number;
  employeesLateToday: number;
  employeesMissingOutToday: number;
  authorizedAttemptsToday: number;
  deniedAttemptsToday: number;
  onlineDevicesCount: number;
  totalDevicesCount: number;
  gateActivity: {
    gateName: string;
    vehicleMovements: number;
    visitorMovements: number;
    employeeCheckins: number;
  }[];
  hourlyTrend: {
    hour: string;
    vehicles: number;
    visitors: number;
    employees: number;
  }[];
  recentActivity: {
    id: string;
    category: string;
    title: string;
    subtitle: string;
    gateName: string;
    direction: string;
    status: string;
    timestamp: string;
    isSimulated: boolean;
  }[];
}

export interface AuditLog {
  id: string;
  userId?: string | null;
  userName: string;
  action: string;
  entityName: string;
  entityId: string;
  oldValues?: string | null;
  newValues?: string | null;
  reason?: string | null;
  ipAddress?: string | null;
  timestamp: string;
}

export interface SystemSetting {
  id: string;
  settingKey: string;
  settingValue: string;
  description: string;
  group: string;
}

export interface User {
  id: string;
  username: string;
  fullName: string;
  email: string;
  role: string;
  isActive: boolean;
  createdAt: string;
}

export interface Role {
  name: string;
  description: string;
  permissions: string[];
}

export interface PermissionDefinition {
  code: string;
  name: string;
  category: string;
  description: string;
}

export interface UserNotification {
  id: string;
  targetUserId: string;
  targetUsername: string;
  title: string;
  message: string;
  category: string;
  referenceId?: string | null;
  isRead: boolean;
  createdAt: string;
}

export interface Rank {
  id: string;
  rankCode: string;
  rankName: string;
  category: string;
  seniorityOrder: number;
  isActive: boolean;
  description?: string | null;
}

export interface Appointment {
  id: string;
  appointmentCode: string;
  appointmentName: string;
  category: string;
  seniorityLevel: number;
  isActive: boolean;
  description?: string | null;
}

export interface VisitPurpose {
  id: string;
  purposeCode: string;
  purposeName: string;
  category: string;
  requiresEscort: boolean;
  isActive: boolean;
  description?: string | null;
}

