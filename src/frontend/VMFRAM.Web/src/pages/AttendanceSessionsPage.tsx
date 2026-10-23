import React, { useState, useEffect } from 'react';
import {
  CalendarCheck,
  FileSpreadsheet,
  Search,
  Calendar,
  RotateCcw,
} from 'lucide-react';
import { attendanceApi, exportReportToExcel } from '../services/api';
import type { AttendanceSession } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { StatusBadge } from '../components/common/StatusBadge';
import { Modal } from '../components/common/Modal';
import { formatIstTime, toLocalDateTimeInputString } from '../utils/dateUtils';

export const AttendanceSessionsPage: React.FC = () => {
  const [sessions, setSessions] = useState<AttendanceSession[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [date, setDate] = useState<string>(() => toLocalDateTimeInputString().slice(0, 10));
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const [search, setSearch] = useState('');
  const [debouncedSearch, setDebouncedSearch] = useState('');
  const [department, setDepartment] = useState('');
  const [isLoading, setIsLoading] = useState(true);
  const [isExporting, setIsExporting] = useState(false);

  // Correction Modal
  const [isCorrectionOpen, setIsCorrectionOpen] = useState(false);
  const [selectedSession, setSelectedSession] = useState<AttendanceSession | null>(null);
  const [newInTime, setNewInTime] = useState('');
  const [newOutTime, setNewOutTime] = useState('');
  const [correctionReason, setCorrectionReason] = useState('');
  const [formError, setFormError] = useState('');

  // Debounce search
  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedSearch(search);
      setPage(1);
    }, 250);
    return () => clearTimeout(timer);
  }, [search]);

  const loadSessions = async () => {
    setIsLoading(true);
    try {
      const res = await attendanceApi.getSessions({
        date: (!fromDate && !toDate && date) ? new Date(date).toISOString() : undefined,
        fromDate: fromDate ? new Date(fromDate).toISOString() : undefined,
        toDate: toDate ? new Date(toDate).toISOString() : undefined,
        search: debouncedSearch || undefined,
        department: department || undefined,
        page,
        pageSize: 15,
      });
      if (res.success) {
        setSessions(res.data.items);
        setTotalCount(res.data.totalCount);
      }
    } catch (err) {
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadSessions();
  }, [page, date, fromDate, toDate, debouncedSearch, department]);

  const handleExportExcel = async () => {
    try {
      setIsExporting(true);
      await exportReportToExcel(
        'attendance',
        fromDate ? new Date(fromDate).toISOString() : (date ? new Date(date).toISOString() : undefined),
        toDate ? new Date(toDate).toISOString() : undefined,
        debouncedSearch
      );
    } catch (err) {
      console.error('Failed to export attendance sessions', err);
      alert('Export failed. Please check network and login.');
    } finally {
      setIsExporting(false);
    }
  };

  const handleResetFilters = () => {
    setSearch('');
    setDebouncedSearch('');
    setFromDate('');
    setToDate('');
    setDate(toLocalDateTimeInputString().slice(0, 10));
    setDepartment('');
    setPage(1);
  };

  const handleCorrect = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedSession) return;
    if (!correctionReason.trim()) {
      setFormError('Mandatory audit justification required for manual correction.');
      return;
    }

    try {
      await attendanceApi.correctAttendance({
        attendanceSessionId: selectedSession.id,
        newInTime: newInTime ? new Date(newInTime).toISOString() : undefined,
        newOutTime: newOutTime ? new Date(newOutTime).toISOString() : undefined,
        reason: correctionReason,
      });
      setIsCorrectionOpen(false);
      loadSessions();
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Failed to submit correction.');
    }
  };

  const openCorrection = (s: AttendanceSession) => {
    setSelectedSession(s);
    setNewInTime(s.firstInTime ? toLocalDateTimeInputString(s.firstInTime) : '');
    setNewOutTime(s.lastOutTime ? toLocalDateTimeInputString(s.lastOutTime) : '');
    setCorrectionReason(s.correctionReason || '');
    setFormError('');
    setIsCorrectionOpen(true);
  };

  const columns: Column<AttendanceSession>[] = [
    {
      header: 'Army Number',
      render: (s) => (
        <span className="font-mono font-bold text-purple-600 dark:text-purple-400 text-xs">{s.armyNumber}</span>
      ),
    },
    {
      header: 'Personnel Name',
      render: (s) => (
        <div>
          <span className="font-bold text-slate-900 dark:text-white text-xs block">{s.employeeName}</span>
          <span className="text-[11px] text-slate-500 dark:text-slate-400 font-medium">{s.rank}</span>
        </div>
      ),
    },
    {
      header: 'Unit / Branch',
      render: (s) => (
        <span className="text-xs font-medium text-slate-800 dark:text-slate-200">{s.unitBranch}</span>
      ),
    },
    {
      header: 'Shift',
      render: (s) => <span className="text-xs text-slate-700 dark:text-slate-300 font-medium">{s.shiftName || 'General Shift'}</span>,
    },
    {
      header: 'First IN (IST)',
      render: (s) => (
        <span className="font-mono text-xs text-emerald-600 dark:text-emerald-400 font-bold">
          {formatIstTime(s.firstInTime)}
        </span>
      ),
    },
    {
      header: 'Last OUT (IST)',
      render: (s) => (
        <span className="font-mono text-xs text-blue-600 dark:text-blue-400 font-bold">
          {formatIstTime(s.lastOutTime)}
        </span>
      ),
    },
    {
      header: 'Hours Worked',
      render: (s) => (
        <span className="font-mono text-xs font-bold text-purple-600 dark:text-purple-400">
          {s.totalHoursWorked > 0 ? `${s.totalHoursWorked.toFixed(2)} hrs` : '—'}
        </span>
      ),
    },
    {
      header: 'Status',
      render: (s) => (
        <div className="flex flex-wrap items-center gap-1.5">
          <StatusBadge status={s.status} />
          {s.isCorrected && (
            <span className="text-[11px] text-purple-600 font-bold">
              (Edited)
            </span>
          )}
        </div>
      ),
    },
    {
      header: 'Action',
      className: 'text-right',
      render: (s) => (
        <div className="flex items-center justify-end">
          <button
            onClick={() => openCorrection(s)}
            className="font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 hover:underline transition cursor-pointer"
            title="Manual Attendance Correction"
          >
            Correct
          </button>
        </div>
      ),
    },
  ];

  return (
    <div className="space-y-3">
      {/* Header */}
      <div className="flex flex-wrap items-center justify-between gap-3 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3 rounded-md shadow-xs">
        <div className="flex items-center gap-2.5">
          <CalendarCheck className="w-5 h-5 text-purple-600 dark:text-purple-400 shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white leading-tight">Attendance Sessions</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">Personnel Daily Muster Roll & Shift Attendance Records</p>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <a
            href="/api/v1/reports/attendance/export"
            download
            className="flex items-center gap-1.5 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 text-white text-xs font-semibold rounded shadow-xs transition"
          >
            <FileSpreadsheet className="w-3.5 h-3.5" />
            Export Excel
          </a>
        </div>
      </div>

      {/* Filter Row */}
      <DataTable
        columns={columns}
        data={sessions}
        totalCount={totalCount}
        pageNumber={page}
        pageSize={15}
        onPageChange={setPage}
        isLoading={isLoading}
        onRefresh={loadSessions}
        filterComponent={
          <div className="flex items-center gap-3">
            <input
              type="date"
              value={date}
              onChange={(e) => setDate(e.target.value)}
              className="bg-white border border-slate-300 rounded-none px-3 py-1.5 text-xs text-slate-900 font-bold focus:outline-none focus:border-purple-600 font-mono"
            />
            <input
              type="text"
              placeholder="Filter Unit / Dept..."
              value={department}
              onChange={(e) => setDepartment(e.target.value)}
              className="bg-white border border-slate-300 rounded-none px-3 py-1.5 text-xs text-slate-900 placeholder-slate-500 font-bold focus:outline-none focus:border-purple-600"
            />
          </div>
        }
      />

      {/* Manual Attendance Correction Modal */}
      <Modal
        isOpen={isCorrectionOpen}
        onClose={() => setIsCorrectionOpen(false)}
        title="Manual Attendance Correction"
        subtitle={`Army Number: ${selectedSession?.armyNumber} | ${selectedSession?.rank} ${selectedSession?.employeeName}`}
      >
        <form onSubmit={handleCorrect} className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 border border-rose-200 rounded-none text-rose-700 text-xs">
              {formError}
            </div>
          )}

          <div className="p-3 bg-purple-50 rounded-none border border-purple-200 text-xs text-purple-900 font-medium">
            All manual edits are logged with your credentials in the military audit compliance log.
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                New First IN Time
              </label>
              <input
                type="datetime-local"
                value={newInTime}
                onChange={(e) => setNewInTime(e.target.value)}
                className="w-full bg-white border border-slate-300 rounded-none p-2 text-xs text-slate-900 font-bold focus:border-purple-600 focus:outline-none font-mono"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                New Last OUT Time
              </label>
              <input
                type="datetime-local"
                value={newOutTime}
                onChange={(e) => setNewOutTime(e.target.value)}
                className="w-full bg-white border border-slate-300 rounded-none p-2 text-xs text-slate-900 font-bold focus:border-purple-600 focus:outline-none font-mono"
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
              Correction Reason / Authorizing Authority *
            </label>
            <textarea
              rows={3}
              required
              placeholder="e.g. Turnstile terminal offline during morning PT parade, verified by Duty JCO..."
              value={correctionReason}
              onChange={(e) => setCorrectionReason(e.target.value)}
              className="w-full bg-white border border-slate-300 rounded-none p-3 text-sm text-slate-900 font-medium focus:border-purple-600 focus:outline-none"
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-slate-200">
            <button
              type="button"
              onClick={() => setIsCorrectionOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-semibold rounded-none transition cursor-pointer"
            >
              Cancel
            </button>
            <button
              type="submit"
              className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none shadow transition"
            >
              Save & Audit Correction
            </button>
          </div>
        </form>
      </Modal>
    </div>
  );
};
