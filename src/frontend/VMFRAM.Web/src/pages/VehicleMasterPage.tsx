import React, { useState, useEffect } from 'react';
import {
  Car,
  Plus,
  History,
  Trash2,
  Eye,
  CheckCircle,
  AlertOctagon,
  FileSpreadsheet,
} from 'lucide-react';
import { vehiclesApi, mastersApi, exportReportToExcel } from '../services/api';
import type { Vehicle, VehicleMovement, Department } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { StatusBadge } from '../components/common/StatusBadge';
import { Modal } from '../components/common/Modal';

export const VehicleMasterPage: React.FC = () => {
  const [vehicles, setVehicles] = useState<Vehicle[]>([]);
  const [departments, setDepartments] = useState<Department[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [isExporting, setIsExporting] = useState(false);
  const [search, setSearch] = useState('');
  const [debouncedSearch, setDebouncedSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('');
  const [isLoading, setIsLoading] = useState(true);

  // Modals
  const [isRegisterOpen, setIsRegisterOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [isDetailsOpen, setIsDetailsOpen] = useState(false);
  const [isDeactivateOpen, setIsDeactivateOpen] = useState(false);
  const [isHistoryOpen, setIsHistoryOpen] = useState(false);

  const [selectedVehicle, setSelectedVehicle] = useState<Vehicle | null>(null);
  const [movementsHistory, setMovementsHistory] = useState<VehicleMovement[]>([]);
  const [deactivationReason, setDeactivationReason] = useState('');

  // Form State
  const [formData, setFormData] = useState({
    vehicleNumber: '',
    ownerOrganisation: '',
    ownerName: '',
    mobileNumber: '',
    vehicleType: 'Staff Car (Sedan)',
  });
  const [formError, setFormError] = useState('');
  const [feedbackMsg, setFeedbackMsg] = useState<string | null>(null);
  const [isConfirmingDelete, setIsConfirmingDelete] = useState(false);

  // Load departments once for dropdowns
  useEffect(() => {
    mastersApi.getDepartments().then((res) => {
      if (res.success) setDepartments(res.data);
    }).catch(console.error);
  }, []);

  // Debounce search input to avoid request flooding
  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedSearch(search);
    }, 250);
    return () => clearTimeout(timer);
  }, [search]);

  const loadVehicles = async () => {
    setIsLoading(true);
    try {
      const vehRes = await vehiclesApi.getVehicles({
        search: debouncedSearch,
        status: statusFilter,
        page,
        pageSize: 12,
      });
      if (vehRes.success) {
        setVehicles(vehRes.data.items);
        setTotalCount(vehRes.data.totalCount);
      }
    } catch (err) {
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadVehicles();
  }, [page, debouncedSearch, statusFilter]);

  const handleRegister = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError('');
    try {
      const res = await vehiclesApi.registerVehicle(formData);
      if (res.success) {
        setIsRegisterOpen(false);
        setFormData({
          vehicleNumber: '',
          ownerOrganisation: '',
          ownerName: '',
          mobileNumber: '',
          vehicleType: 'Staff Car (Sedan)',
        });
        loadVehicles();
        setFeedbackMsg('Vehicle registered successfully.');
        setTimeout(() => setFeedbackMsg(null), 3000);
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Failed to register vehicle. Check for duplicate number.');
    }
  };

  const handleUpdate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedVehicle) return;
    setFormError('');
    try {
      const res = await vehiclesApi.updateVehicle(selectedVehicle.id, formData);
      if (res.success) {
        setIsEditOpen(false);
        loadVehicles();
        setFeedbackMsg('Vehicle updated successfully.');
        setTimeout(() => setFeedbackMsg(null), 3000);
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Failed to update vehicle details.');
    }
  };

  const handleToggleStatus = async () => {
    if (!selectedVehicle) return;
    try {
      if (selectedVehicle.vehicleStatus === 'Active') {
        if (!deactivationReason.trim()) {
          setFormError('Deactivation reason is mandatory for military audit trail.');
          return;
        }
        await vehiclesApi.deactivateVehicle(selectedVehicle.id, deactivationReason);
      } else {
        await vehiclesApi.activateVehicle(selectedVehicle.id);
      }
      setIsDeactivateOpen(false);
      setDeactivationReason('');
      loadVehicles();
    } catch (err) {
      console.error(err);
    }
  };

  const handleDelete = async (id: string) => {
    setFormError('');
    try {
      const res = await vehiclesApi.deleteVehicle(id);
      if (res.success) {
        setIsEditOpen(false);
        setIsConfirmingDelete(false);
        setSelectedVehicle(null);
        await loadVehicles();
        setFeedbackMsg('Vehicle deleted successfully.');
        setTimeout(() => setFeedbackMsg(null), 3500);
      } else {
        setFormError(res.message || 'Failed to delete vehicle.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || err.message || 'Failed to delete vehicle.');
    }
  };

  const openHistory = async (v: Vehicle) => {
    setSelectedVehicle(v);
    setIsHistoryOpen(true);
    try {
      const res = await vehiclesApi.getMovements(v.id, { page: 1, pageSize: 20 });
      if (res.success) {
        setMovementsHistory(res.data.items);
      }
    } catch (err) {
      console.error(err);
    }
  };

  const openEdit = (v: Vehicle) => {
    setSelectedVehicle(v);
    setIsConfirmingDelete(false);
    setFormData({
      vehicleNumber: v.vehicleNumber,
      ownerOrganisation: v.ownerOrganisation,
      ownerName: v.ownerName,
      mobileNumber: v.mobileNumber,
      vehicleType: v.vehicleType,
    });
    setFormError('');
    setIsEditOpen(true);
  };

  const openDetails = (v: Vehicle) => {
    setSelectedVehicle(v);
    setIsDetailsOpen(true);
  };

  const openDeactivateModal = (v: Vehicle) => {
    setSelectedVehicle(v);
    setDeactivationReason('');
    setFormError('');
    setIsDeactivateOpen(true);
  };

  const columns: Column<Vehicle>[] = [
    {
      header: 'Sr No.',
      accessor: 'srNo',
      className: 'w-16 font-mono text-center font-bold text-xs text-slate-500 dark:text-slate-400',
    },
    {
      header: 'Vehicle No.',
      render: (v) => (
        <div>
          <span className="font-mono font-bold text-purple-600 dark:text-purple-400 tracking-wider text-xs block">
            {v.vehicleNumber}
          </span>
          {v.vehicleType && <span className="text-[11px] text-slate-500 dark:text-slate-400 font-medium">{v.vehicleType}</span>}
        </div>
      ),
    },
    {
      header: 'Unit / Branch',
      render: (v) => (
        <span className="font-medium text-slate-800 dark:text-slate-200 text-xs">{v.ownerOrganisation}</span>
      ),
    },
    {
      header: 'Owner / Officer',
      render: (v) => (
        <span className="font-bold text-slate-900 dark:text-white text-xs block">{v.ownerName}</span>
      ),
    },
    {
      header: 'Mobile No.',
      render: (v) => (
        <span className="font-mono text-xs text-slate-800 dark:text-slate-200 font-medium">{v.mobileNumber || '—'}</span>
      ),
    },
    {
      header: 'Status',
      render: (v) => <StatusBadge status={v.vehicleStatus} />,
    },
    {
      header: 'Action',
      className: 'text-right',
      render: (v) => (
        <div className="flex items-center justify-end">
          <button
            onClick={() => openEdit(v)}
            className="font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 hover:underline transition cursor-pointer"
            title="Edit Vehicle"
          >
            Edit
          </button>
        </div>
      ),
    },
  ];

  return (
    <div className="space-y-3">
      {/* Page Header */}
      <div className="flex flex-wrap items-center justify-between gap-3 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3 rounded-md shadow-xs">
        <div className="flex items-center gap-2.5">
          <Car className="w-5 h-5 text-purple-600 dark:text-purple-400 flex-shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white leading-tight">Vehicles</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">Vehicle fleet and barrier access directory</p>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <button
            onClick={async () => {
              try {
                setIsExporting(true);
                await exportReportToExcel('vehicles');
              } catch (err) {
                console.error('Failed to export vehicle report', err);
                alert('Export failed. Please check network and login.');
              } finally {
                setIsExporting(false);
              }
            }}
            disabled={isExporting}
            className="flex items-center gap-1.5 px-3 py-1.5 bg-slate-50 hover:bg-slate-100 dark:bg-slate-800 dark:hover:bg-slate-700 text-slate-700 dark:text-slate-200 text-xs font-medium rounded border border-slate-300 dark:border-slate-700 transition cursor-pointer disabled:opacity-50"
          >
            <FileSpreadsheet className="w-3.5 h-3.5 text-emerald-600" />
            <span>{isExporting ? 'Exporting...' : 'Export Excel'}</span>
          </button>
          <button
            onClick={() => {
              setFormData({
                vehicleNumber: '',
                ownerOrganisation: '',
                ownerName: '',
                mobileNumber: '',
                vehicleType: 'Staff Car (Sedan)',
              });
              setFormError('');
              setIsRegisterOpen(true);
            }}
            className="flex items-center gap-1.5 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 text-white text-xs font-semibold rounded shadow-xs transition cursor-pointer"
          >
            <Plus className="w-3.5 h-3.5" />
            Register Vehicle
          </button>
        </div>
      </div>

      {feedbackMsg && (
        <div className="p-3 bg-emerald-50 dark:bg-emerald-950/80 border border-emerald-300 dark:border-emerald-800 rounded-none text-emerald-800 dark:text-emerald-300 text-xs flex items-center gap-2">
          <CheckCircle className="w-4 h-4 text-emerald-600 shrink-0" />
          <span>{feedbackMsg}</span>
        </div>
      )}

      {/* Filter Component */}
      <DataTable
        columns={columns}
        data={vehicles}
        totalCount={totalCount}
        pageNumber={page}
        pageSize={12}
        onPageChange={setPage}
        isLoading={isLoading}
        searchTerm={search}
        onSearchChange={setSearch}
        onRefresh={loadVehicles}
        filterComponent={
          <select
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value)}
            className="bg-white border border-slate-300 rounded-none px-3 py-1.5 text-xs text-slate-800 focus:outline-none focus:border-purple-600 cursor-pointer"
          >
            <option value="">All Statuses</option>
            <option value="Active">Active</option>
            <option value="Inactive">Inactive</option>
          </select>
        }
      />

      {/* Register Vehicle Modal */}
      <Modal
        isOpen={isRegisterOpen}
        onClose={() => setIsRegisterOpen(false)}
        title="Register Vehicle"
        maxWidth="max-w-4xl"
      >
        <form onSubmit={handleRegister} className="space-y-3.5">
          {formError && (
            <div className="p-2.5 bg-rose-50 border border-rose-300 rounded-none text-rose-800 text-xs flex items-center gap-2">
              <AlertOctagon className="w-4 h-4 shrink-0 text-rose-600" />
              <span>{formError}</span>
            </div>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Vehicle No *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. DL 01 AB 1234"
                value={formData.vehicleNumber}
                onChange={(e) => setFormData({ ...formData, vehicleNumber: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-mono uppercase focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Vehicle Type *
              </label>
              <select
                value={formData.vehicleType}
                onChange={(e) => setFormData({ ...formData, vehicleType: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none"
              >
                <option value="Staff Car (Sedan)">Staff Car (Sedan)</option>
                <option value="Gypsy 4x4 / Light Utility">Gypsy 4x4 / Light Utility</option>
                <option value="Heavy Duty Truck / Supply">Heavy Duty Truck / Supply</option>
                <option value="Commercial Contractor Van">Commercial Contractor Van</option>
                <option value="Two-Wheeler / Motorcycle">Two-Wheeler / Motorcycle</option>
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Unit / Dept *
              </label>
              <select
                required
                value={formData.ownerOrganisation}
                onChange={(e) => setFormData({ ...formData, ownerOrganisation: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none"
              >
                <option value="">-- Select Unit --</option>
                {departments.map((d) => (
                  <option key={d.id} value={d.unitName}>
                    {d.unitName} ({d.unitCode})
                  </option>
                ))}
              </select>
            </div>

            <div className="md:col-span-2">
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Owner / Officer Name *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. Col. S.K. Sharma / Driver Naik Ramesh"
                value={formData.ownerName}
                onChange={(e) => setFormData({ ...formData, ownerName: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 placeholder-slate-400 focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Mobile No *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. 9811122334"
                value={formData.mobileNumber}
                onChange={(e) => setFormData({ ...formData, mobileNumber: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-mono focus:border-purple-600 focus:outline-none"
              />
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-3 border-t border-slate-200">
            <button
              type="button"
              onClick={() => setIsRegisterOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-semibold rounded-none transition cursor-pointer"
            >
              Cancel
            </button>
            <button
              type="submit"
              className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none shadow-sm transition cursor-pointer"
            >
              Confirm Registration
            </button>
          </div>
        </form>
      </Modal>

      {/* Edit Vehicle Modal */}
      <Modal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title="Edit Registered Vehicle"
        subtitle={`Vehicle: ${selectedVehicle?.vehicleNumber}`}
        maxWidth="max-w-4xl"
      >
        <form onSubmit={handleUpdate} className="space-y-3.5">
          {formError && (
            <div className="p-2.5 bg-rose-50 border border-rose-300 rounded-none text-rose-800 text-xs">
              {formError}
            </div>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Vehicle No
              </label>
              <input
                type="text"
                required
                value={formData.vehicleNumber}
                onChange={(e) => setFormData({ ...formData, vehicleNumber: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-mono uppercase focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Vehicle Type
              </label>
              <select
                value={formData.vehicleType}
                onChange={(e) => setFormData({ ...formData, vehicleType: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none"
              >
                <option value="Staff Car (Sedan)">Staff Car (Sedan)</option>
                <option value="Gypsy 4x4 / Light Utility">Gypsy 4x4 / Light Utility</option>
                <option value="Heavy Duty Truck / Supply">Heavy Duty Truck / Supply</option>
                <option value="Commercial Contractor Van">Commercial Contractor Van</option>
                <option value="Two-Wheeler / Motorcycle">Two-Wheeler / Motorcycle</option>
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Unit / Dept *
              </label>
              <select
                required
                value={formData.ownerOrganisation}
                onChange={(e) => setFormData({ ...formData, ownerOrganisation: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none"
              >
                <option value="">-- Select Unit --</option>
                {departments.map((d) => (
                  <option key={d.id} value={d.unitName}>
                    {d.unitName} ({d.unitCode})
                  </option>
                ))}
              </select>
            </div>

            <div className="md:col-span-2">
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Owner / Officer Name *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. Col. S.K. Sharma / Driver Naik Ramesh"
                value={formData.ownerName}
                onChange={(e) => setFormData({ ...formData, ownerName: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 placeholder-slate-400 focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Mobile No *
              </label>
              <input
                type="text"
                required
                value={formData.mobileNumber}
                onChange={(e) => setFormData({ ...formData, mobileNumber: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-mono focus:border-purple-600 focus:outline-none"
              />
            </div>
          </div>

          {selectedVehicle && (
            <div className="flex items-center gap-4 p-2.5 bg-white border border-slate-200 rounded-none text-xs">
              <span className="text-slate-700 font-bold">Vehicle Logs:</span>
              <button
                type="button"
                onClick={() => openDetails(selectedVehicle)}
                className="text-purple-700 hover:text-purple-900 font-bold hover:underline cursor-pointer flex items-center gap-1"
              >
                <Eye className="w-3.5 h-3.5" />
                <span>Full Details</span>
              </button>
              <button
                type="button"
                onClick={() => openHistory(selectedVehicle)}
                className="text-emerald-700 hover:text-emerald-900 font-bold hover:underline cursor-pointer flex items-center gap-1"
              >
                <History className="w-3.5 h-3.5" />
                <span>Movement Ledger</span>
              </button>
              <button
                type="button"
                onClick={() => {
                  setIsEditOpen(false);
                  openDeactivateModal(selectedVehicle);
                }}
                className="text-amber-700 hover:text-amber-900 font-bold hover:underline cursor-pointer flex items-center gap-1"
              >
                <span>{selectedVehicle.vehicleStatus === 'Active' ? 'Deactivate' : 'Reactivate'}</span>
              </button>
            </div>
          )}

          <div className="flex items-center justify-between pt-4 border-t border-slate-200">
            {selectedVehicle && (
              <div>
                {!isConfirmingDelete ? (
                  <button
                    type="button"
                    onClick={() => setIsConfirmingDelete(true)}
                    className="flex items-center gap-1.5 px-3 py-2 bg-rose-50 hover:bg-rose-600 text-rose-700 hover:text-white border border-rose-300 text-xs font-bold rounded-none transition cursor-pointer"
                  >
                    <Trash2 className="w-3.5 h-3.5" />
                    <span>Delete Vehicle</span>
                  </button>
                ) : (
                  <div className="flex items-center gap-2 bg-rose-50 p-1.5 border border-rose-300 rounded-none">
                    <span className="text-[11px] font-bold text-rose-800 pl-1">Confirm delete?</span>
                    <button
                      type="button"
                      onClick={() => handleDelete(selectedVehicle.id)}
                      className="px-2.5 py-1 bg-rose-600 hover:bg-rose-500 text-white text-xs font-bold rounded-none transition cursor-pointer"
                    >
                      Yes, Delete
                    </button>
                    <button
                      type="button"
                      onClick={() => setIsConfirmingDelete(false)}
                      className="px-2 py-1 bg-white hover:bg-slate-50 border border-slate-300 text-slate-800 text-xs font-medium rounded-none transition cursor-pointer"
                    >
                      Cancel
                    </button>
                  </div>
                )}
              </div>
            )}

            <div className="flex items-center gap-2 ml-auto">
              <button
                type="button"
                onClick={() => setIsEditOpen(false)}
                className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-semibold rounded-none transition cursor-pointer"
              >
                Cancel
              </button>
              <button
                type="submit"
                className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none transition cursor-pointer shadow-sm"
              >
                Save Changes
              </button>
            </div>
          </div>
        </form>
      </Modal>

      {/* Deactivate / Reactivate Modal */}
      <Modal
        isOpen={isDeactivateOpen}
        onClose={() => setIsDeactivateOpen(false)}
        title={selectedVehicle?.vehicleStatus === 'Active' ? 'Deactivate Vehicle Clearance' : 'Reactivate Vehicle Clearance'}
        subtitle={`Vehicle: ${selectedVehicle?.vehicleNumber} (${selectedVehicle?.ownerName})`}
      >
        <div className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 border border-rose-300 rounded-none text-rose-800 text-xs">
              {formError}
            </div>
          )}

          {selectedVehicle?.vehicleStatus === 'Active' ? (
            <div>
              <p className="text-xs text-slate-700 font-medium mb-3">
                Deactivating this vehicle will immediately deny automated gate barrier opening on ANPR match. You must specify an audit justification.
              </p>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Deactivation Justification / Reason *
              </label>
              <textarea
                rows={3}
                required
                placeholder="e.g. Gate pass expired, security clearance pending review, vehicle reassigned..."
                value={deactivationReason}
                onChange={(e) => setDeactivationReason(e.target.value)}
                className="w-full bg-white border border-slate-300 rounded-none p-3 text-sm text-slate-900 focus:border-rose-500 focus:outline-none"
              />
            </div>
          ) : (
            <div>
              <p className="text-xs text-slate-700 font-medium mb-2">
                This vehicle is currently <span className="text-rose-600 font-bold">INACTIVE</span>.
              </p>
              {selectedVehicle?.deactivationReason && (
                <div className="p-3 bg-white rounded-none border border-slate-200 text-xs text-slate-700 mb-3 font-medium">
                  Previous reason: "{selectedVehicle.deactivationReason}" (by {selectedVehicle.deactivatedBy})
                </div>
              )}
              <p className="text-xs text-emerald-700 font-semibold">
                Reactivating will restore automated ANPR clearance and boom-barrier permission for this vehicle.
              </p>
            </div>
          )}

          <div className="flex justify-end gap-3 pt-4 border-t border-slate-200">
            <button
              onClick={() => setIsDeactivateOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-semibold rounded-none transition cursor-pointer"
            >
              Cancel
            </button>
            <button
              onClick={handleToggleStatus}
              className={`px-5 py-2 text-xs font-bold rounded-none transition ${
                selectedVehicle?.vehicleStatus === 'Active'
                  ? 'bg-rose-600 hover:bg-rose-700 text-white'
                  : 'bg-emerald-600 hover:bg-emerald-700 text-white'
              }`}
            >
              {selectedVehicle?.vehicleStatus === 'Active' ? 'Confirm Deactivation' : 'Confirm Reactivation'}
            </button>
          </div>
        </div>
      </Modal>

      {/* Movement History Modal */}
      <Modal
        isOpen={isHistoryOpen}
        onClose={() => setIsHistoryOpen(false)}
        title={`Movement Ledger: ${selectedVehicle?.vehicleNumber}`}
        subtitle={`Owner: ${selectedVehicle?.ownerName} | ${selectedVehicle?.ownerOrganisation}`}
        maxWidth="max-w-4xl"
      >
        <div className="space-y-4">
          <div className="max-h-96 overflow-y-auto border border-slate-200 rounded-none">
            <table className="w-full text-left text-xs">
              <thead className="bg-white text-slate-900 sticky top-0 uppercase font-black text-[11px] border-b-2 border-slate-200">
                <tr>
                  <th className="p-2.5">Time</th>
                  <th className="p-2.5">Gate</th>
                  <th className="p-2.5">Direction</th>
                  <th className="p-2.5">Decision</th>
                  <th className="p-2.5">Barrier</th>
                  <th className="p-2.5">Type</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100 bg-white">
                {movementsHistory.length === 0 ? (
                  <tr>
                    <td colSpan={6} className="text-center py-8 text-slate-500 font-medium">
                      No entry/exit movements recorded for this vehicle yet.
                    </td>
                  </tr>
                ) : (
                  movementsHistory.map((m) => (
                    <tr key={m.id} className="hover:bg-slate-50">
                      <td className="p-3 font-mono text-slate-800">
                        {new Date(m.movementTime).toLocaleString()}
                      </td>
                      <td className="p-3 text-slate-800 font-semibold">{m.gateName}</td>
                      <td className="p-3">
                        <span
                          className={`font-mono font-bold text-xs ${
                            m.direction === 'IN' ? 'text-emerald-700' : 'text-purple-700'
                          }`}
                        >
                          {m.direction}
                        </span>
                      </td>
                      <td className="p-3">
                        <StatusBadge status={m.decision} />
                      </td>
                      <td className="p-3 font-mono text-slate-700">{m.barrierStatus}</td>
                      <td className="p-3">
                        <span className="text-[10px] text-emerald-700 font-mono font-bold">
                          ANPR CAMERA
                        </span>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>

          <div className="flex justify-end">
            <button
              onClick={() => setIsHistoryOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-semibold rounded-none transition cursor-pointer"
            >
              Close Ledger
            </button>
          </div>
        </div>
      </Modal>

      {/* Vehicle Details Modal */}
      <Modal
        isOpen={isDetailsOpen}
        onClose={() => setIsDetailsOpen(false)}
        title="Vehicle Record Dossier"
        subtitle={`Internal ID: ${selectedVehicle?.id}`}
      >
        {selectedVehicle && (
          <div className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4 p-4 bg-white rounded-none border border-slate-200">
              <div>
                <span className="text-slate-500 font-mono block">Sr. Display No:</span>
                <span className="text-base font-bold text-slate-900">{selectedVehicle.srNo}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Vehicle Number:</span>
                <span className="text-base font-bold text-purple-700 font-mono">{selectedVehicle.vehicleNumber}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Owner Organisation:</span>
                <span className="text-slate-900 font-semibold">{selectedVehicle.ownerOrganisation}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Owner Name:</span>
                <span className="text-slate-900 font-semibold">{selectedVehicle.ownerName}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Mobile Number:</span>
                <span className="text-slate-900 font-mono">{selectedVehicle.mobileNumber}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Vehicle Type:</span>
                <span className="text-slate-900">{selectedVehicle.vehicleType}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Current Movement Status:</span>
                <span className={selectedVehicle.isInside ? 'text-emerald-700 font-bold' : 'text-slate-600'}>
                  {selectedVehicle.isInside ? 'INSIDE BASE COMPOUND' : 'OUTSIDE BASE'}
                </span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Authorization Clearance:</span>
                <StatusBadge status={selectedVehicle.vehicleStatus} />
              </div>
            </div>

            {selectedVehicle.deactivationReason && (
              <div className="p-3 bg-rose-50 border border-rose-300 rounded-none text-rose-800">
                <span className="font-bold block">Deactivation Audit Record:</span>
                <span>{selectedVehicle.deactivationReason} (Marked by {selectedVehicle.deactivatedBy} on {new Date(selectedVehicle.deactivatedAt || '').toLocaleString()})</span>
              </div>
            )}

            <div className="flex justify-end pt-2">
              <button
                onClick={() => setIsDetailsOpen(false)}
                className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-semibold rounded-none transition cursor-pointer"
              >
                Close Dossier
              </button>
            </div>
          </div>
        )}
      </Modal>
    </div>
  );
};
