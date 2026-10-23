import React, { useState, useEffect } from 'react';
import {
  ArrowLeftRight,
  Plus,
  Car,
  FileSpreadsheet,
  Camera,
  Search,
  Calendar,
  RotateCcw,
} from 'lucide-react';
import { vehiclesApi, mastersApi, exportReportToExcel } from '../services/api';
import type { VehicleMovement, Gate } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { StatusBadge } from '../components/common/StatusBadge';
import { Modal } from '../components/common/Modal';
import { formatIstDateTime } from '../utils/dateUtils';

export const VehicleMovementsPage: React.FC = () => {
  const [movements, setMovements] = useState<VehicleMovement[]>([]);
  const [gates, setGates] = useState<Gate[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [isLoading, setIsLoading] = useState(true);
  const [isExporting, setIsExporting] = useState(false);
  const [selectedPhoto, setSelectedPhoto] = useState<VehicleMovement | null>(null);

  // Smart Search & Filters
  const [search, setSearch] = useState('');
  const [debouncedSearch, setDebouncedSearch] = useState('');
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const [directionFilter, setDirectionFilter] = useState('');

  // Manual Movement Modal
  const [isManualOpen, setIsManualOpen] = useState(false);
  const [formData, setFormData] = useState({
    vehicleNumber: '',
    gateId: '',
    direction: 'OUT',
    driverName: '',
    driverMobile: '',
    isManualOverride: false,
    overrideReason: '',
  });
  const [formError, setFormError] = useState('');

  // Debounce search input
  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedSearch(search);
      setPage(1);
    }, 250);
    return () => clearTimeout(timer);
  }, [search]);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const [movRes, gatesRes] = await Promise.all([
        vehiclesApi.getAllMovements({
          search: debouncedSearch || undefined,
          fromDate: fromDate ? new Date(fromDate).toISOString() : undefined,
          toDate: toDate ? new Date(toDate).toISOString() : undefined,
          direction: directionFilter || undefined,
          page,
          pageSize: 15,
        }),
        mastersApi.getGates(),
      ]);
      if (movRes.success) {
        setMovements(movRes.data.items);
        setTotalCount(movRes.data.totalCount);
      }
      if (gatesRes.success) {
        setGates(gatesRes.data);
        if (gatesRes.data.length > 0) setFormData((f) => ({ ...f, gateId: gatesRes.data[0].id }));
      }
    } catch (err) {
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [page, debouncedSearch, fromDate, toDate, directionFilter]);

  const handleExportExcel = async () => {
    try {
      setIsExporting(true);
      await exportReportToExcel(
        'vehicles',
        fromDate ? new Date(fromDate).toISOString() : undefined,
        toDate ? new Date(toDate).toISOString() : undefined,
        debouncedSearch
      );
    } catch (err) {
      console.error('Failed to export vehicle movements', err);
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
    setDirectionFilter('');
    setPage(1);
  };

  const handleManualRecord = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError('');
    try {
      const res = await vehiclesApi.recordMovement(formData);
      if (res.success) {
        setIsManualOpen(false);
        setFormData({
          vehicleNumber: '',
          gateId: gates[0]?.id || '',
          direction: 'OUT',
          driverName: '',
          driverMobile: '',
          isManualOverride: false,
          overrideReason: '',
        });
        loadData();
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Failed to record movement.');
    }
  };

  const columns: Column<VehicleMovement>[] = [
    {
      header: 'Movement Time (IST)',
      render: (m) => (
        <span className="font-mono text-xs text-slate-700 dark:text-slate-300">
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
      header: 'Checkpoint Gate',
      render: (m) => (
        <span className="text-slate-900 dark:text-slate-200 font-semibold text-xs">{m.gateName || 'Main Gate'}</span>
      ),
    },
    {
      header: 'Direction',
      render: (m) => (
        <span
          className={`font-mono font-bold text-xs ${m.direction === 'IN'
            ? 'text-emerald-600 dark:text-emerald-400'
            : 'text-rose-600 dark:text-rose-400'
            }`}
        >
          {m.direction}
        </span>
      ),
    {
      header: 'Access Decision',
      render: (m) => (
        <div>
          <StatusBadge status={m.decision} />
          {m.decisionReason && (
            <span className="block text-[11px] text-slate-400 mt-0.5 max-w-xs truncate" title={m.decisionReason}>
              {m.decisionReason}
            </span>
          )}
        </div>
      ),
    },
    {
      header: 'Barrier Status',
      render: (m) => (
        <span className={`font-mono text-xs ${m.barrierStatus === 'Opened' ? 'text-emerald-400 font-bold' : 'text-slate-400'}`}>
          {m.barrierStatus}
        </span>
      ),
    },
    {
      header: 'Detection Source',
      render: (m) => (
        <div>
          <span className="text-xs font-mono text-purple-600 dark:text-purple-400 font-semibold">
            {m.recordedBy?.toLowerCase().includes('anpr') ? 'ANPR CAMERA' : (m.recordedBy || 'OPERATOR')}
          </span>
          {m.confidenceScore && (
            <span className="block font-mono text-[10px] text-slate-500 mt-0.5">
              OCR: {(m.confidenceScore * 100).toFixed(0)}%
            </span>
          )}
        </div>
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

  return (
    <div className="space-y-3">
      {/* Header */}
      <div className="flex flex-wrap items-center justify-between gap-3 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3 rounded-md shadow-xs">
        <div className="flex items-center gap-2.5">
          <ArrowLeftRight className="w-5 h-5 text-purple-600 dark:text-purple-400 shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white leading-tight">Vehicle Movements</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">ANPR Plate Recognition & Barrier Entry/Exit Log</p>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <button
            onClick={handleExportExcel}
            disabled={isExporting}
            className="flex items-center gap-1.5 px-3 py-1.5 bg-emerald-700 hover:bg-emerald-800 disabled:opacity-50 text-white text-xs font-semibold rounded shadow-xs transition cursor-pointer"
            title="Download verified movements Excel report"
          >
            <FileSpreadsheet className="w-3.5 h-3.5" />
            <span>{isExporting ? 'Exporting...' : 'Export Excel'}</span>
          </button>
          <button
            onClick={() => {
              setFormError('');
              setIsManualOpen(true);
            }}
            className="flex items-center gap-1.5 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 text-white text-xs font-semibold rounded shadow-xs transition cursor-pointer"
          >
            <Plus className="w-3.5 h-3.5" />
            Log Movement
          </button>
        </div>
      </div>

      <DataTable
        columns={columns}
        data={movements}
        totalCount={totalCount}
        pageNumber={page}
        pageSize={15}
        onPageChange={setPage}
        isLoading={isLoading}
        onRefresh={loadData}
        filterComponent={
          <div className="flex flex-wrap items-center gap-2.5 text-xs w-full">
            {/* Smart Search */}
            <div className="relative flex-1 min-w-[200px] max-w-sm">
              <Search className="w-3.5 h-3.5 absolute left-2.5 top-1/2 -translate-y-1/2 text-slate-400" />
              <input
                type="text"
                placeholder="Smart Search plate, driver, owner, mobile..."
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                className="w-full pl-8 pr-3 py-1.5 bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded text-xs text-slate-900 dark:text-white placeholder-slate-400 focus:border-purple-600 focus:outline-none"
              />
            </div>

            {/* Direction Filter */}
            <select
              value={directionFilter}
              onChange={(e) => {
                setDirectionFilter(e.target.value);
                setPage(1);
              }}
              className="bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded px-2.5 py-1.5 text-xs text-slate-800 dark:text-slate-200 focus:border-purple-600 focus:outline-none"
            >
              <option value="">All Directions (IN & OUT)</option>
              <option value="IN">IN (Entry)</option>
              <option value="OUT">OUT (Exit)</option>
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
            {(search || fromDate || toDate || directionFilter) && (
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

      {/* Manual Movement Modal */}
      <Modal
        isOpen={isManualOpen}
        onClose={() => setIsManualOpen(false)}
        title="Record Vehicle Entry/Exit Movement"
        subtitle="Used by gate security operators when ANPR camera is in maintenance or manual override is required"
      >
        <form onSubmit={handleManualRecord} className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 dark:bg-rose-950/80 border border-rose-300 dark:border-rose-800 rounded-none text-rose-800 dark:text-rose-300 text-xs">
              {formError}
            </div>
          )}

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Vehicle Plate Number *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. DL01AB1234"
                value={formData.vehicleNumber}
                onChange={(e) => setFormData({ ...formData, vehicleNumber: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none p-2.5 text-sm text-slate-900 dark:text-white font-mono uppercase focus:border-purple-500 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Direction *
              </label>
              <select
                value={formData.direction}
                onChange={(e) => setFormData({ ...formData, direction: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none p-2.5 text-sm text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
              >
                <option value="OUT">OUT (Exiting Base)</option>
                <option value="IN">IN (Entering Base)</option>
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Gate Checkpoint *
              </label>
              <select
                value={formData.gateId}
                onChange={(e) => setFormData({ ...formData, gateId: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none p-2.5 text-sm text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
              >
                {gates.map((g) => (
                  <option key={g.id} value={g.id}>
                    {g.gateName} ({g.gateNumber})
                  </option>
                ))}
              </select>
            </div>
          </div>

          {/* Supervisor Override Checkbox */}
          <div className="p-3 bg-white border border-slate-200 rounded-none space-y-2">
            <label className="flex items-center gap-2 text-xs font-bold text-amber-700 cursor-pointer">
              <input
                type="checkbox"
                checked={formData.isManualOverride}
                onChange={(e) => setFormData({ ...formData, isManualOverride: e.target.checked })}
              />
              <span>Supervisor Manual Override (Allow unregistered/inactive vehicle)</span>
            </label>

            {formData.isManualOverride && (
              <div>
                <label className="block text-[11px] font-bold text-slate-600 uppercase tracking-wider mb-1">
                  Override Justification *
                </label>
                <input
                  type="text"
                  required
                  placeholder="e.g. VIP convoy escort, emergency medical supply entry..."
                  value={formData.overrideReason}
                  onChange={(e) => setFormData({ ...formData, overrideReason: e.target.value })}
                  className="w-full bg-white border border-slate-300 rounded-none p-2 text-xs text-slate-900 focus:border-amber-500 focus:outline-none"
                />
              </div>
            )}
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-slate-200">
            <button
              type="button"
              onClick={() => setIsManualOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 text-xs font-semibold rounded-none border border-slate-300 transition cursor-pointer"
            >
              Cancel
            </button>
            <button
              type="submit"
              className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none shadow-md transition cursor-pointer uppercase"
            >
              Record Movement
            </button>
          </div>
        </form>
      </Modal>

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
                      <Car className="w-16 h-16 text-slate-400 mb-1" />
                      <div className="px-3 py-1 bg-amber-400 text-slate-950 font-mono font-black text-xs tracking-widest border-2 border-emerald-500 shadow-md">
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
                <span className="text-slate-500 text-[10px] uppercase font-bold block">Vehicle Number</span>
                <span className="font-mono font-bold text-purple-700 text-sm">{selectedPhoto.vehicleNumber}</span>
              </div>
              <div>
                <span className="text-slate-500 text-[10px] uppercase font-bold block">Checkpoint Gate</span>
                <span className="font-semibold text-slate-900 dark:text-slate-200">{selectedPhoto.gateName || 'Main Gate'}</span>
              </div>
              <div>
                <span className="text-slate-500 text-[10px] uppercase font-bold block">Direction</span>
                <span className={`font-mono font-bold ${selectedPhoto.direction === 'IN' ? 'text-emerald-700 dark:text-emerald-400' : 'text-purple-700 dark:text-purple-400'}`}>
                  {selectedPhoto.direction} Lane
                </span>
              </div>
              <div>
                <span className="text-slate-500 text-[10px] uppercase font-bold block">Verification Status</span>
                <span className="font-bold text-emerald-700 dark:text-emerald-400">{selectedPhoto.decision}</span>
              </div>
            </div>

            <div className="flex justify-end">
              <button
                type="button"
                onClick={() => setSelectedPhoto(null)}
                className="px-4 py-1.5 bg-purple-600 hover:bg-purple-700 text-white rounded-none text-xs font-bold uppercase transition cursor-pointer"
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
