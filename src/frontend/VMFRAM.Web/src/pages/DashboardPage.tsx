import React, { useState, useEffect } from 'react';
import {
  Car,
  UserCheck,
  Users,
  Radio,
  ArrowDownLeft,
  ArrowUpRight,
  Clock,
  Cpu,
  Activity,
} from 'lucide-react';
import {
  ResponsiveContainer,
  AreaChart,
  Area,
  XAxis,
  YAxis,
  Tooltip,
  CartesianGrid,
} from 'recharts';
import { dashboardApi } from '../services/api';
import { getSignalRConnection } from '../services/signalr';
import type { DashboardSummary } from '../types';

export const DashboardPage: React.FC = () => {
  const [data, setData] = useState<DashboardSummary | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  const fetchSummary = async () => {
    try {
      const res = await dashboardApi.getSummary();
      if (res.success) {
        setData(res.data);
      }
    } catch (err) {
      console.error('Failed to load dashboard summary', err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    fetchSummary();

    const conn = getSignalRConnection();
    const handleUpdate = () => {
      fetchSummary();
    };

    conn.on('VehicleRegistered', handleUpdate);
    conn.on('VehicleMovementRecorded', handleUpdate);
    conn.on('VisitorCheckIn', handleUpdate);
    conn.on('VisitorCheckOut', handleUpdate);
    conn.on('AttendanceRecorded', handleUpdate);
    conn.on('AnprEventReceived', handleUpdate);
    conn.on('FaceEventReceived', handleUpdate);
    conn.on('GateStatusChanged', handleUpdate);
    conn.on('LanePulseFired', handleUpdate);

    // Continuous 3-second live auto-refresh for checkpoint throughput telemetry
    const interval = setInterval(() => {
      dashboardApi.getSummary().then((res) => {
        if (res.success) {
          setData(res.data);
        }
      }).catch(() => {});
    }, 3000);

    return () => {
      clearInterval(interval);
      conn.off('VehicleRegistered', handleUpdate);
      conn.off('VehicleMovementRecorded', handleUpdate);
      conn.off('VisitorCheckIn', handleUpdate);
      conn.off('VisitorCheckOut', handleUpdate);
      conn.off('AttendanceRecorded', handleUpdate);
      conn.off('AnprEventReceived', handleUpdate);
      conn.off('FaceEventReceived', handleUpdate);
      conn.off('GateStatusChanged', handleUpdate);
      conn.off('LanePulseFired', handleUpdate);
    };
  }, []);

  if (isLoading || !data) {
    return (
      <div className="flex items-center justify-center min-h-[60vh] text-purple-600">
        <Activity className="w-8 h-8 animate-spin" />
        <span className="ml-3 font-bold text-slate-800">Synchronizing Command Dashboard...</span>
      </div>
    );
  }

  return (
    <div className="space-y-2.5">
      {/* Top Status Alert Banner - Compact & Clean */}
      <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 border-l-4 border-l-emerald-600 rounded-md py-1.5 px-3 flex flex-wrap items-center justify-between gap-2 shadow-2xs">
        <div className="flex items-center gap-2">
          <Activity className="w-4 h-4 text-blue-900 dark:text-blue-400" />
          <h4 className="text-xs font-bold text-slate-900 dark:text-white">
            Gate Access System Active
          </h4>
        </div>
        <div className="flex items-center gap-3 text-xs font-mono font-bold">
          <span className="text-emerald-700 dark:text-emerald-400 flex items-center gap-1.5 bg-emerald-50 dark:bg-emerald-950/60 border border-emerald-300 dark:border-emerald-800 px-2 py-0.5 rounded">
            <span className="w-1.5 h-1.5 rounded-full bg-emerald-500 animate-pulse"></span>
            Authorized: {data.authorizedAttemptsToday}
          </span>
          <span className="text-slate-300 dark:text-slate-700">|</span>
          <span className="text-rose-700 dark:text-rose-400 flex items-center gap-1.5 bg-rose-50 dark:bg-rose-950/60 border border-rose-300 dark:border-rose-800 px-2 py-0.5 rounded">
            Denied: {data.deniedAttemptsToday}
          </span>
        </div>
      </div>

      {/* KPI Cards Grid - Compact Official Cards */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-2.5">
        {/* Vehicles Inside Card */}
        <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 border-t-4 border-t-amber-500 p-2.5 sm:p-3 rounded-md shadow-2xs hover:border-amber-400 transition">
          <div className="flex items-center justify-between">
            <span className="text-xs font-bold text-slate-600 dark:text-slate-400">Vehicles Inside</span>
            <Car className="w-4 h-4 text-amber-600 dark:text-amber-400" />
          </div>
          <div className="mt-1 flex items-baseline gap-1.5">
            <span className="text-2xl sm:text-[26px] font-black text-[#0a2540] dark:text-white tracking-tight leading-none">
              {data.vehiclesCurrentlyInside}
            </span>
            <span className="text-xs text-slate-500 dark:text-slate-400 font-medium">
              / {data.totalRegisteredVehicles} Total
            </span>
          </div>
          <div className="mt-2 pt-1.5 border-t border-slate-100 dark:border-slate-800 flex items-center justify-between text-xs text-slate-700 dark:text-slate-300">
            <span className="flex items-center gap-1 text-emerald-700 dark:text-emerald-400 font-bold font-mono text-[11px]">
              <ArrowDownLeft className="w-3 h-3" /> {data.vehiclesEnteredToday} In
            </span>
            <span className="flex items-center gap-1 text-blue-700 dark:text-blue-400 font-bold font-mono text-[11px]">
              <ArrowUpRight className="w-3 h-3" /> {data.vehiclesExitedToday} Out
            </span>
          </div>
        </div>

        {/* Visitors Card */}
        <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 border-t-4 border-t-emerald-600 p-2.5 sm:p-3 rounded-md shadow-2xs hover:border-emerald-400 transition">
          <div className="flex items-center justify-between">
            <span className="text-xs font-bold text-slate-600 dark:text-slate-400">Visitors Inside</span>
            <UserCheck className="w-4 h-4 text-emerald-600 dark:text-emerald-400" />
          </div>
          <div className="mt-1 flex items-baseline gap-1.5">
            <span className="text-2xl sm:text-[26px] font-black text-[#0a2540] dark:text-white tracking-tight leading-none">
              {data.visitorsCurrentlyInside}
            </span>
            <span className="text-xs text-slate-500 dark:text-slate-400 font-medium">
              / {data.totalRegisteredVisitors} Passes
            </span>
          </div>
          <div className="mt-2 pt-1.5 border-t border-slate-100 dark:border-slate-800 flex items-center justify-between text-xs text-slate-700 dark:text-slate-300">
            <span className="flex items-center gap-1 text-amber-700 dark:text-amber-400 font-bold font-mono text-[11px]">
              <Clock className="w-3 h-3" /> {data.permissionsExpiringSoon} Expiring
            </span>
            <span className="text-blue-900 dark:text-blue-400 font-bold font-mono text-[11px]">
              {data.pendingVisitorApprovals} Pending
            </span>
          </div>
        </div>

        {/* Employees Attendance Card */}
        <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 border-t-4 border-t-blue-700 p-2.5 sm:p-3 rounded-md shadow-2xs hover:border-blue-400 transition">
          <div className="flex items-center justify-between">
            <span className="text-xs font-bold text-slate-600 dark:text-slate-400">Employees Present</span>
            <Users className="w-4 h-4 text-blue-700 dark:text-blue-400" />
          </div>
          <div className="mt-1 flex items-baseline gap-1.5">
            <span className="text-2xl sm:text-[26px] font-black text-[#0a2540] dark:text-white tracking-tight leading-none">
              {data.employeesPresentToday}
            </span>
            <span className="text-xs text-slate-500 dark:text-slate-400 font-medium">
              / {data.totalRegisteredEmployees} Total
            </span>
          </div>
          <div className="mt-2 pt-1.5 border-t border-slate-100 dark:border-slate-800 flex items-center justify-between text-xs font-mono font-bold text-slate-700 dark:text-slate-300">
            <span className="text-emerald-700 dark:text-emerald-400 text-[11px]">{data.employeesPresentToday} Active Today</span>
            <span className="text-blue-900 dark:text-blue-400 text-[11px]">Authorized Staff</span>
          </div>
        </div>

        {/* Device Health Card */}
        <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 border-t-4 border-t-teal-600 p-2.5 sm:p-3 rounded-md shadow-2xs hover:border-teal-400 transition">
          <div className="flex items-center justify-between">
            <span className="text-xs font-bold text-slate-600 dark:text-slate-400">Gate Terminals</span>
            <Cpu className="w-4 h-4 text-teal-600 dark:text-teal-400" />
          </div>
          <div className="mt-1 flex items-baseline gap-1.5">
            <span className="text-2xl sm:text-[26px] font-black text-[#0a2540] dark:text-white tracking-tight leading-none">
              {data.onlineDevicesCount}
            </span>
            <span className="text-xs text-slate-500 dark:text-slate-400 font-medium">
              / {data.totalDevicesCount} Online
            </span>
          </div>
          <div className="mt-2 pt-1.5 border-t border-slate-100 dark:border-slate-800 flex items-center justify-between text-xs text-slate-700 dark:text-slate-300">
            <span className="text-emerald-700 dark:text-emerald-400 font-bold flex items-center gap-1 text-[11px]">
              <span className="w-1.5 h-1.5 rounded-full bg-emerald-500"></span>
              All Online
            </span>
            <span className="text-slate-500 font-semibold text-[11px]">Connected</span>
          </div>
        </div>
      </div>

      {/* Main Charts & Feed Row - Sized to fit screen with Zero Scroll */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-2.5">
        {/* Hourly Trend Chart */}
        <div className="lg:col-span-2 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 border-t-4 border-t-[#0a2540] rounded-md p-3 shadow-2xs flex flex-col justify-between">
          <div>
            <div className="flex items-center justify-between mb-1.5 flex-wrap gap-2">
              <div>
                <h3 className="text-xs sm:text-sm font-extrabold text-[#0a2540] dark:text-white uppercase tracking-wider">
                  Gate Activity Hourly Volume
                </h3>
                <p className="text-[11px] text-slate-500 dark:text-slate-400">
                  Traffic distribution across operational shifts
                </p>
              </div>
              <div className="flex items-center gap-3 text-xs font-semibold">
                <span className="flex items-center gap-1.5 text-blue-900 dark:text-blue-400">
                  <span className="w-2.5 h-2.5 bg-blue-700 rounded-full"></span> Vehicles
                </span>
                <span className="flex items-center gap-1.5 text-emerald-700 dark:text-emerald-400">
                  <span className="w-2.5 h-2.5 bg-emerald-600 rounded-full"></span> Visitors
                </span>
                <span className="flex items-center gap-1.5 text-amber-700 dark:text-amber-400">
                  <span className="w-2.5 h-2.5 bg-amber-500 rounded-full"></span> Personnel
                </span>
              </div>
            </div>

            {/* Calibrated Chart Height: Exactly fills available space without triggering page scroll */}
            <div className="h-[220px] sm:h-[235px] lg:h-[250px] w-full pt-1">
              <ResponsiveContainer width="100%" height="100%">
                <AreaChart data={data.hourlyTrend} margin={{ top: 5, right: 10, left: -25, bottom: 0 }}>
                  <defs>
                    <linearGradient id="colorVehicles" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="5%" stopColor="#1e3a8a" stopOpacity={0.45} />
                      <stop offset="95%" stopColor="#1e3a8a" stopOpacity={0.0} />
                    </linearGradient>
                    <linearGradient id="colorVisitors" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="5%" stopColor="#059669" stopOpacity={0.45} />
                      <stop offset="95%" stopColor="#059669" stopOpacity={0.0} />
                    </linearGradient>
                  </defs>
                  <CartesianGrid strokeDasharray="3 3" stroke="#cbd5e1" opacity={0.6} />
                  <XAxis dataKey="hour" stroke="#475569" fontSize={11} fontStyle="bold" />
                  <YAxis stroke="#475569" fontSize={11} fontStyle="bold" />
                  <Tooltip
                    contentStyle={{
                      backgroundColor: '#ffffff',
                      borderColor: '#cbd5e1',
                      borderRadius: '6px',
                      fontSize: '11px',
                      color: '#0f172a',
                      boxShadow: '0 4px 6px -1px rgba(0, 0, 0, 0.1)',
                      fontWeight: 600,
                      padding: '6px 10px',
                    }}
                  />
                  <Area
                    type="monotone"
                    dataKey="vehicles"
                    stroke="#1e3a8a"
                    strokeWidth={2}
                    fillOpacity={1}
                    fill="url(#colorVehicles)"
                  />
                  <Area
                    type="monotone"
                    dataKey="visitors"
                    stroke="#059669"
                    strokeWidth={2}
                    fillOpacity={1}
                    fill="url(#colorVisitors)"
                  />
                </AreaChart>
              </ResponsiveContainer>
            </div>
          </div>
        </div>

        {/* Gate Breakdown - Live Checkpoint Volume */}
        <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 border-t-4 border-t-[#ea580c] rounded-md p-3 shadow-2xs flex flex-col justify-between">
          <div>
            <div className="flex items-center justify-between mb-2">
              <div className="flex items-center gap-1.5">
                <span className="relative flex h-2 w-2">
                  <span className="animate-ping absolute inline-flex h-full w-full rounded-full bg-emerald-500 opacity-75"></span>
                  <span className="relative inline-flex rounded-full h-2 w-2 bg-emerald-600"></span>
                </span>
                <h3 className="text-xs sm:text-sm font-extrabold text-[#0a2540] dark:text-white uppercase tracking-wider">
                  Checkpoint Volume
                </h3>
              </div>
              <div className="flex items-center gap-1 text-[11px] font-mono text-emerald-700 dark:text-emerald-400 font-bold bg-emerald-50 border border-emerald-300 px-1.5 py-0.5 rounded">
                <Radio className="w-3 h-3 animate-pulse text-emerald-600" />
                <span>LIVE FEED</span>
              </div>
            </div>

            <div className="space-y-2">
              {data.gateActivity.map((gate, i) => {
                const totalBaseOps = data.gateActivity.reduce(
                  (acc, g) => acc + g.vehicleMovements + g.visitorMovements + g.employeeCheckins,
                  0
                );
                const gateOps = gate.vehicleMovements + gate.visitorMovements + gate.employeeCheckins;
                const percentage = totalBaseOps > 0 ? Math.round((gateOps / totalBaseOps) * 100) : 0;

                return (
                  <div
                    key={i}
                    className="p-2 bg-slate-50 dark:bg-slate-800/70 border border-slate-200 dark:border-slate-700 rounded hover:border-blue-400 transition shadow-2xs"
                  >
                    <div className="flex items-center justify-between mb-1">
                      <div className="flex items-center gap-1.5 min-w-0">
                        <span className="w-2 h-2 rounded-full bg-emerald-600 shrink-0"></span>
                        <span className="text-xs font-extrabold text-slate-900 dark:text-white truncate max-w-[150px]">
                          {gate.gateName}
                        </span>
                      </div>
                      <div className="flex items-center gap-2 shrink-0">
                        <span className="text-xs font-mono font-bold text-slate-700 dark:text-slate-300">
                          {percentage}%
                        </span>
                        <span className="text-xs font-mono text-blue-900 dark:text-blue-400 font-black">
                          {gateOps} Ops
                        </span>
                      </div>
                    </div>

                    <div className="w-full bg-slate-200 dark:bg-slate-700 h-1.5 rounded-full overflow-hidden mb-1.5">
                      <div
                        className="bg-gradient-to-r from-blue-800 via-amber-500 to-emerald-600 h-full transition-all duration-700"
                        style={{ width: `${percentage}%` }}
                      />
                    </div>

                    <div className="grid grid-cols-3 gap-1 text-[11px] text-slate-600 dark:text-slate-400 font-bold font-mono">
                      <div>Veh: <span className="text-slate-900 dark:text-white font-black">{gate.vehicleMovements}</span></div>
                      <div>Vis: <span className="text-slate-900 dark:text-white font-black">{gate.visitorMovements}</span></div>
                      <div>Staff: <span className="text-slate-900 dark:text-white font-black">{gate.employeeCheckins}</span></div>
                    </div>
                  </div>
                );
              })}
            </div>
          </div>

          <div className="mt-2.5 pt-2 border-t border-slate-200 dark:border-slate-800/80 flex items-center justify-between text-[11px] font-mono">
            <span className="text-slate-800 dark:text-slate-200 font-bold flex items-center gap-1.5">
              <span className="w-2 h-2 rounded-full bg-emerald-600 animate-pulse"></span>
              {data.gateActivity.length} Gate Checkpoints
            </span>
            <span className="text-blue-950 dark:text-blue-400 font-black">
              {data.gateActivity.reduce((acc, g) => acc + g.vehicleMovements + g.visitorMovements + g.employeeCheckins, 0)} Total Ops Today
            </span>
          </div>
        </div>
      </div>
    </div>
  );
};
