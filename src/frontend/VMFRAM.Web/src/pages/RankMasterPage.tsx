import React, { useState, useEffect } from 'react';
import { Award, Plus, Trash2, CheckCircle2, AlertOctagon } from 'lucide-react';
import { mastersApi } from '../services/api';
import type { Rank } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { Modal } from '../components/common/Modal';

export const RankMasterPage: React.FC = () => {
  const [ranks, setRanks] = useState<Rank[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [categoryFilter, setCategoryFilter] = useState('ALL');
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [selectedRank, setSelectedRank] = useState<Rank | null>(null);

  const [formData, setFormData] = useState({
    rankCode: '',
    rankName: '',
    category: 'Officers',
    seniorityOrder: 1,
    description: '',
  });

  const [editData, setEditData] = useState({
    rankCode: '',
    rankName: '',
    category: 'Officers',
    seniorityOrder: 1,
    description: '',
    isActive: true,
  });

  const [formError, setFormError] = useState('');
  const [feedbackMsg, setFeedbackMsg] = useState<string | null>(null);
  const [isConfirmingDelete, setIsConfirmingDelete] = useState(false);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const res = await mastersApi.getRanks();
      if (res.success) setRanks(res.data);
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
      const res = await mastersApi.createRank(formData);
      if (res.success) {
        setIsCreateOpen(false);
        setFormData({ rankCode: '', rankName: '', category: 'Officers', seniorityOrder: ranks.length + 1, description: '' });
        loadData();
        setFeedbackMsg('Rank created successfully.');
        setTimeout(() => setFeedbackMsg(null), 3000);
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Error creating rank.');
    }
  };

  const handleOpenEdit = (r: Rank) => {
    setSelectedRank(r);
    setFormError('');
    setIsConfirmingDelete(false);
    setEditData({
      rankCode: r.rankCode,
      rankName: r.rankName,
      category: r.category || 'Officers',
      seniorityOrder: r.seniorityOrder,
      description: r.description || '',
      isActive: r.isActive,
    });
    setIsEditOpen(true);
  };

  const handleUpdate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedRank) return;
    setFormError('');
    try {
      const res = await mastersApi.updateRank(selectedRank.id, editData);
      if (res.success) {
        setIsEditOpen(false);
        loadData();
        setFeedbackMsg('Rank updated successfully.');
        setTimeout(() => setFeedbackMsg(null), 3000);
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Error updating rank.');
    }
  };

  const handleDelete = async (id: string) => {
    setFormError('');
    try {
      const res = await mastersApi.deleteRank(id);
      if (res.success) {
        setIsEditOpen(false);
        setIsConfirmingDelete(false);
        setSelectedRank(null);
        await loadData();
        setFeedbackMsg('Rank deleted successfully.');
        setTimeout(() => setFeedbackMsg(null), 3000);
      } else {
        setFormError(res.message || 'Failed to delete rank.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || err.message || 'Error deleting rank.');
    }
  };

  const filteredRanks = ranks.filter((r) => {
    if (categoryFilter === 'ALL') return true;
    return r.category.toLowerCase() === categoryFilter.toLowerCase();
  });

  const columns: Column<Rank>[] = [
    {
      header: 'Seniority',
      render: (r: Rank) => (
        <span className="font-mono text-xs font-bold text-purple-700">
          #{r.seniorityOrder}
        </span>
      ),
      className: 'w-20',
    },
    {
      header: 'Rank Name & Code',
      render: (r: Rank) => (
        <div className="flex items-center gap-2">
          <Award className="w-4 h-4 text-purple-600 shrink-0" />
          <div>
            <span className="font-bold text-slate-900 text-xs block">{r.rankName}</span>
            <span className="text-[11px] text-slate-500 font-mono tracking-wider">{r.rankCode}</span>
          </div>
        </div>
      ),
    },
    {
      header: 'Category',
      render: (r: Rank) => (
        <span className="text-xs font-bold text-slate-800">
          {r.category}
        </span>
      ),
    },
    {
      header: 'Role & Appointment',
      render: (r: Rank) => <span className="text-xs text-slate-800 font-medium">{r.description || '—'}</span>,
    },
    {
      header: 'Status',
      render: (r: Rank) => (
        r.isActive ? (
          <span className="inline-flex items-center gap-1.5 text-xs font-bold text-emerald-600 font-mono">
            <span className="w-1.5 h-1.5 rounded-full bg-emerald-500 inline-block" /> ACTIVE
          </span>
        ) : (
          <span className="inline-flex items-center gap-1.5 text-xs font-bold text-rose-600 font-mono">
            <span className="w-1.5 h-1.5 rounded-full bg-rose-500 inline-block" /> INACTIVE
          </span>
        )
      ),
    },
    {
      header: 'Action',
      className: 'text-right',
      render: (r: Rank) => (
        <div className="flex items-center justify-end">
          <button
            onClick={() => handleOpenEdit(r)}
            className="font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 uppercase tracking-wider hover:underline transition cursor-pointer"
            title="Edit Rank Details"
          >
            Edit
          </button>
        </div>
      ),
    },
  ];

  return (
    <div className="space-y-3">
      {/* Header */}
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-3 bg-white dark:bg-slate-900 p-3 border border-slate-200 dark:border-slate-800 rounded-md shadow-xs">
        <div>
          <div className="flex items-center gap-2">
            <Award className="w-5 h-5 text-purple-600" />
            <h1 className="text-sm font-bold text-slate-900 dark:text-white">
              Ranks
            </h1>
          </div>
          <p className="text-xs text-slate-500 dark:text-slate-400 mt-0.5">
            Rank classifications, designations, and seniority directory
          </p>
        </div>

        <div className="flex items-center gap-2">
          <button
            onClick={() => {
              setFormData({ rankCode: '', rankName: '', category: 'Officers', seniorityOrder: ranks.length + 1, description: '' });
              setFormError('');
              setIsCreateOpen(true);
            }}
            className="flex items-center gap-1.5 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 text-white font-medium text-xs rounded shadow-xs transition cursor-pointer"
          >
            <Plus className="w-3.5 h-3.5" />
            Add Rank
          </button>
        </div>
      </div>

      {feedbackMsg && (
        <div className="flex items-center gap-2 p-3 bg-emerald-50 border border-emerald-300 text-emerald-800 text-xs rounded-none">
          <CheckCircle2 className="w-4 h-4 text-emerald-600 shrink-0" />
          <span>{feedbackMsg}</span>
        </div>
      )}

      <DataTable
        columns={columns}
        data={filteredRanks}
        isLoading={isLoading}
        emptyMessage="No ranks configured in Rank Master."
        filterComponent={
          <select
            value={categoryFilter}
            onChange={(e) => setCategoryFilter(e.target.value)}
            className="text-xs border border-slate-300 dark:border-slate-700 bg-white dark:bg-slate-800 text-slate-700 dark:text-slate-300 rounded px-2.5 py-1.5 focus:outline-none focus:ring-1 focus:ring-purple-500"
          >
            <option value="ALL">All Categories</option>
            <option value="Officers">Officers</option>
            <option value="JCO">Junior Commissioned Officer (JCO)</option>
            <option value="Other Ranks">Other Ranks</option>
            <option value="Civilian">Civilian</option>
          </select>
        }
      />

      {/* Create Modal */}
      <Modal
        isOpen={isCreateOpen}
        onClose={() => setIsCreateOpen(false)}
        title="Add New Military Rank"
        subtitle="Rank will be immediately selectable in Personnel Registration and Visitor Approvals"
      >
        <form onSubmit={handleCreate} className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 border border-rose-300 text-rose-800 text-xs flex items-center gap-2 rounded-none">
              <AlertOctagon className="w-4 h-4 shrink-0 text-rose-600" />
              <span>{formError}</span>
            </div>
          )}

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase mb-1">Rank Code *</label>
              <input
                type="text"
                required
                placeholder="e.g. COL, MAJ, HAV"
                value={formData.rankCode}
                onChange={(e) => setFormData({ ...formData, rankCode: e.target.value })}
                className="w-full bg-white border border-slate-300 px-3 py-2 text-sm text-slate-900 font-mono uppercase focus:border-purple-600 focus:outline-none rounded-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase mb-1">Rank Name *</label>
              <input
                type="text"
                required
                placeholder="e.g. Colonel, Major, Havildar"
                value={formData.rankName}
                onChange={(e) => setFormData({ ...formData, rankName: e.target.value })}
                className="w-full bg-white border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none rounded-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase mb-1">Rank Category *</label>
              <select
                value={formData.category}
                onChange={(e) => setFormData({ ...formData, category: e.target.value })}
                className="w-full bg-white border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none rounded-none cursor-pointer"
              >
                <option value="Officers">Officers</option>
                <option value="JCO">Junior Commissioned Officer (JCO)</option>
                <option value="Other Ranks">Other Ranks (Soldiers / NCO)</option>
                <option value="Civilian">Civilian Staff / MoD</option>
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase mb-1">Seniority Order (1 = Apex) *</label>
              <input
                type="number"
                required
                min={1}
                value={formData.seniorityOrder}
                onChange={(e) => setFormData({ ...formData, seniorityOrder: parseInt(e.target.value) || 1 })}
                className="w-full bg-white border border-slate-300 px-3 py-2 text-sm text-slate-900 font-mono focus:border-purple-600 focus:outline-none rounded-none"
              />
            </div>

            <div className="md:col-span-2">
              <label className="block text-xs font-bold text-slate-800 uppercase mb-1">Description / Protocol Role</label>
              <input
                type="text"
                placeholder="e.g. Commanding Officer, Senior Staff Officer"
                value={formData.description}
                onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                className="w-full bg-white border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none rounded-none"
              />
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-slate-200">
            <button
              type="button"
              onClick={() => setIsCreateOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-semibold rounded-none transition cursor-pointer"
            >
              Cancel
            </button>
            <button
              type="submit"
              className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none transition shadow-sm"
            >
              Save Rank
            </button>
          </div>
        </form>
      </Modal>

      {/* Edit Modal */}
      <Modal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title="Edit Military Rank"
        subtitle={`Rank Code: ${selectedRank?.rankCode}`}
      >
        <form onSubmit={handleUpdate} className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 border border-rose-300 text-rose-800 text-xs flex items-center gap-2 rounded-none">
              <AlertOctagon className="w-4 h-4 shrink-0 text-rose-600" />
              <span>{formError}</span>
            </div>
          )}

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase mb-1">Rank Code *</label>
              <input
                type="text"
                required
                value={editData.rankCode}
                onChange={(e) => setEditData({ ...editData, rankCode: e.target.value })}
                className="w-full bg-white border border-slate-300 px-3 py-2 text-sm text-slate-900 font-mono uppercase focus:border-purple-600 focus:outline-none rounded-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase mb-1">Rank Name *</label>
              <input
                type="text"
                required
                value={editData.rankName}
                onChange={(e) => setEditData({ ...editData, rankName: e.target.value })}
                className="w-full bg-white border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none rounded-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase mb-1">Rank Category *</label>
              <select
                value={editData.category}
                onChange={(e) => setEditData({ ...editData, category: e.target.value })}
                className="w-full bg-white border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none rounded-none cursor-pointer"
              >
                <option value="Officers">Officers</option>
                <option value="JCO">Junior Commissioned Officer (JCO)</option>
                <option value="Other Ranks">Other Ranks (Soldiers / NCO)</option>
                <option value="Civilian">Civilian Staff / MoD</option>
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase mb-1">Seniority Order *</label>
              <input
                type="number"
                required
                min={1}
                value={editData.seniorityOrder}
                onChange={(e) => setEditData({ ...editData, seniorityOrder: parseInt(e.target.value) || 1 })}
                className="w-full bg-white border border-slate-300 px-3 py-2 text-sm text-slate-900 font-mono focus:border-purple-600 focus:outline-none rounded-none"
              />
            </div>

            <div className="md:col-span-2">
              <label className="block text-xs font-bold text-slate-800 uppercase mb-1">Description / Protocol Role</label>
              <input
                type="text"
                value={editData.description}
                onChange={(e) => setEditData({ ...editData, description: e.target.value })}
                className="w-full bg-white border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none rounded-none"
              />
            </div>

            <div>
              <label className="flex items-center gap-2 cursor-pointer pt-2">
                <input
                  type="checkbox"
                  checked={editData.isActive}
                  onChange={(e) => setEditData({ ...editData, isActive: e.target.checked })}
                  className="w-4 h-4 text-purple-600 border-slate-300 rounded-none"
                />
                <span className="text-xs font-bold text-slate-800">Active Status</span>
              </label>
            </div>
          </div>

          <div className="flex justify-between items-center pt-4 border-t border-slate-200">
            <div>
              {!isConfirmingDelete ? (
                <button
                  type="button"
                  onClick={() => setIsConfirmingDelete(true)}
                  className="px-3 py-2 bg-rose-50 hover:bg-rose-600 border border-rose-300 text-rose-700 hover:text-white text-xs font-semibold rounded-none transition flex items-center gap-1.5 cursor-pointer"
                >
                  <Trash2 className="w-3.5 h-3.5" />
                  Delete Rank
                </button>
              ) : (
                <div className="flex items-center gap-2">
                  <span className="text-[11px] text-rose-800 font-bold">Sure?</span>
                  <button
                    type="button"
                    onClick={() => selectedRank && handleDelete(selectedRank.id)}
                    className="px-2.5 py-1.5 bg-rose-600 hover:bg-rose-700 text-white text-xs font-black transition cursor-pointer"
                  >
                    Confirm Delete
                  </button>
                  <button
                    type="button"
                    onClick={() => setIsConfirmingDelete(false)}
                    className="px-2 py-1.5 bg-white hover:bg-slate-50 border border-slate-300 text-slate-800 text-xs transition cursor-pointer"
                  >
                    Cancel
                  </button>
                </div>
              )}
            </div>

            <div className="flex gap-3">
              <button
                type="button"
                onClick={() => setIsEditOpen(false)}
                className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-semibold rounded-none transition cursor-pointer"
              >
                Close
              </button>
              <button
                type="submit"
                className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none transition shadow-sm"
              >
                Update Rank
              </button>
            </div>
          </div>
        </form>
      </Modal>
    </div>
  );
};
