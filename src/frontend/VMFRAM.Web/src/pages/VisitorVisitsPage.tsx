import React, { useState, useEffect } from 'react';
import {
  ClipboardList,
  FileSpreadsheet,
  Search,
  Calendar,
  RotateCcw,
} from 'lucide-react';
import { visitorsApi, exportReportToExcel } from '../services/api';
import type { VisitorVisit } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { StatusBadge } from '../components/common/StatusBadge';
import { Modal } from '../components/common/Modal';
import { formatIstDateTime } from '../utils/dateUtils';

export const VisitorVisitsPage: React.FC = () => {
  const [visits, setVisits] = useState<VisitorVisit[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [isLoading, setIsLoading] = useState(true);
  const [isExporting, setIsExporting] = useState(false);

  // Smart Search & Filters
  const [search, setSearch] = useState('');
  const [debouncedSearch, setDebouncedSearch] = useState('');
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const [statusFilter, setStatusFilter] = useState('');

  // CheckOut Modal
  const [isCheckOutOpen, setIsCheckOutOpen] = useState(false);
  const [selectedVisit, setSelectedVisit] = useState<VisitorVisit | null>(null);
  const [remarks, setRemarks] = useState('');

  // Debounce search
  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedSearch(search);
      setPage(1);
    }, 250);
    return () => clearTimeout(timer);
  }, [search]);

  const loadVisits = async () => {
    setIsLoading(true);
    try {
      const res = await visitorsApi.getAllVisits({
        search: debouncedSearch || undefined,
        fromDate: fromDate ? new Date(fromDate).toISOString() : undefined,
        toDate: toDate ? new Date(toDate).toISOString() : undefined,
        status: statusFilter || undefined,
        page,
        pageSize: 15,
      });
      if (res.success) {
        setVisits(res.data.items);
        setTotalCount(res.data.totalCount);
      }
    } catch (err) {
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadVisits();
  }, [page, debouncedSearch, fromDate, toDate, statusFilter]);

  const handleExportExcel = async () => {
    try {
      setIsExporting(true);
      await exportReportToExcel(
        'visitors',
        fromDate ? new Date(fromDate).toISOString() : undefined,
        toDate ? new Date(toDate).toISOString() : undefined,
        debouncedSearch
      );
    } catch (err) {
      console.error('Failed to export visitor visits', err);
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
    setStatusFilter('');
    setPage(1);
  };

  const handleCheckOut = async () => {
    if (!selectedVisit) return;
    try {
      await visitorsApi.checkOut(selectedVisit.id, remarks);
      setIsCheckOutOpen(false);
      loadVisits();
    } catch (err) {
      console.error(err);
    }
  };

  const columns: Column<VisitorVisit>[] = [
    {
      header: 'Visit No.',
      accessor: 'visitNumber',
      className: 'text-sm font-mono text-purple-600 dark:text-purple-400 font-bold',
    },
    {
      header: 'Pass ID',
      accessor: 'passNumber',
      className: 'text-xs font-mono text-slate-700 dark:text-slate-300 font-bold',
    },
    {
      header: 'Visitor Name',
      render: (v) => (
        <div>
          <span className="text-xs font-bold text-slate-900 dark:text-white block">{v.visitorName}</span>
          <span className="text-[11px] font-mono text-slate-500 dark:text-slate-400">ID: {v.visitorIdNumber}</span>
        </div>
      ),
    },
    {
      header: 'Host Officer & Purpose',
      render: (v) => (
        <div>
          <span className="text-xs font-bold text-slate-800 dark:text-slate-200">{v.hostName}</span>
          <span className="block text-[11px] text-slate-500 dark:text-slate-400 font-medium">{v.purpose}</span>
        </div>
      ),
    },
    {
      header: 'Gate & Check-in (IST)',
      render: (v) => (
        <div>
          <span className="text-xs font-semibold text-slate-800 dark:text-slate-200 block">{v.gateName}</span>
          <span className="font-mono text-xs text-emerald-600 dark:text-emerald-400 font-medium">
            {formatIstDateTime(v.inTime)}
          </span>
        </div>
      ),
    },
    {
      header: 'Check-out (IST)',
      render: (v) => (
        <span className="font-mono text-xs text-blue-600 dark:text-blue-400 font-medium">
          {formatIstDateTime(v.outTime)}
        </span>
      ),
    },
    {
      header: 'Status',
      render: (v) => <StatusBadge status={v.status} />,
    },
    {
      header: 'Action',
      className: 'text-right',
      render: (v) => (
        <div className="flex items-center justify-end">
          {v.status === 'Inside' && (
            <button
              onClick={() => {
                setSelectedVisit(v);
                setRemarks('');
                setIsCheckOutOpen(true);
              }}
              className="font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 hover:underline uppercase tracking-wider transition cursor-pointer"
            >
              Check Out
            </button>
          )}
        </div>
      ),
    },
  ];

  return (
    <div className="space-y-3">
      <div className="flex flex-wrap items-center justify-between gap-3 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3 rounded-md shadow-xs">
        <div className="flex items-center gap-2.5">
          <ClipboardList className="w-5 h-5 text-purple-600 dark:text-purple-400 shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white leading-tight">Visitor Visits</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">Visitor Movement, Gate Check-ins & Active Passes Log</p>
          </div>
        </div>

        <button
          onClick={handleExportExcel}
          disabled={isExporting}
          className="flex items-center gap-1.5 px-3 py-1.5 bg-emerald-700 hover:bg-emerald-800 disabled:opacity-50 text-white text-xs font-semibold rounded shadow-xs transition cursor-pointer"
          title="Download verified visits Excel report"
        >
          <FileSpreadsheet className="w-3.5 h-3.5" />
          <span>{isExporting ? 'Exporting...' : 'Export Excel'}</span>
        </button>
      </div>

      <DataTable
        columns={columns}
        data={visits}
        totalCount={totalCount}
        pageNumber={page}
        pageSize={15}
        onPageChange={setPage}
        isLoading={isLoading}
        onRefresh={loadVisits}
        filterComponent={
          <div className="flex flex-wrap items-center gap-2.5 text-xs w-full">
            {/* Smart Search */}
            <div className="relative flex-1 min-w-[200px] max-w-sm">
              <Search className="w-3.5 h-3.5 absolute left-2.5 top-1/2 -translate-y-1/2 text-slate-400" />
              <input
                type="text"
                placeholder="Smart Search pass no, visitor name, ID number, host..."
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                className="w-full pl-8 pr-3 py-1.5 bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded text-xs text-slate-900 dark:text-white placeholder-slate-400 focus:border-purple-600 focus:outline-none"
              />
            </div>

            {/* Status Filter */}
            <select
              value={statusFilter}
              onChange={(e) => {
                setStatusFilter(e.target.value);
                setPage(1);
              }}
              className="bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded px-2.5 py-1.5 text-xs text-slate-800 dark:text-slate-200 focus:border-purple-600 focus:outline-none"
            >
              <option value="">All Statuses (Inside & Departed)</option>
              <option value="Inside">Inside Compound</option>
              <option value="Completed">Departed / Completed</option>
            </select>

            {/* Date Filters */}
            <div className="flex items-center gap-1.5 bg-slate-50 dark:bg-slate-800/60 p-1 border border-slate-200 dark:border-slate-700 rounded">
              <Calendar className="w-3.5 h-3.5 text-purple-600 ml-1" />
              <input
                type="date"
                value={fromDate}
                onChange={(e) => {
                  setFromDate(e.target.value);
                  setPage(1);
                }}
                className="bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded px-1.5 py-0.5 text-xs text-slate-800 dark:text-slate-200 font-mono focus:border-purple-600 focus:outline-none"
                title="From Date"
              />
              <span className="text-slate-400 text-xs">to</span>
              <input
                type="date"
                value={toDate}
                onChange={(e) => {
                  setToDate(e.target.value);
                  setPage(1);
                }}
                className="bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded px-1.5 py-0.5 text-xs text-slate-800 dark:text-slate-200 font-mono focus:border-purple-600 focus:outline-none"
                title="To Date"
              />
            </div>

            {/* Reset */}
            {(search || fromDate || toDate || statusFilter) && (
              <button
                onClick={handleResetFilters}
                className="flex items-center gap-1 px-2 py-1 text-slate-600 hover:text-purple-600 dark:text-slate-400 dark:hover:text-purple-400 text-xs transition cursor-pointer"
                title="Reset all filters"
              >
                <RotateCcw className="w-3 h-3" />
                <span>Reset</span>
              </button>
            )}
          </div>
        }
      />

      {/* CheckOut Modal */}
      <Modal
        isOpen={isCheckOutOpen}
        onClose={() => setIsCheckOutOpen(false)}
        title="Visitor Exit Check-Out"
        subtitle={`Pass ID: ${selectedVisit?.passNumber} | ${selectedVisit?.visitorName}`}
      >
        <div className="space-y-4">
          <p className="text-xs text-slate-700 font-medium">
            Confirm retrieval of visitor pass badge at exit checkpoint.
          </p>

          <div>
            <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
              Checkout Remarks
            </label>
            <input
              type="text"
              placeholder="e.g. Escort verified, pass badge recovered..."
              value={remarks}
              onChange={(e) => setRemarks(e.target.value)}
              className="w-full bg-white border border-slate-300 rounded-none p-2.5 text-sm text-slate-900 focus:border-purple-600 focus:outline-none"
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-slate-200">
            <button
              onClick={() => setIsCheckOutOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-semibold rounded-none transition cursor-pointer"
            >
              Cancel
            </button>
            <button
              onClick={handleCheckOut}
              className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none shadow-sm transition"
            >
              Complete Check-Out
            </button>
          </div>
        </div>
      </Modal>
    </div>
  );
};
