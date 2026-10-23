import React from 'react';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { ThemeProvider } from './context/ThemeContext';
import { AuthProvider } from './context/AuthContext';
import { ProtectedRoute } from './components/auth/ProtectedRoute';
import { Layout } from './components/layout/Layout';

// Auth Page
import { LoginPage } from './pages/LoginPage';

// Master Pages
import { DashboardPage } from './pages/DashboardPage';
import { VehicleMasterPage } from './pages/VehicleMasterPage';
import { VisitorMasterPage } from './pages/VisitorMasterPage';
import { EmployeeMasterPage } from './pages/EmployeeMasterPage';
import { DepartmentsPage } from './pages/DepartmentsPage';
import { GatesPage } from './pages/GatesPage';
import { FaceDeviceMasterPage } from './pages/FaceDeviceMasterPage';
import { RankMasterPage } from './pages/RankMasterPage';

// Operations & Admin Pages
import { LiveMonitoringPage } from './pages/LiveMonitoringPage';
import { DeviceRegistryPage } from './pages/DeviceRegistryPage';
import { ReportsPage } from './pages/ReportsPage';
import { UsersPage } from './pages/UsersPage';
import { AuditLogsPage } from './pages/AuditLogsPage';
import { SystemSettingsPage } from './pages/SystemSettingsPage';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      refetchOnWindowFocus: false,
      staleTime: 5000,
    },
  },
});

export const App: React.FC = () => {
  return (
    <QueryClientProvider client={queryClient}>
      <ThemeProvider>
        <AuthProvider>
          <BrowserRouter>
            <Routes>
              {/* Public Authentication Route */}
              <Route path="/login" element={<LoginPage />} />

              {/* Protected Command Console Routes */}
              <Route
                path="/"
                element={
                  <ProtectedRoute>
                    <Layout />
                  </ProtectedRoute>
                }
              >
                <Route index element={<DashboardPage />} />

                {/* Masters */}
                <Route path="masters/ranks" element={<RankMasterPage />} />
                <Route path="masters/gates" element={<GatesPage />} />
                <Route path="masters/departments" element={<DepartmentsPage />} />

                <Route path="masters/face-devices" element={<FaceDeviceMasterPage />} />
                <Route path="masters/visitors" element={<VisitorMasterPage />} />
                <Route path="masters/employees" element={<EmployeeMasterPage />} />
                <Route path="masters/vehicles" element={<VehicleMasterPage />} />

                {/* Legacy Transactions Redirect to Reports */}
                <Route path="transactions/*" element={<Navigate to="/reports" replace />} />

                {/* Operations & Administration */}
                <Route path="monitoring" element={<LiveMonitoringPage />} />
                <Route path="devices" element={<DeviceRegistryPage />} />
                <Route path="reports" element={<ReportsPage />} />
                <Route path="users" element={<UsersPage />} />
                <Route path="audit" element={<AuditLogsPage />} />
                <Route path="settings" element={<SystemSettingsPage />} />

                {/* Catch-all */}
                <Route path="*" element={<Navigate to="/" replace />} />
              </Route>
            </Routes>
          </BrowserRouter>
        </AuthProvider>
      </ThemeProvider>
    </QueryClientProvider>
  );
};

export default App;
