import React from 'react';
import { NavLink } from 'react-router-dom';
import {
  LayoutDashboard,
  Car,
  UserCheck,
  Users,
  Building2,
  ShieldAlert,
  ScanFace,
  GitFork,
  Radio,
  FileBarChart,
  UserCog,
  History,
  Sliders,
  ChevronDown,
  LogOut,
  Award,
} from 'lucide-react';
import { useAuth } from '../../context/AuthContext';

interface SidebarProps {
  isOpen: boolean;
  onToggle: () => void;
}

export const Sidebar: React.FC<SidebarProps> = ({ isOpen }) => {
  const { logout } = useAuth();
  const [mastersOpen, setMastersOpen] = React.useState(true);

  const navClass = ({ isActive }: { isActive: boolean }) =>
    `flex items-center gap-3 px-3 py-2 rounded-md text-[13.5px] font-semibold tracking-normal transition ${
      isActive
        ? 'bg-[#e8f1fd] text-[#0a2540] shadow-2xs font-extrabold border-l-4 border-[#ea580c] dark:bg-slate-800 dark:text-white dark:border-amber-400'
        : 'text-slate-700 hover:text-[#0a2540] hover:bg-slate-100/80 dark:text-slate-300 dark:hover:bg-slate-800'
    }`;

  const iconClass = (isActive: boolean, fallbackColor: string = 'text-slate-600 dark:text-slate-400') =>
    `w-[18px] h-[18px] shrink-0 ${isActive ? 'text-[#ea580c] dark:text-amber-400' : fallbackColor}`;

  return (
    <aside
      className={`fixed top-0 left-0 z-40 h-screen transition-all duration-200 bg-white dark:bg-slate-900 border-r border-slate-200 dark:border-slate-800 flex flex-col shadow-xs ${
        isOpen ? 'w-64' : 'w-20'
      }`}
    >
      {/* Brand Header with Government Tricolor Accent Strip */}
      <div className="h-16 flex items-center px-4 border-b border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shrink-0 relative overflow-hidden">
        {/* Government Tricolor Top Accent Strip - 3.5px pure CSS ribbon */}
        <div className="absolute top-0 left-0 right-0 h-[3.5px] flex z-40">
          <div className="h-full flex-1 bg-[#ff9933]" />
          <div className="h-full flex-1 bg-white border-y border-slate-200" />
          <div className="h-full flex-1 bg-[#138808]" />
        </div>

        {isOpen ? (
          <div>
            <div className="flex items-center gap-2">
              <span className="font-black text-[#0a2540] dark:text-white text-lg tracking-wide">VMFRAM</span>
              <span className="text-xs bg-amber-50 text-amber-900 px-2 py-0.5 rounded font-extrabold border border-amber-300 shadow-2xs">
                Gate Access
              </span>
            </div>
            <p className="text-xs text-slate-500 dark:text-slate-400 font-medium">Security & Access Management</p>
          </div>
        ) : (
          <span className="font-black text-[#0a2540] text-lg tracking-wide">VM</span>
        )}
      </div>

      {/* Nav List */}
      <div className="flex-1 overflow-y-auto p-3 space-y-1.5 custom-scrollbar">
        {/* Dashboard */}
        <NavLink to="/" className={navClass}>
          {({ isActive }) => (
            <>
              <LayoutDashboard className={iconClass(isActive, 'text-blue-600')} />
              {isOpen && <span>Dashboard</span>}
            </>
          )}
        </NavLink>

        {/* Configuration Group */}
        <div className="pt-2">
          {isOpen && (
            <button
              onClick={() => setMastersOpen(!mastersOpen)}
              className="w-full flex items-center justify-between px-3.5 py-1.5 text-xs font-bold text-slate-500 dark:text-slate-400 uppercase tracking-wider hover:text-slate-800 transition"
            >
              <span>Configuration</span>
              <ChevronDown
                className={`w-4 h-4 transition-transform ${mastersOpen ? '' : '-rotate-90'}`}
              />
            </button>
          )}

          {(!isOpen || mastersOpen) && (
            <div className="space-y-1 mt-1">
              <NavLink to="/masters/ranks" className={navClass}>
                {({ isActive }) => (
                  <>
                    <Award className={iconClass(isActive, 'text-amber-600')} />
                    {isOpen && <span>Ranks</span>}
                  </>
                )}
              </NavLink>

              <NavLink to="/masters/gates" className={navClass}>
                {({ isActive }) => (
                  <>
                    <ShieldAlert className={iconClass(isActive, 'text-blue-700')} />
                    {isOpen && <span>Gates</span>}
                  </>
                )}
              </NavLink>

              <NavLink to="/masters/departments" className={navClass}>
                {({ isActive }) => (
                  <>
                    <Building2 className={iconClass(isActive, 'text-indigo-600')} />
                    {isOpen && <span>Departments</span>}
                  </>
                )}
              </NavLink>

              {/* Directories sub-header */}
              <div className="pt-3 pb-1 px-3.5 border-t border-slate-100 dark:border-slate-800 mt-2">
                <span className="text-xs font-bold uppercase tracking-wider text-slate-500 dark:text-slate-400">
                  {isOpen ? 'DIRECTORIES' : '—'}
                </span>
              </div>

              <NavLink to="/masters/visitors" className={navClass}>
                {({ isActive }) => (
                  <>
                    <UserCheck className={iconClass(isActive, 'text-emerald-600')} />
                    {isOpen && <span>Visitors</span>}
                  </>
                )}
              </NavLink>

              <NavLink to="/masters/employees" className={navClass}>
                {({ isActive }) => (
                  <>
                    <Users className={iconClass(isActive, 'text-sky-600')} />
                    {isOpen && <span>Employees</span>}
                  </>
                )}
              </NavLink>

              <NavLink to="/masters/vehicles" className={navClass}>
                {({ isActive }) => (
                  <>
                    <Car className={iconClass(isActive, 'text-amber-600')} />
                    {isOpen && <span>Vehicles</span>}
                  </>
                )}
              </NavLink>

              <NavLink to="/masters/face-devices" className={navClass}>
                {({ isActive }) => (
                  <>
                    <ScanFace className={iconClass(isActive, 'text-teal-600')} />
                    {isOpen && <span>Face Devices</span>}
                  </>
                )}
              </NavLink>
            </div>
          )}
        </div>

        {/* Operations */}
        <div className="pt-3">
          {isOpen && (
            <div className="px-3.5 py-1 text-xs font-bold text-slate-500 dark:text-slate-400 uppercase tracking-wider">
              OPERATIONS
            </div>
          )}
          <div className="space-y-1 mt-1">
            <NavLink to="/monitoring" className={navClass}>
              {({ isActive }) => (
                <>
                  <Radio className={iconClass(isActive, 'text-rose-600 animate-pulse')} />
                  {isOpen && <span>Live Monitoring</span>}
                </>
              )}
            </NavLink>

            <NavLink to="/devices" className={navClass}>
              {({ isActive }) => (
                <>
                  <GitFork className={iconClass(isActive, 'text-indigo-600')} />
                  {isOpen && <span>Devices & Lanes</span>}
                </>
              )}
            </NavLink>

            <NavLink to="/reports" className={navClass}>
              {({ isActive }) => (
                <>
                  <FileBarChart className={iconClass(isActive, 'text-emerald-700')} />
                  {isOpen && <span>Reports</span>}
                </>
              )}
            </NavLink>
          </div>
        </div>

        {/* Administration */}
        <div className="pt-3">
          {isOpen && (
            <div className="px-3.5 py-1 text-xs font-bold text-slate-500 dark:text-slate-400 uppercase tracking-wider">
              ADMINISTRATION
            </div>
          )}
          <div className="space-y-1 mt-1">
            <NavLink to="/users" className={navClass}>
              {({ isActive }) => (
                <>
                  <UserCog className={iconClass(isActive, 'text-blue-600')} />
                  {isOpen && <span>Users</span>}
                </>
              )}
            </NavLink>

            <NavLink to="/audit" className={navClass}>
              {({ isActive }) => (
                <>
                  <History className={iconClass(isActive, 'text-amber-700')} />
                  {isOpen && <span>Audit Logs</span>}
                </>
              )}
            </NavLink>

            <NavLink to="/settings" className={navClass}>
              {({ isActive }) => (
                <>
                  <Sliders className={iconClass(isActive, 'text-slate-600')} />
                  {isOpen && <span>Settings</span>}
                </>
              )}
            </NavLink>

            <button
              onClick={logout}
              className="w-full flex items-center gap-3 px-3 py-2 rounded-md text-[13.5px] font-semibold text-slate-800 hover:text-rose-600 hover:bg-rose-50 dark:text-slate-200 dark:hover:bg-rose-950/40 transition text-left cursor-pointer mt-2"
              title="Sign Out"
            >
              <LogOut className="w-[18px] h-[18px] shrink-0 text-rose-500" />
              {isOpen && <span>Sign Out</span>}
            </button>
          </div>
        </div>
      </div>

      {/* Footer Info */}
      {isOpen && (
        <div className="px-3.5 py-2.5 border-t border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 text-xs text-slate-500 flex items-center justify-between shrink-0">
          <div className="flex items-center gap-2">
            <span className="w-2.5 h-2.5 rounded-full bg-emerald-500 animate-pulse"></span>
            <span className="text-emerald-800 dark:text-emerald-400 font-bold text-xs">System Online</span>
          </div>
          <span className="text-slate-400 font-mono text-[11px]">v1.0</span>
        </div>
      )}
    </aside>
  );
};
