import React, { useState, useEffect } from 'react';
import {
  FileBarChart,
  Car,
  UserCheck,
  Users,
  FileSpreadsheet,
  Calendar,
  Clock,
  Camera,
  Search,
  RotateCcw,
} from 'lucide-react';
import { vehiclesApi, visitorsApi, attendanceApi, reportsApi, exportReportToExcel } from '../services/api';
import type { VehicleMovement, VisitorVisit, AttendanceSession } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { StatusBadge } from '../components/common/StatusBadge';
import { Modal } from '../components/common/Modal';
import { formatIstDateTime, formatIstDate, formatIstTime } from '../utils/dateUtils';

type ReportType = 'vehicles' | 'visitors' | 'attendance';

export const ReportsPage: React.FC = () => {
  const [reportType, setReportType] = useState<ReportType>('vehicles');
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const [searchTerm, setSearchTerm] = useState('');
  const [debouncedSearch, setDebouncedSearch] = useState('');

  // Data states
  const [vehicleMovements, setVehicleMovements] = useState<VehicleMovement[]>([]);
  const [visitorVisits, setVisitorVisits] = useState<VisitorVisit[]>([]);
  const [attendanceSessions, setAttendanceSessions] = useState<AttendanceSession[]>([]);

  const [isLoading, setIsLoading] = useState(true);
  const [isExporting, setIsExporting] = useState(false);
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [selectedPhoto, setSelectedPhoto] = useState<VehicleMovement | null>(null);

  // Debounce search
  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedSearch(searchTerm);
      setPage(1);
    }, 250);
    return () => clearTimeout(timer);
  }, [searchTerm]);

  // Load report data based on active report type, filters & smart search
  const loadReportData = async () => {
    setIsLoading(true);
    try {
      const fromIso = fromDate ? new Date(fromDate).toISOString() : undefined;
      const toIso = toDate ? new Date(toDate).toISOString() : undefined;
      const searchVal = debouncedSearch.trim() || undefined;

      if (reportType === 'vehicles') {
        const res = await vehiclesApi.getAllMovements({
          search: searchVal,
          fromDate: fromIso,
          toDate: toIso,
          page,
          pageSize: 15,
        });
        if (res.success && res.data) {
          setVehicleMovements(res.data.items);
          setTotalCount(res.data.totalCount);
        }
      } else if (reportType === 'visitors') {
        const res = await visitorsApi.getAllVisits({
          search: searchVal,
          fromDate: fromIso,
          toDate: toIso,
          page,
          pageSize: 15,
        });
        if (res.success && res.data) {
          setVisitorVisits(res.data.items);
          setTotalCount(res.data.totalCount);
        }
      } else if (reportType === 'attendance') {
        const res = await attendanceApi.getSessions({
          search: searchVal,
          fromDate: fromIso,
          toDate: toIso,
          page,
          pageSize: 15,
        });
        if (res.success && res.data) {
          setAttendanceSessions(res.data.items);
          setTotalCount(res.data.totalCount);
        }
      }
    } catch (err) {
      console.error('Failed to load report preview data', err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    setPage(1);
    loadReportData();
  }, [reportType, debouncedSearch]);

  useEffect(() => {
    loadReportData();
  }, [page]);

  const handleDownloadCsv = async () => {
    try {
      setIsExporting(true);
      await exportReportToExcel(
        reportType,
        fromDate ? new Date(fromDate).toISOString() : undefined,
        toDate ? new Date(toDate).toISOString() : undefined,
        debouncedSearch.trim() || undefined
      );
    } catch (err) {
      console.error('Failed to export CSV report', err);
      alert('Failed to download report. Please check authentication and network connection.');
    } finally {
      setIsExporting(false);
    }
  };

  const handleResetFilters = () => {
    setSearchTerm('');
    setDebouncedSearch('');
    setFromDate('');
    setToDate('');
    setPage(1);
  };

  // Vehicle columns
  const vehicleColumns: Column<VehicleMovement>[] = [
    {
      header: 'Movement Time (IST)',
      render: (m) => (
        <span className="font-mono text-xs text-slate-700 dark:text-slate-300 font-medium whitespace-nowrap">
          {formatIstDateTime(m.movementTime)}
        </span>
      ),
    },
    {
      header: 'Vehicle Number',
      render: (m) => (
        <span className="font-mono font-bold text-slate-800 dark:text-slate-100 text-xs">
          {m.vehicleNumber}
        </span>
      ),
    },
    {
      header: 'Vehicle Type',
      render: (m) => (
        <span className="text-xs text-slate-600 dark:text-slate-400 font-medium">
          {m.vehicleType || '—'}
        </span>
      ),
    },
    {
      header: 'Unit / Branch',
      render: (m) => (
        <span className="text-xs text-slate-700 dark:text-slate-300 font-medium">
          {m.ownerOrganisation || '—'}
        </span>
      ),
    },
    {
      header: 'Owner / Officer Name',
      render: (m) => (
        <span className="text-xs font-semibold text-slate-900 dark:text-white">
          {m.ownerName || '—'}
        </span>
      ),
    },
    {
      header: 'Direction',
      render: (m) => (
        <span
          className={`font-mono font-bold text-xs ${
            m.direction === 'IN'
              ? 'text-emerald-600 dark:text-emerald-400'
              : 'text-rose-600 dark:text-rose-400'
          }`}
        >
          {m.direction}
        </span>
      ),
    },
    {
      header: 'Gate Checkpoint',
      accessor: 'gateName',
      className: 'text-slate-800 dark:text-slate-200 text-xs font-semibold',
    },
    {
      header: 'Access Decision',
      render: (m) => <StatusBadge status={m.decision} />,
    },
    {
      header: 'Barrier Status',
      render: (m) => (
        <span className={`font-mono text-xs font-semibold ${m.barrierStatus === 'Opened' ? 'text-emerald-600 dark:text-emerald-400' : 'text-slate-500 dark:text-slate-400'}`}>
          {m.barrierStatus || 'Closed'}
        </span>
      ),
    },
    {
      header: 'Photo',
      render: (m) => (
        <button
          onClick={() => setSelectedPhoto(m)}
          className="flex items-center gap-1.5 text-purple-600 hover:text-purple-700 dark:text-purple-400 font-bold text-xs transition cursor-pointer"
          title="Click to view camera photo"
        >
          {m.plateImageUrl ? (
            <img
              src={m.plateImageUrl}
              alt={m.vehicleNumber}
              className="w-8 h-5 object-cover border border-purple-500/40 rounded hover:opacity-90"
            />
          ) : (
            <span className="flex items-center gap-1 hover:underline">
              <Camera className="w-3.5 h-3.5" />
              <span>View</span>
            </span>
          )}
        </button>
      ),
    },
  ];

  // Visitor columns
  const visitorColumns: Column<VisitorVisit>[] = [
    {
      header: 'Pass Number',
      render: (v) => (
        <span className="font-mono font-bold text-purple-600 dark:text-purple-400 text-xs block">{v.passNumber || v.visitNumber}</span>
      ),
    },
    {
      header: 'Visitor Name',
      render: (v) => (
        <span className="text-xs font-bold text-slate-900 dark:text-white block">{v.visitorName}</span>
      ),
    },
    {
      header: 'ID Type',
      render: (v) => (
        <span className="text-xs text-slate-700 dark:text-slate-300 font-medium">
          {v.idType || 'Aadhaar'}
        </span>
      ),
    },
    {
      header: 'ID Number',
      render: (v) => (
        <span className="font-mono text-xs font-semibold text-slate-800 dark:text-slate-200">
          {v.visitorIdNumber}
        </span>
      ),
    },
    {
      header: 'Mobile Number',
      render: (v) => (
        <span className="font-mono text-xs text-slate-700 dark:text-slate-300 font-medium">{v.mobileNumber || '—'}</span>
      ),
    },
    {
      header: 'Host Officer',
      accessor: 'hostName',
      className: 'text-slate-800 dark:text-slate-200 text-xs font-bold',
    },
    {
      header: 'Host Department',
      render: (v) => (
        <span className="text-xs text-slate-700 dark:text-slate-300 font-medium">{v.hostDepartment || '—'}</span>
      ),
    },
    {
      header: 'Purpose of Visit',
      accessor: 'purpose',
      className: 'text-slate-600 dark:text-slate-300 text-xs font-medium',
    },
    {
      header: 'Gate Checkpoint',
      render: (v) => (
        <div>
          <span className="font-semibold text-slate-800 dark:text-slate-200 block text-xs">{v.gateName || 'Main Gate'}</span>
          <span className="text-[11px] text-slate-500 dark:text-slate-400 block">{v.gateLocation || 'Perimeter Entrance'}</span>
        </div>
      ),
    },
    {
      header: 'In Time (IST)',
      render: (v) => (
        <div className="flex items-center gap-1 font-mono text-xs text-emerald-600 dark:text-emerald-400 whitespace-nowrap">
          <Clock className="w-3 h-3 shrink-0" />
          <span>{formatIstTime(v.inTime)}</span>
        </div>
      ),
    },
    {
      header: 'Out Time (IST)',
      render: (v) => (
        <span className="font-mono text-xs text-blue-600 dark:text-blue-400 whitespace-nowrap">
          {formatIstTime(v.outTime)}
        </span>
      ),
    },
    {
      header: 'Status',
      render: (v) => (
        <span
          className={`inline-flex items-center gap-1 text-xs font-bold ${
            v.status === 'Inside' || v.status === '1' ? 'text-emerald-600 dark:text-emerald-400' : 'text-slate-500'
          }`}
        >
          <span className="w-1.5 h-1.5 rounded-full bg-current"></span>
          {v.status === 'Inside' || v.status === '1' ? 'Inside Compound' : 'Departed'}
        </span>
      ),
    },
  ];

  // Attendance columns
  const attendanceColumns: Column<AttendanceSession>[] = [
    {
      header: 'Date (IST)',
      render: (s) => (
        <span className="font-mono text-xs text-slate-700 dark:text-slate-300 font-semibold whitespace-nowrap">
          {formatIstDate(s.date)}
        </span>
      ),
    },
    {
      header: 'Army Number',
      accessor: 'armyNumber',
      className: 'font-mono font-bold text-purple-600 dark:text-purple-400 text-xs',
    },
    {
      header: 'Rank',
      render: (s) => (
        <span className="text-xs font-semibold text-slate-800 dark:text-slate-200">{s.rank || '—'}</span>
      ),
    },
    {
      header: 'Personnel Name',
      render: (s) => (
        <span className="text-xs font-bold text-slate-900 dark:text-white">{s.employeeName}</span>
      ),
    },
    {
      header: 'Unit / Branch',
      accessor: 'unitBranch',
      className: 'text-slate-800 dark:text-slate-200 text-xs font-medium',
    },
    {
      header: 'Appointment',
      render: (s) => (
        <span className="text-xs text-slate-700 dark:text-slate-300 font-medium">{s.appointment || '—'}</span>
      ),
    },
    {
      header: 'Shift Plan',
      accessor: 'shiftName',
      className: 'text-slate-600 dark:text-slate-400 text-xs font-mono',
    },
    {
      header: 'First In (IST)',
      render: (s) => (
        <span className="font-mono text-xs text-emerald-600 dark:text-emerald-400 font-medium whitespace-nowrap">
          {formatIstTime(s.firstInTime)}
        </span>
      ),
    },
    {
      header: 'Last Out (IST)',
      render: (s) => (
        <span className="font-mono text-xs text-blue-600 dark:text-blue-400 font-medium whitespace-nowrap">
          {formatIstTime(s.lastOutTime)}
        </span>
      ),
    },
    {
      header: 'Hours Worked',
      render: (s) => (
        <span className="font-mono text-xs font-bold text-purple-600 dark:text-purple-400">{s.totalHoursWorked.toFixed(1)} hrs</span>
      ),
    },
    {
      header: 'Status',
      render: (s) => (
        <div className="flex flex-wrap items-center gap-1.5">
          <StatusBadge status={s.status} />
        </div>
      ),
    },
  ];

  return (
    <div className="space-y-3">
      {/* Unified Compact Header & Controls Container */}
      <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded-md p-3 shadow-xs space-y-2.5">
        {/* Row 1: Title & Tabs & Export */}
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div className="flex items-center gap-2.5">
            <FileBarChart className="w-5 h-5 text-purple-600 dark:text-purple-400 shrink-0" />
            <div>
              <h1 className="text-sm font-bold text-slate-900 dark:text-white leading-tight">Reports</h1>
              <p className="text-xs text-slate-500 dark:text-slate-400">Attendance, vehicle movements, and visitor pass reports</p>
            </div>
          </div>

          <div className="flex items-center gap-2 flex-wrap">
            {/* Compact Segmented Tabs */}
            <div className="flex items-center p-0.5 bg-slate-100 dark:bg-slate-800 rounded border border-slate-200 dark:border-slate-700">
              <button
                onClick={() => setReportType('vehicles')}
                className={`flex items-center gap-1.5 px-3 py-1 rounded text-xs font-semibold transition cursor-pointer ${
                  reportType === 'vehicles'
                    ? 'bg-white text-[#0a2540] shadow-xs font-black border-b-2 border-b-[#ea580c] dark:bg-slate-700 dark:text-white'
                    : 'text-slate-700 dark:text-slate-300 hover:text-[#0a2540] hover:bg-slate-200/60'
                }`}
              >
                <Car className="w-3.5 h-3.5 text-amber-600" />
                <span>Vehicle Movements</span>
              </button>
              <button
                onClick={() => setReportType('visitors')}
                className={`flex items-center gap-1.5 px-3 py-1 rounded text-xs font-semibold transition cursor-pointer ${
                  reportType === 'visitors'
                    ? 'bg-white text-[#0a2540] shadow-xs font-black border-b-2 border-b-[#ea580c] dark:bg-slate-700 dark:text-white'
                    : 'text-slate-700 dark:text-slate-300 hover:text-[#0a2540] hover:bg-slate-200/60'
                }`}
              >
                <UserCheck className="w-3.5 h-3.5 text-emerald-600" />
                <span>Visitor Passes</span>
              </button>
              <button
                onClick={() => setReportType('attendance')}
                className={`flex items-center gap-1.5 px-3 py-1 rounded text-xs font-semibold transition cursor-pointer ${
                  reportType === 'attendance'
                    ? 'bg-white text-[#0a2540] shadow-xs font-black border-b-2 border-b-[#ea580c] dark:bg-slate-700 dark:text-white'
                    : 'text-slate-700 dark:text-slate-300 hover:text-[#0a2540] hover:bg-slate-200/60'
                }`}
              >
                <Users className="w-3.5 h-3.5 text-blue-600" />
                <span>Personnel Attendance</span>
              </button>
            </div>

            <button
              onClick={handleDownloadCsv}
              disabled={isExporting}
              className="flex items-center gap-1.5 px-3 py-1 bg-emerald-700 hover:bg-emerald-800 disabled:opacity-50 text-white text-xs font-bold rounded shadow-xs transition cursor-pointer"
            >
              <FileSpreadsheet className="w-3.5 h-3.5" />
              <span>{isExporting ? 'Exporting...' : 'Export Excel'}</span>
            </button>
          </div>
        </div>

        {/* Row 2: Smart Search & Date Filters & Summary (Same Container) */}
        <div className="pt-2 border-t border-slate-100 dark:border-slate-800 flex flex-wrap items-center justify-between gap-2.5 text-xs">
          <div className="flex items-center gap-3 flex-wrap flex-1">
            {/* Smart Search */}
            <div className="relative min-w-[200px] max-w-xs">
              <Search className="w-3.5 h-3.5 absolute left-2.5 top-1/2 -translate-y-1/2 text-slate-400" />
              <input
                type="text"
                placeholder={`Smart Search ${reportType === 'vehicles' ? 'plate, owner, unit, gate...' : reportType === 'visitors' ? 'pass, name, ID, host, gate...' : 'army no, name, rank...'}`}
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                className="w-full pl-8 pr-3 py-1 bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 rounded text-xs text-slate-900 dark:text-white placeholder-slate-400 focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div className="flex items-center gap-1.5 font-bold text-slate-700 dark:text-slate-300">
              <Calendar className="w-3.5 h-3.5 text-purple-600" />
              <span>Date:</span>
            </div>
            <div className="flex items-center gap-1.5">
              <span className="text-slate-500">From:</span>
              <input
                type="datetime-local"
                value={fromDate}
                onChange={(e) => setFromDate(e.target.value)}
                className="bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 rounded px-2 py-0.5 text-xs text-slate-800 dark:text-slate-200 font-mono focus:border-purple-600 focus:outline-none"
              />
            </div>
            <div className="flex items-center gap-1.5">
              <span className="text-slate-500">To:</span>
              <input
                type="datetime-local"
                value={toDate}
                onChange={(e) => setToDate(e.target.value)}
                className="bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 rounded px-2 py-0.5 text-xs text-slate-800 dark:text-slate-200 font-mono focus:border-purple-600 focus:outline-none"
              />
            </div>
            <div className="flex items-center gap-2">
              <button
                onClick={loadReportData}
                className="px-2.5 py-1 bg-purple-600 hover:bg-purple-700 text-white rounded text-xs font-bold transition shadow-xs cursor-pointer"
              >
                Apply
              </button>
              {(fromDate || toDate || searchTerm) && (
                <button
                  onClick={handleResetFilters}
                  className="flex items-center gap-1 text-xs text-slate-500 hover:text-purple-600 underline cursor-pointer"
                  title="Reset all filters"
                >
                  <RotateCcw className="w-3 h-3" />
                  <span>Reset</span>
                </button>
              )}
            </div>
          </div>

          <div className="text-xs text-slate-500 font-medium">
            Total Records: <span className="font-bold text-purple-600 dark:text-purple-400">{totalCount}</span>
          </div>
        </div>
      </div>

      {/* Table directly without extra headers */}
      <div>
        {reportType === 'vehicles' && (
          <DataTable
            columns={vehicleColumns}
            data={vehicleMovements}
            totalCount={totalCount}
            pageNumber={page}
            pageSize={15}
            onPageChange={setPage}
            isLoading={isLoading}
            searchTerm={searchTerm}
            onSearchChange={setSearchTerm}
            onRefresh={loadReportData}
            emptyMessage="No vehicle movements found matching selected filters."
          />
        )}

        {reportType === 'visitors' && (
          <DataTable
            columns={visitorColumns}
            data={visitorVisits}
            totalCount={totalCount}
            pageNumber={page}
            pageSize={15}
            onPageChange={setPage}
            isLoading={isLoading}
            searchTerm={searchTerm}
            onSearchChange={setSearchTerm}
            onRefresh={loadReportData}
            emptyMessage="No visitor visit records found matching selected filters."
          />
        )}

        {reportType === 'attendance' && (
          <DataTable
            columns={attendanceColumns}
            data={attendanceSessions}
            totalCount={totalCount}
            pageNumber={page}
            pageSize={15}
            onPageChange={setPage}
            isLoading={isLoading}
            searchTerm={searchTerm}
            onSearchChange={setSearchTerm}
            onRefresh={loadReportData}
            emptyMessage="No biometric attendance records found matching selected filters."
          />
        )}
      </div>

      {/* Captured Photo Modal */}
      <Modal
        isOpen={!!selectedPhoto}
        onClose={() => setSelectedPhoto(null)}
        title={`Captured ANPR Camera Photo — ${selectedPhoto?.vehicleNumber || ''}`}
        size="lg"
      >
        {selectedPhoto && (
          <div className="space-y-4">
            <div className="relative bg-white border border-slate-200 rounded-none overflow-hidden flex flex-col items-center justify-center p-2 min-h-64">
              {selectedPhoto.plateImageUrl ? (
                <img
                  src={selectedPhoto.plateImageUrl}
                  alt={selectedPhoto.vehicleNumber}
                  className="max-h-96 w-auto object-contain border border-slate-200"
                />
              ) : (
                <div className="w-full bg-white border border-slate-200 p-6 flex flex-col items-center justify-center relative min-h-72">
                  <div className="absolute top-3 left-3 flex items-center gap-2 font-mono text-[11px] text-emerald-700">
                    <span className="w-2 h-2 rounded-full bg-rose-500 animate-ping"></span>
                    <span>CAM-ANPR • REC</span>
                    <span className="text-slate-400">|</span>
                    <span className="text-slate-600">1920x1080 @ 30fps</span>
                  </div>
                  <div className="absolute top-3 right-3 font-mono text-[11px] text-purple-700 font-bold">
                    {formatIstDateTime(selectedPhoto.movementTime)}
                  </div>

                  <div className="my-8 text-center space-y-3">
                    <div className="w-48 h-32 mx-auto bg-white border border-slate-300 flex flex-col items-center justify-center relative">
                      <Car className="w-16 h-16 text-slate-500 mb-1" />
                      <div className="px-3 py-1 bg-amber-400 text-slate-950 font-mono font-black text-xs tracking-widest border-2 border-slate-900 shadow-xs">
                        {selectedPhoto.vehicleNumber}
                      </div>
                      <div className="absolute -bottom-5 text-[10px] font-mono text-emerald-700 font-bold">
                        OCR Confidence: {((selectedPhoto.confidenceScore || 0.96) * 100).toFixed(1)}%
                      </div>
                    </div>
                  </div>

                  <div className="absolute bottom-3 left-3 text-[11px] font-mono text-slate-600">
                    Location: <span className="text-slate-900 font-bold">{selectedPhoto.gateName || 'Main Gate'}</span> ({selectedPhoto.direction} Lane)
                  </div>
                  <div className="absolute bottom-3 right-3 text-[11px] font-mono text-slate-600">
                    Status: <span className="text-emerald-700 font-bold">{selectedPhoto.decision}</span>
                  </div>
                </div>
              )}
            </div>

            <div className="grid grid-cols-2 sm:grid-cols-4 gap-3 p-3 bg-white border border-slate-200 text-xs">
              <div>
                <span className="text-slate-600 text-[10px] uppercase font-bold block">Vehicle Number</span>
                <span className="font-mono font-bold text-purple-700 text-sm">{selectedPhoto.vehicleNumber}</span>
              </div>
              <div>
                <span className="text-slate-600 text-[10px] uppercase font-bold block">Checkpoint Gate</span>
                <span className="font-semibold text-slate-900">{selectedPhoto.gateName || 'Main Gate'}</span>
              </div>
              <div>
                <span className="text-slate-600 text-[10px] uppercase font-bold block">Direction</span>
                <span className={`font-mono font-bold ${selectedPhoto.direction === 'IN' ? 'text-emerald-700' : 'text-purple-700'}`}>
                  {selectedPhoto.direction} Lane
                </span>
              </div>
              <div>
                <span className="text-slate-600 text-[10px] uppercase font-bold block">Verification Status</span>
                <span className="font-bold text-emerald-700">{selectedPhoto.decision}</span>
              </div>
            </div>

            <div className="flex justify-end">
              <button
                type="button"
                onClick={() => setSelectedPhoto(null)}
                className="px-4 py-1.5 bg-purple-600 hover:bg-purple-700 text-white rounded-none text-xs font-bold uppercase transition shadow-xs cursor-pointer"
              >
                Close Preview
              </button>
            </div>
          </div>
        )}
      </Modal>
    </div>
  );
};
