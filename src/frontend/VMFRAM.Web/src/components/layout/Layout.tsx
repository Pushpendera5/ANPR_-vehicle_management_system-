import React, { useState, useEffect } from 'react';
import { Outlet, useLocation } from 'react-router-dom';
import { Sidebar } from './Sidebar';
import { Header } from './Header';
import { startSignalR } from '../../services/signalr';

export const Layout: React.FC = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const location = useLocation();

  useEffect(() => {
    startSignalR();
  }, []);

  const getPageTitle = (pathname: string) => {
    if (pathname === '/') return 'Dashboard';
    if (pathname.includes('/masters/vehicles')) return 'Vehicles';
    if (pathname.includes('/masters/visitors')) return 'Visitors';
    if (pathname.includes('/masters/employees')) return 'Employees';
    if (pathname.includes('/masters/departments')) return 'Departments';
    if (pathname.includes('/masters/gates')) return 'Gates';
    if (pathname.includes('/masters/face-devices')) return 'Face Devices';
    if (pathname.includes('/masters/ranks')) return 'Ranks';
    if (pathname.includes('/monitoring')) return 'Live Monitoring';
    if (pathname.includes('/devices')) return 'Devices';
    if (pathname.includes('/reports')) return 'Reports';
    if (pathname.includes('/users')) return 'Users';
    if (pathname.includes('/audit')) return 'Audit Logs';
    if (pathname.includes('/settings')) return 'Settings';
    return 'Dashboard';
  };

  return (
    <div className="min-h-screen bg-slate-50 dark:bg-slate-950 text-slate-800 dark:text-slate-100 flex transition-colors duration-150">
      <Sidebar isOpen={sidebarOpen} onToggle={() => setSidebarOpen(!sidebarOpen)} />
      <div className={`flex-1 flex flex-col transition-all duration-200 ${sidebarOpen ? 'ml-64' : 'ml-20'}`}>
        <Header onToggleSidebar={() => setSidebarOpen(!sidebarOpen)} title={getPageTitle(location.pathname)} />
        <main className="flex-1 p-2.5 sm:p-3 overflow-y-auto">
          <Outlet />
        </main>
      </div>
    </div>
  );
};
