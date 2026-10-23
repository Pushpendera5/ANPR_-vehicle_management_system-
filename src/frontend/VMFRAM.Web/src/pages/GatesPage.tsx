import React, { useState, useEffect } from 'react';
import { ShieldAlert, Plus, MapPin, Trash2, CheckCircle2 } from 'lucide-react';
import { mastersApi } from '../services/api';
import type { Gate } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { Modal } from '../components/common/Modal';

export const GatesPage: React.FC = () => {
  const [gates, setGates] = useState<Gate[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [selectedGate, setSelectedGate] = useState<Gate | null>(null);

  const [formData, setFormData] = useState({
    gateNumber: '',
    gateName: '',
    gateType: 'Combined',
    location: '',
    description: '',
  });

  const [editData, setEditData] = useState({
    gateNumber: '',
    gateName: '',
    gateType: 'Combined',
    location: '',
    description: '',
    isActive: true,
  });
  const [formError, setFormError] = useState('');
  const [feedbackMsg, setFeedbackMsg] = useState<string | null>(null);
  const [isConfirmingDelete, setIsConfirmingDelete] = useState(false);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const res = await mastersApi.getGates();
      if (res.success) setGates(res.data);
    } catch (err) {
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError('');
    try {
      const res = await mastersApi.createGate(formData);
      if (res.success) {
        setIsCreateOpen(false);
        setFormData({ gateNumber: '', gateName: '', gateType: 'Combined', location: '', description: '' });
        loadData();
        setFeedbackMsg('Gate created successfully.');
        setTimeout(() => setFeedbackMsg(null), 3000);
      } else {
        setFormError(res.message || 'Failed to create gate.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || err.message || 'Error creating gate.');
    }
  };

  const handleOpenEdit = (g: Gate) => {
    setSelectedGate(g);
    setFormError('');
    setIsConfirmingDelete(false);
    setEditData({
      gateNumber: g.gateNumber,
      gateName: g.gateName,
      gateType: g.gateType || 'Combined',
      location: g.location || '',
      description: g.description || '',
      isActive: g.isActive,
    });
    setIsEditOpen(true);
  };

  const handleUpdate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedGate) return;
    setFormError('');
    try {
      const res = await mastersApi.updateGate(selectedGate.id, editData);
      if (res.success) {
        setIsEditOpen(false);
        loadData();
        setFeedbackMsg('Gate updated successfully.');
        setTimeout(() => setFeedbackMsg(null), 3000);
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Error updating gate.');
    }
  };

  const handleDelete = async (id: string) => {
    setFormError('');
    try {
      const res = await mastersApi.deleteGate(id);
      if (res.success) {
        setIsEditOpen(false);
        setIsConfirmingDelete(false);
        setSelectedGate(null);
        await loadData();
        setFeedbackMsg('Gate removed successfully.');
        setTimeout(() => setFeedbackMsg(null), 3500);
      } else {
        setFormError(res.message || 'Failed to delete gate.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || err.message || 'Failed to delete gate.');
    }
  };

  const columns: Column<Gate>[] = [
    {
      header: 'Gate No.',
      render: (g) => (
        <span className="font-mono font-bold text-purple-700 text-xs">{g.gateNumber}</span>
      ),
    },
    {
      header: 'Gate Name',
      render: (g) => (
        <span className="font-bold text-slate-900 text-xs block">{g.gateName}</span>
      ),
    },
    {
      header: 'Gate Type',
      render: (g) => (
        <span className="text-xs font-bold uppercase tracking-wider text-purple-700 px-2 py-0.5 bg-purple-50 border border-purple-200">
          {g.gateType}
        </span>
      ),
    },
    {
      header: 'Location',
      render: (g) => (
        <div className="flex items-center gap-1.5 text-slate-800 text-xs font-medium">
          <MapPin className="w-3.5 h-3.5 text-purple-700 shrink-0" />
          <span>{g.location}</span>
        </div>
      ),
    },
    {
      header: 'Description',
      render: (g) => (
        <span className="text-slate-600 text-xs">{g.description || '—'}</span>
      ),
    },
    {
      header: 'Status',
      render: (g) => (
        <span
          className={`inline-flex items-center gap-1.5 text-xs font-bold ${
            g.isActive ? 'text-emerald-700 bg-emerald-50 px-2 py-0.5 border border-emerald-200' : 'text-rose-700 bg-rose-50 px-2 py-0.5 border border-rose-200'
          }`}
        >
          <span className="w-1.5 h-1.5 rounded-full bg-current"></span>
          {g.isActive ? 'OPERATIONAL' : 'OFFLINE'}
        </span>
      ),
    },
    {
      header: 'Action',
      className: 'text-right',
      render: (g) => (
        <div className="flex items-center justify-end">
          <button
            onClick={() => handleOpenEdit(g)}
            className="font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 hover:underline transition cursor-pointer"
            title="Edit Gate"
          >
            Edit
          </button>
        </div>
      ),
    },
  ];

  return (
    <div className="space-y-3">
      {/* Header Banner */}
      <div className="flex flex-wrap items-center justify-between gap-3 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3 rounded-md shadow-xs">
        <div className="flex items-center gap-2.5">
          <ShieldAlert className="w-5 h-5 text-purple-600 dark:text-purple-400 flex-shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white">Gates</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">Perimeter gates, lanes, and access checkpoints</p>
          </div>
        </div>

        <button
          onClick={() => { setFormError(''); setIsCreateOpen(true); }}
          className="flex items-center gap-1.5 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 text-white text-xs font-medium rounded shadow-xs transition cursor-pointer"
        >
          <Plus className="w-3.5 h-3.5" />
          Add Gate
        </button>
      </div>

      {feedbackMsg && (
        <div className="p-3 bg-emerald-50 dark:bg-emerald-950/80 border border-emerald-300 dark:border-emerald-800 rounded-none text-emerald-800 dark:text-emerald-300 text-xs flex items-center gap-2">
          <CheckCircle2 className="w-4 h-4 text-emerald-600 shrink-0" />
          <span>{feedbackMsg}</span>
        </div>
      )}

      {/* Gates Table */}
      <DataTable
        columns={columns}
        data={gates}
        isLoading={isLoading}
        onRefresh={loadData}
        emptyMessage="No security gates configured."
      />

      {/* ALL-IN-ONE EDIT GATE MODAL */}
      <Modal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title={`Edit Gate: ${selectedGate?.gateName}`}
        subtitle="Update gate details"
        size="md"
      >
        <form onSubmit={handleUpdate} className="space-y-4 text-xs">
          {formError && (
            <div className="p-3 bg-rose-50 border border-rose-300 rounded-none text-rose-800 text-xs">
              {formError}
            </div>
          )}
          <div>
            <label className="block font-bold text-slate-800 uppercase tracking-wider mb-1">
              Gate Number / Code *
            </label>
            <input
              type="text"
              required
              value={editData.gateNumber}
              onChange={(e) => setEditData({ ...editData, gateNumber: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-xs text-slate-900 font-mono font-bold focus:border-purple-600 focus:outline-none"
            />
          </div>

          <div>
            <label className="block font-bold text-slate-800 uppercase tracking-wider mb-1">
              Gate Designation / Name *
            </label>
            <input
              type="text"
              required
              value={editData.gateName}
              onChange={(e) => setEditData({ ...editData, gateName: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-xs text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
            />
          </div>

          <div>
            <label className="block font-bold text-slate-800 uppercase tracking-wider mb-1">
              Gate Type *
            </label>
            <select
              value={editData.gateType}
              onChange={(e) => setEditData({ ...editData, gateType: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-xs text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
            >
              <option value="Combined">Combined (Vehicular & Pedestrian)</option>
              <option value="Vehicle">Vehicle Ingress / Egress Only</option>
              <option value="Pedestrian">Pedestrian Turnstile Gate</option>
              <option value="Emergency">VIP / Emergency Escort Gate</option>
            </select>
          </div>

          <div>
            <label className="block font-bold text-slate-800 uppercase tracking-wider mb-1">
              Physical Location / Coordinate *
            </label>
            <input
              type="text"
              required
              value={editData.location}
              onChange={(e) => setEditData({ ...editData, location: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-xs text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
            />
          </div>

          <div>
            <label className="block font-bold text-slate-800 uppercase tracking-wider mb-1">
              Description / Notes
            </label>
            <textarea
              rows={2}
              value={editData.description}
              onChange={(e) => setEditData({ ...editData, description: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-xs text-slate-900 font-medium focus:border-purple-600 focus:outline-none resize-none"
            />
          </div>

          <div>
            <label className="flex items-center gap-2 cursor-pointer select-none">
              <input
                type="checkbox"
                checked={editData.isActive}
                onChange={(e) => setEditData({ ...editData, isActive: e.target.checked })}
                className="w-4 h-4 rounded-none text-purple-600 focus:ring-purple-500 accent-purple-600"
              />
              <span className="text-xs font-bold text-slate-900 dark:text-white">
                Gate Operational & Active
              </span>
            </label>
          </div>

          <div className="flex items-center justify-between pt-3 border-t border-slate-200 dark:border-slate-800">
            {selectedGate && (
              <div>
                {!isConfirmingDelete ? (
                  <button
                    type="button"
                    onClick={() => setIsConfirmingDelete(true)}
                    className="flex items-center gap-1.5 px-3 py-2 bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-300 text-xs font-bold rounded-none transition cursor-pointer"
                  >
                    <Trash2 className="w-3.5 h-3.5" />
                    <span>Delete Gate</span>
                  </button>
                ) : (
                  <div className="flex items-center gap-2 bg-white p-1.5 border border-rose-300 rounded-none">
                    <span className="text-[11px] font-bold text-rose-700 pl-1">Confirm delete?</span>
                    <button
                      type="button"
                      onClick={() => handleDelete(selectedGate.id)}
                      className="px-2.5 py-1 bg-rose-600 hover:bg-rose-500 text-white text-xs font-bold rounded-none transition cursor-pointer"
                    >
                      Yes, Delete
                    </button>
                    <button
                      type="button"
                      onClick={() => setIsConfirmingDelete(false)}
                      className="px-2 py-1 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-medium rounded-none transition cursor-pointer"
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
                className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 rounded-none text-xs font-semibold transition cursor-pointer"
              >
                Cancel
              </button>
              <button
                type="submit"
                className="px-4 py-2 bg-purple-600 hover:bg-purple-700 text-white rounded-none text-xs font-bold transition shadow-sm cursor-pointer"
              >
                Save Changes
              </button>
            </div>
          </div>
        </form>
      </Modal>

      {/* Simple Create Modal */}
      <Modal isOpen={isCreateOpen} onClose={() => setIsCreateOpen(false)} title="Add Gate" subtitle="Register new security checkpoint" size="md">
        <form onSubmit={handleCreate} className="space-y-4 text-xs">
          {formError && (
            <div className="p-3 bg-rose-50 border border-rose-300 rounded-none text-rose-800 text-xs">
              {formError}
            </div>
          )}
          <div>
            <label className="block font-semibold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
              Gate Number / Code *
            </label>
            <input
              type="text"
              required
              placeholder="e.g. G-04"
              value={formData.gateNumber}
              onChange={(e) => setFormData({ ...formData, gateNumber: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-xs text-slate-900 font-mono font-bold focus:border-purple-600 focus:outline-none"
            />
          </div>

          <div>
            <label className="block font-bold text-slate-800 uppercase tracking-wider mb-1">
              Gate Designation / Name *
            </label>
            <input
              type="text"
              required
              placeholder="e.g. South Perimeter Logistics Gate"
              value={formData.gateName}
              onChange={(e) => setFormData({ ...formData, gateName: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-xs text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
            />
          </div>

          <div>
            <label className="block font-bold text-slate-800 uppercase tracking-wider mb-1">
              Gate Type *
            </label>
            <select
              value={formData.gateType}
              onChange={(e) => setFormData({ ...formData, gateType: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-xs text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
            >
              <option value="Combined">Combined (Vehicular & Pedestrian)</option>
              <option value="Vehicle">Vehicle Ingress / Egress Only</option>
              <option value="Pedestrian">Pedestrian Turnstile Gate</option>
              <option value="Emergency">VIP / Emergency Escort Gate</option>
            </select>
          </div>

          <div>
            <label className="block font-bold text-slate-800 uppercase tracking-wider mb-1">
              Physical Location / Coordinate *
            </label>
            <input
              type="text"
              required
              placeholder="e.g. South Sector Outer Perimeter Barrier 3"
              value={formData.location}
              onChange={(e) => setFormData({ ...formData, location: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-xs text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
            />
          </div>

          <div>
            <label className="block font-bold text-slate-800 uppercase tracking-wider mb-1">
              Description / Notes
            </label>
            <textarea
              rows={2}
              placeholder="Optional notes..."
              value={formData.description}
              onChange={(e) => setFormData({ ...formData, description: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-xs text-slate-900 font-medium focus:border-purple-600 focus:outline-none resize-none"
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-slate-200">
            <button
              type="button"
              onClick={() => setIsCreateOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 rounded-none text-xs font-semibold transition cursor-pointer"
            >
              Cancel
            </button>
            <button
              type="submit"
              className="px-4 py-2 bg-purple-600 hover:bg-purple-700 text-white rounded-none text-xs font-bold transition shadow-sm"
            >
              Save Gate
            </button>
          </div>
        </form>
      </Modal>
    </div>
  );
};
