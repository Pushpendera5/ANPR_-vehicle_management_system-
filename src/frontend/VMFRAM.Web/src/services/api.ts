import axios from 'axios';
import type {
  ApiResponse,
  PagedResult,
  Vehicle,
  VehicleMovement,
  Visitor,
  VisitorVisit,
  Employee,
  AttendanceSession,
  AttendanceEvent,
  Gate,
  Department,
  Shift,
  Device,
  Lane,
  DashboardSummary,
  AuditLog,
  SystemSetting,
  User,
  Role,
  Rank,
  Appointment,
  VisitPurpose,
  PermissionDefinition,
  UserNotification,
} from '../types';

const getApiBaseUrl = () => {
  if (typeof window !== 'undefined' && window.location.port === '5173') {
    // In dev mode on port 5173, connect directly to Kestrel (port 5055) to bypass Node/Vite proxy DNS delays
    return `http://${window.location.hostname}:5055/api/v1`;
  }
  return '/api/v1';
};

const api = axios.create({
  baseURL: getApiBaseUrl(),
  headers: {
    'Content-Type': 'application/json',
  },
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('vmfram_token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401 && !error.config?.url?.includes('/auth/login')) {
      localStorage.removeItem('vmfram_token');
      localStorage.removeItem('vmfram_user');
      if (window.location.pathname !== '/login') {
        window.location.href = '/login';
      }
    }
    return Promise.reject(error);
  }
);

// Auth
export const authApi = {
  login: async (username: string, password: string) => {
    const res = await api.post<ApiResponse<{ token: string; username: string; fullName: string; role: string }>>('/auth/login', { username, password });
    return res.data;
  },
  getUsers: async () => {
    const res = await api.get<ApiResponse<User[]>>('/auth/users');
    return res.data;
  },
  createUser: async (data: any) => {
    const res = await api.post<ApiResponse<string>>('/auth/users', data);
    return res.data;
  },
  updateUser: async (id: string, data: { fullName: string; email: string; role: string; isActive: boolean }) => {
    const res = await api.put<ApiResponse<string>>(`/auth/users/${id}`, data);
    return res.data;
  },
  deleteUser: async (id: string) => {
    const res = await api.delete<ApiResponse<string>>(`/auth/users/${id}`);
    return res.data;
  },
  resetPassword: async (id: string, newPassword: string) => {
    const res = await api.post<ApiResponse<string>>(`/auth/users/${id}/reset-password`, { newPassword });
    return res.data;
  },
  toggleUserStatus: async (id: string) => {
    const res = await api.patch<ApiResponse<string>>(`/auth/users/${id}/toggle-status`);
    return res.data;
  },
  getPermissions: async () => {
    const res = await api.get<ApiResponse<PermissionDefinition[]>>('/auth/permissions');
    return res.data;
  },
  getRoles: async () => {
    const res = await api.get<ApiResponse<Role[]>>('/auth/roles');
    return res.data;
  },
  createRole: async (data: { name: string; description: string; permissions?: string[] }) => {
    const res = await api.post<ApiResponse<string>>('/auth/roles', data);
    return res.data;
  },
  updateRole: async (roleName: string, data: { description: string; permissions: string[] }) => {
    const res = await api.put<ApiResponse<string>>(`/auth/roles/${encodeURIComponent(roleName)}`, data);
    return res.data;
  },
  deleteRole: async (roleName: string) => {
    const res = await api.delete<ApiResponse<string>>(`/auth/roles/${encodeURIComponent(roleName)}`);
    return res.data;
  },
};

// Notifications
export const notificationsApi = {
  getNotifications: async (unreadOnly?: boolean) => {
    const res = await api.get<ApiResponse<UserNotification[]>>('/notifications', {
      params: unreadOnly !== undefined ? { unreadOnly } : undefined,
    });
    return res.data;
  },
  getUnreadCount: async () => {
    const res = await api.get<ApiResponse<number>>('/notifications/unread-count');
    return res.data;
  },
  markAsRead: async (id: string) => {
    const res = await api.post<ApiResponse<string>>(`/notifications/${id}/read`);
    return res.data;
  },
  markAllAsRead: async () => {
    const res = await api.post<ApiResponse<string>>('/notifications/read-all');
    return res.data;
  },
  clearAll: async () => {
    const res = await api.delete<ApiResponse<string>>('/notifications');
    return res.data;
  },
  sendNotification: async (data: { targetUsername: string; title: string; message: string; category?: string; referenceId?: string }) => {
    const res = await api.post<ApiResponse<UserNotification>>('/notifications/send', data);
    return res.data;
  },
};

// Vehicles
export const vehiclesApi = {
  getVehicles: async (params?: { search?: string; status?: string; page?: number; pageSize?: number }) => {
    const res = await api.get<ApiResponse<PagedResult<Vehicle>>>('/vehicles', { params });
    return res.data;
  },
  getVehicleById: async (id: string) => {
    const res = await api.get<ApiResponse<Vehicle>>(`/vehicles/${id}`);
    return res.data;
  },
  registerVehicle: async (data: any) => {
    const res = await api.post<ApiResponse<Vehicle>>('/vehicles', data);
    return res.data;
  },
  updateVehicle: async (id: string, data: any) => {
    const res = await api.put<ApiResponse<Vehicle>>(`/vehicles/${id}`, data);
    return res.data;
  },
  activateVehicle: async (id: string) => {
    const res = await api.post<ApiResponse<string>>(`/vehicles/${id}/activate`);
    return res.data;
  },
  deactivateVehicle: async (id: string, reason: string) => {
    const res = await api.post<ApiResponse<string>>(`/vehicles/${id}/deactivate`, { reason });
    return res.data;
  },
  archiveVehicle: async (id: string) => {
    const res = await api.post<ApiResponse<string>>(`/vehicles/${id}/archive`);
    return res.data;
  },
  deleteVehicle: async (id: string) => {
    const res = await api.delete<ApiResponse<string>>(`/vehicles/${id}`);
    return res.data;
  },
  getMovements: async (id: string, params?: { page?: number; pageSize?: number }) => {
    const res = await api.get<ApiResponse<PagedResult<VehicleMovement>>>(`/vehicles/${id}/movements`, { params });
    return res.data;
  },
  getAllMovements: async (params?: { search?: string; fromDate?: string; toDate?: string; direction?: string; gateId?: string; page?: number; pageSize?: number }) => {
    const res = await api.get<ApiResponse<PagedResult<VehicleMovement>>>('/vehicles/movements/all', { params });
    return res.data;
  },
  recordMovement: async (data: any) => {
    const res = await api.post<ApiResponse<VehicleMovement>>('/vehicles/movements', data);
    return res.data;
  },
};

// Visitors
export const visitorsApi = {
  getVisitors: async (params?: { search?: string; status?: string; expiringSoon?: boolean; currentlyInside?: boolean; page?: number; pageSize?: number }) => {
    const res = await api.get<ApiResponse<PagedResult<Visitor>>>('/visitors', { params });
    return res.data;
  },
  getVisitorById: async (id: string) => {
    const res = await api.get<ApiResponse<Visitor>>(`/visitors/${id}`);
    return res.data;
  },
  registerVisitor: async (data: any) => {
    const res = await api.post<ApiResponse<Visitor>>('/visitors', data);
    return res.data;
  },
  updateVisitor: async (id: string, data: any) => {
    const res = await api.put<ApiResponse<Visitor>>(`/visitors/${id}`, data);
    return res.data;
  },
  deleteVisitor: async (id: string) => {
    const res = await api.delete<ApiResponse<string>>(`/visitors/${id}`);
    return res.data;
  },
  approveVisitor: async (id: string, comments?: string) => {
    const res = await api.post<ApiResponse<string>>(`/visitors/${id}/approve`, { approved: true, comments });
    return res.data;
  },
  rejectVisitor: async (id: string, comments?: string) => {
    const res = await api.post<ApiResponse<string>>(`/visitors/${id}/reject`, { approved: false, comments });
    return res.data;
  },
  checkIn: async (data: { visitorId: string; gateId?: string; passNumber?: string; vehicleNumber?: string; remarks?: string }) => {
    const res = await api.post<ApiResponse<VisitorVisit>>('/visitors/checkin', data);
    return res.data;
  },
  checkOut: async (visitId: string, remarks?: string) => {
    const res = await api.post<ApiResponse<VisitorVisit>>(`/visitors/visits/${visitId}/checkout`, { remarks });
    return res.data;
  },
  getVisits: async (visitorId: string, params?: { page?: number; pageSize?: number }) => {
    const res = await api.get<ApiResponse<PagedResult<VisitorVisit>>>(`/visitors/${visitorId}/visits`, { params });
    return res.data;
  },
  getAllVisits: async (params?: { search?: string; fromDate?: string; toDate?: string; status?: string; gateId?: string; page?: number; pageSize?: number }) => {
    const res = await api.get<ApiResponse<PagedResult<VisitorVisit>>>('/visitors/visits/all', { params });
    return res.data;
  },
  getCurrentlyInside: async () => {
    const res = await api.get<ApiResponse<VisitorVisit[]>>('/visitors/currently-inside');
    return res.data;
  },
  getExpiringSoon: async (days: number = 1) => {
    const res = await api.get<ApiResponse<Visitor[]>>('/visitors/expiring-soon', { params: { days } });
    return res.data;
  },
};

// Employees
export const employeesApi = {
  getEmployees: async (params?: { search?: string; department?: string; status?: string; page?: number; pageSize?: number }) => {
    const res = await api.get<ApiResponse<PagedResult<Employee>>>('/employees', { params });
    return res.data;
  },
  getEmployeeById: async (id: string) => {
    const res = await api.get<ApiResponse<Employee>>(`/employees/${id}`);
    return res.data;
  },
  registerEmployee: async (data: any) => {
    const res = await api.post<ApiResponse<Employee>>('/employees', data);
    return res.data;
  },
  updateEmployee: async (id: string, data: any) => {
    const res = await api.put<ApiResponse<Employee>>(`/employees/${id}`, data);
    return res.data;
  },
  deleteEmployee: async (id: string) => {
    const res = await api.delete<ApiResponse<string>>(`/employees/${id}`);
    return res.data;
  },
  activateEmployee: async (id: string) => {
    const res = await api.post<ApiResponse<string>>(`/employees/${id}/activate`);
    return res.data;
  },
  deactivateEmployee: async (id: string, reason: string) => {
    const res = await api.post<ApiResponse<string>>(`/employees/${id}/deactivate`, JSON.stringify(reason), {
      headers: { 'Content-Type': 'application/json' },
    });
    return res.data;
  },
  getAttendanceHistory: async (id: string, params?: { page?: number; pageSize?: number }) => {
    const res = await api.get<ApiResponse<PagedResult<AttendanceEvent>>>(`/employees/${id}/attendance`, { params });
    return res.data;
  },
};

// Attendance
export const attendanceApi = {
  getSessions: async (params?: { date?: string; fromDate?: string; toDate?: string; search?: string; department?: string; page?: number; pageSize?: number }) => {
    const res = await api.get<ApiResponse<PagedResult<AttendanceSession>>>('/attendance/sessions', { params });
    return res.data;
  },
  ingestEvent: async (data: any) => {
    const res = await api.post<ApiResponse<AttendanceEvent>>('/attendance/events', data);
    return res.data;
  },
  correctAttendance: async (data: { attendanceSessionId: string; newInTime?: string; newOutTime?: string; reason: string }) => {
    const res = await api.post<ApiResponse<string>>('/attendance/corrections', data);
    return res.data;
  },
  getTodaySummary: async () => {
    const res = await api.get<ApiResponse<AttendanceSession[]>>('/attendance/today-summary');
    return res.data;
  },
};

// Masters
export const mastersApi = {
  getGates: async () => {
    const res = await api.get<ApiResponse<Gate[]>>('/masters/gates');
    return res.data;
  },
  createGate: async (data: any) => {
    const res = await api.post<ApiResponse<Gate>>('/masters/gates', data);
    return res.data;
  },
  updateGate: async (id: string, data: any) => {
    const res = await api.put<ApiResponse<Gate>>(`/masters/gates/${id}`, data);
    return res.data;
  },
  deleteGate: async (id: string) => {
    const res = await api.delete<ApiResponse<boolean>>(`/masters/gates/${id}`);
    return res.data;
  },
  configureGateHardware: async (data: {
    gateId: string;
    controllerIp: string;
    controllerPort: number;
    controllerRelay?: string;
    camera1Ip: string;
    camera1Port: number;
    camera2Ip: string;
    camera2Port: number;
    camera3Ip?: string;
    camera3Port?: number;
    camera4Ip?: string;
    camera4Port?: number;
    faceMachineIp?: string;
    faceMachinePort?: number;
  }) => {
    const res = await api.post<ApiResponse<Device[]>>('/masters/gates/configure-hardware', data);
    return res.data;
  },
  getDepartments: async () => {
    const res = await api.get<ApiResponse<Department[]>>('/masters/departments');
    return res.data;
  },
  createDepartment: async (data: any) => {
    const res = await api.post<ApiResponse<Department>>('/masters/departments', data);
    return res.data;
  },
  updateDepartment: async (id: string, data: any) => {
    const res = await api.put<ApiResponse<Department>>(`/masters/departments/${id}`, data);
    return res.data;
  },
  deleteDepartment: async (id: string) => {
    const res = await api.delete<ApiResponse<boolean>>(`/masters/departments/${id}`);
    return res.data;
  },
  getShifts: async () => {
    const res = await api.get<ApiResponse<Shift[]>>('/masters/shifts');
    return res.data;
  },
  getDevices: async () => {
    const res = await api.get<ApiResponse<Device[]>>('/masters/devices');
    return res.data;
  },
  createDevice: async (data: any) => {
    const res = await api.post<ApiResponse<Device>>('/masters/devices', data);
    return res.data;
  },
  updateDevice: async (id: string, data: any) => {
    const res = await api.put<ApiResponse<Device>>(`/masters/devices/${id}`, data);
    return res.data;
  },
  deleteDevice: async (id: string) => {
    const res = await api.delete<ApiResponse<boolean>>(`/masters/devices/${id}`);
    return res.data;
  },
  getSettings: async () => {
    const res = await api.get<ApiResponse<SystemSetting[]>>('/masters/settings');
    return res.data;
  },
  updateSetting: async (key: string, value: string) => {
    const res = await api.put<ApiResponse<boolean>>(`/masters/settings/${key}`, JSON.stringify(value), {
      headers: { 'Content-Type': 'application/json' },
    });
    return res.data;
  },
  // Merged Lane API
  getLanes: async () => {
    const res = await api.get<ApiResponse<Lane[]>>('/masters/lanes');
    return res.data;
  },
  createLane: async (data: any) => {
    const res = await api.post<ApiResponse<Lane>>('/masters/lanes', data);
    return res.data;
  },
  updateLane: async (id: string, data: any) => {
    const res = await api.put<ApiResponse<Lane>>(`/masters/lanes/${id}`, data);
    return res.data;
  },
  deleteLane: async (id: string) => {
    const res = await api.delete<ApiResponse<boolean>>(`/masters/lanes/${id}`);
    return res.data;
  },
  // Rank Master API
  getRanks: async () => {
    const res = await api.get<ApiResponse<Rank[]>>('/masters/ranks');
    return res.data;
  },
  createRank: async (data: Partial<Rank>) => {
    const res = await api.post<ApiResponse<Rank>>('/masters/ranks', data);
    return res.data;
  },
  updateRank: async (id: string, data: Partial<Rank>) => {
    const res = await api.put<ApiResponse<Rank>>(`/masters/ranks/${id}`, data);
    return res.data;
  },
  deleteRank: async (id: string) => {
    const res = await api.delete<ApiResponse<boolean>>(`/masters/ranks/${id}`);
    return res.data;
  },
  // Appointment Master API
  getAppointments: async () => {
    const res = await api.get<ApiResponse<Appointment[]>>('/masters/appointments');
    return res.data;
  },
  createAppointment: async (data: Partial<Appointment>) => {
    const res = await api.post<ApiResponse<Appointment>>('/masters/appointments', data);
    return res.data;
  },
  updateAppointment: async (id: string, data: Partial<Appointment>) => {
    const res = await api.put<ApiResponse<Appointment>>(`/masters/appointments/${id}`, data);
    return res.data;
  },
  deleteAppointment: async (id: string) => {
    const res = await api.delete<ApiResponse<boolean>>(`/masters/appointments/${id}`);
    return res.data;
  },
  // Visit Purpose Master API
  getVisitPurposes: async () => {
    const res = await api.get<ApiResponse<VisitPurpose[]>>('/masters/visit-purposes');
    return res.data;
  },
  createVisitPurpose: async (data: Partial<VisitPurpose>) => {
    const res = await api.post<ApiResponse<VisitPurpose>>('/masters/visit-purposes', data);
    return res.data;
  },
  updateVisitPurpose: async (id: string, data: Partial<VisitPurpose>) => {
    const res = await api.put<ApiResponse<VisitPurpose>>(`/masters/visit-purposes/${id}`, data);
    return res.data;
  },
  deleteVisitPurpose: async (id: string) => {
    const res = await api.delete<ApiResponse<boolean>>(`/masters/visit-purposes/${id}`);
    return res.data;
  },
};

// Dashboard
export const dashboardApi = {
  getSummary: async () => {
    const res = await api.get<ApiResponse<DashboardSummary>>('/dashboard/summary');
    return res.data;
  },
};

// Integration Simulation
export const integrationApi = {
  simulateAnpr: async (data: { plateNumber: string; confidence?: number; gateId?: string; deviceId?: string; cameraIp?: string; direction?: string; captureTime?: string }) => {
    const res = await api.post<ApiResponse<any>>('/integration/anpr-events', {
      ...data,
      captureTime: data.captureTime || new Date().toISOString(),
    });
    return res.data;
  },
  simulateFace: async (data: { armyNumber: string; direction: string; confidence?: number; gateId?: string }) => {
    const res = await api.post<ApiResponse<any>>('/integration/face-events', {
      ...data,
      captureTime: new Date().toISOString(),
    });
    return res.data;
  },
  triggerBarrier: async (data: { commandType: string; gateId?: string; deviceId?: string }) => {
    const res = await api.post<ApiResponse<any>>('/integration/barrier-commands', data);
    return res.data;
  },
  getDeviceHealth: async (deviceId: string) => {
    const res = await api.get<ApiResponse<any>>(`/integration/devices/${deviceId}/health`);
    return res.data;
  },
  getDeviceSync: async (deviceId: string) => {
    const res = await api.get<ApiResponse<any>>(`/integration/devices/${deviceId}/sync-status`);
    return res.data;
  },
  enrollBioface: async (data: { personId: string; name: string; photoBase64: string; personType?: string; terminalSn?: string; validUntil?: string }) => {
    const res = await api.post<ApiResponse<boolean>>('/integration/bioface/enroll', data);
    return res.data;
  },
  getBiofaceTerminals: async () => {
    const res = await api.get<ApiResponse<any[]>>('/integration/bioface/terminals');
    return res.data;
  },
  openBiofaceDoor: async (terminalSn?: string) => {
    const res = await api.post<ApiResponse<boolean>>('/integration/bioface/opendoor', null, { params: { terminalSn } });
    return res.data;
  },
  triggerBiofaceEnroll: async (data: { enrollId: number; name: string; terminalSn?: string; personId?: string; personType?: string }) => {
    const res = await api.post<ApiResponse<{ success: boolean; message: string; enrollId: number; terminalSn?: string; photoBase64?: string }>>('/integration/bioface/trigger-enroll', data);
    return res.data;
  },
  getBiofacePhoto: async (personId: string) => {
    const res = await api.get<ApiResponse<string>>(`/integration/bioface/person/${personId}/photo`);
    return res.data;
  },

  deleteBiofacePerson: async (personId: string, enrollId?: number, terminalSn?: string) => {
    const res = await api.delete<ApiResponse<boolean>>(`/integration/bioface/person/${personId}`, { params: { enrollId, terminalSn } });
    return res.data;
  },
  cleanAllBiofaceUsers: async (terminalSn?: string) => {
    const res = await api.post<ApiResponse<boolean>>('/integration/bioface/clean-all', null, { params: { terminalSn } });
    return res.data;
  },
  getBarrierControllerStatus: async () => {
    const res = await api.get<ApiResponse<any>>('/integration/barrier-controller/status');
    return res.data;
  },
  openBarrierViaController: async (data?: { vehicleNumber?: string; controllerIp?: string; controllerPort?: number; relayIndex?: number; pulseDurationMs?: number; triggerSource?: string }) => {
    const res = await api.post<ApiResponse<boolean>>('/integration/barrier-controller/open', {
      vehicleNumber: data?.vehicleNumber ?? '',
      controllerIp: data?.controllerIp,
      controllerPort: data?.controllerPort ?? 2000,
      relayIndex: data?.relayIndex ?? 1,
      pulseDurationMs: data?.pulseDurationMs,
      triggerSource: data?.triggerSource ?? 'Security Console Manual Override',
    });
    return res.data;
  },
  getBarrierLogs: async (limit: number = 50) => {
    const res = await api.get<ApiResponse<any[]>>('/integration/barrier-controller/logs', { params: { limit } });
    return res.data;
  },
};

// Reports
export const reportsApi = {
  exportCsv: async (type: string, fromDate?: string, toDate?: string, searchTerm?: string, gateId?: string) => {
    const params: Record<string, string> = {};
    if (fromDate) params.FromDate = fromDate;
    if (toDate) params.ToDate = toDate;
    if (searchTerm) params.SearchTerm = searchTerm;
    if (gateId) params.GateId = gateId;
    const res = await api.get(`/reports/${type}/export`, {
      params,
      responseType: 'blob',
    });
    return res.data;
  },
};

/**
 * Universal Authenticated Excel / CSV Downloader
 * Downloads verified reports through JWT Bearer authentication and triggers clean file save
 */
export const exportReportToExcel = async (
  type: 'vehicles' | 'visitors' | 'attendance',
  fromDate?: string,
  toDate?: string,
  searchTerm?: string,
  gateId?: string
) => {
  const blob = await reportsApi.exportCsv(type, fromDate, toDate, searchTerm, gateId);
  const url = window.URL.createObjectURL(new Blob([blob], { type: 'text/csv;charset=utf-8;' }));
  const link = document.createElement('a');
  link.href = url;
  const timestamp = new Date().toISOString().slice(0, 10);
  link.setAttribute('download', `${type}_report_${timestamp}.csv`);
  document.body.appendChild(link);
  link.click();
  link.parentNode?.removeChild(link);
  window.URL.revokeObjectURL(url);
};

// Audit Logs
export const auditApi = {
  getLogs: async (params?: { entityName?: string; action?: string; page?: number; pageSize?: number }) => {
    const res = await api.get<ApiResponse<PagedResult<AuditLog>>>('/audit/logs', { params });
    return res.data;
  },
};

export default api;
