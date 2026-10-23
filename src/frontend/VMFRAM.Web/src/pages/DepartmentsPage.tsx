import React, { useState, useEffect } from 'react';
import { Building2, Plus, Trash2, CheckCircle2 } from 'lucide-react';
import { mastersApi } from '../services/api';
import type { Department } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { Modal } from '../components/common/Modal';

export const DepartmentsPage: React.FC = () => {
  const [depts, setDepts] = useState<Department[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [selectedDept, setSelectedDept] = useState<Department | null>(null);

  const [formData, setFormData] = useState({
    unitCode: '',
    unitName: '',
    headOfUnit: '',
    contactNumber: '',
  });

  const [editData, setEditData] = useState({
    unitCode: '',
    unitName: '',
    headOfUnit: '',
    contactNumber: '',
    isActive: true,
  });
  const [formError, setFormError] = useState('');
  const [feedbackMsg, setFeedbackMsg] = useState<string | null>(null);
  const [isConfirmingDelete, setIsConfirmingDelete] = useState(false);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const res = await mastersApi.getDepartments();
      if (res.success) setDepts(res.data);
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
      const res = await mastersApi.createDepartment(formData);
      if (res.success) {
        setIsCreateOpen(false);
        setFormData({ unitCode: '', unitName: '', headOfUnit: '', contactNumber: '' });
        loadData();
        setFeedbackMsg('Department created successfully.');
        setTimeout(() => setFeedbackMsg(null), 3000);
      } else {
        setFormError(res.message || 'Failed to create department.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || err.message || 'Error creating department.');
    }
  };

  const handleOpenEdit = (d: Department) => {
    setSelectedDept(d);
    setFormError('');
    setIsConfirmingDelete(false);
    setEditData({
      unitCode: d.unitCode,
      unitName: d.unitName,
      headOfUnit: d.headOfUnit || '',
      contactNumber: d.contactNumber || '',
      isActive: d.isActive,
    });
    setIsEditOpen(true);
  };

  const handleUpdate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedDept) return;
    setFormError('');
    try {
      const res = await mastersApi.updateDepartment(selectedDept.id, editData);
      if (res.success) {
        setIsEditOpen(false);
        loadData();
        setFeedbackMsg('Department updated successfully.');
        setTimeout(() => setFeedbackMsg(null), 3000);
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Error updating department.');
    }
  };

  const handleDelete = async (id: string) => {
    setFormError('');
    try {
      const res = await mastersApi.deleteDepartment(id);
      if (res.success) {
        setIsEditOpen(false);
        setIsConfirmingDelete(false);
        setSelectedDept(null);
        await loadData();
        setFeedbackMsg('Department deleted successfully.');
        setTimeout(() => setFeedbackMsg(null), 3500);
      } else {
        setFormError(res.message || 'Failed to delete department.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || err.message || 'Failed to delete department.');
    }
  };

  const columns: Column<Department>[] = [
    {
      header: 'Unit Code',
      render: (d) => (
        <span className="font-mono font-bold text-purple-600 dark:text-purple-400 text-xs">{d.unitCode}</span>
      ),
    },
    {
      header: 'Department / Unit Name',
      render: (d) => (
        <span className="font-bold text-slate-900 dark:text-white text-xs block">{d.unitName}</span>
      ),
    },
    {
      header: 'Head of Unit (CO)',
      render: (d) => (
        <span className="text-slate-800 dark:text-slate-200 text-xs font-semibold">{d.headOfUnit || '—'}</span>
      ),
    },
    {
      header: 'Intercom / Ext.',
      render: (d) => (
        <span className="font-mono text-slate-800 dark:text-slate-300 text-xs">{d.contactNumber || '—'}</span>
      ),
    },
    {
      header: 'Status',
      render: (d) => (
        <span
          className={`text-xs font-bold flex items-center gap-1.5 ${
            d.isActive ? 'text-emerald-500' : 'text-rose-500'
          }`}
        >
          <span className="w-1.5 h-1.5 rounded-full bg-current"></span>
          {d.isActive ? 'Active' : 'Disabled'}
        </span>
      ),
    },
    {
      header: 'Action',
      className: 'text-right',
      render: (d) => (
        <div className="flex items-center justify-end">
          <button
            onClick={() => handleOpenEdit(d)}
            className="font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 hover:underline transition cursor-pointer"
            title="Edit Unit"
          >
            Edit
          </button>
        </div>
      ),
    },
  ];

  return (
    <div className="space-y-3">
      <div className="flex flex-wrap items-center justify-between gap-3 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3 rounded-md shadow-xs">
        <div className="flex items-center gap-2.5">
          <Building2 className="w-5 h-5 text-purple-600 dark:text-purple-400 flex-shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white leading-tight">Departments</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">Units, regiments, and office departments directory</p>
          </div>
        </div>

        <button
          onClick={() => { setFormError(''); setIsCreateOpen(true); }}
          className="flex items-center gap-1.5 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 text-white text-xs font-medium rounded shadow-xs transition cursor-pointer"
        >
          <Plus className="w-3.5 h-3.5" />
          Add Department
        </button>
      </div>

      {feedbackMsg && (
        <div className="p-3 bg-emerald-50 dark:bg-emerald-950/80 border border-emerald-300 dark:border-emerald-800 rounded-none text-emerald-800 dark:text-emerald-300 text-xs flex items-center gap-2">
          <CheckCircle2 className="w-4 h-4 text-emerald-600 shrink-0" />
          <span>{feedbackMsg}</span>
        </div>
      )}

      <DataTable columns={columns} data={depts} isLoading={isLoading} onRefresh={loadData} />

      {/* ALL-IN-ONE EDIT DEPARTMENT MODAL */}
      <Modal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title={`Edit Department: ${selectedDept?.unitName}`}
        subtitle="Update department details"
      >
        <form onSubmit={handleUpdate} className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 border border-rose-300 rounded-none text-rose-800 text-xs">
              {formError}
            </div>
          )}
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-bold text-slate-900 dark:text-slate-300 uppercase tracking-wider mb-1">
                Unit Code *
              </label>
              <input
                type="text"
                required
                value={editData.unitCode}
                onChange={(e) => setEditData({ ...editData, unitCode: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none p-2.5 text-sm text-slate-900 font-mono font-bold uppercase focus:border-purple-600 focus:outline-none"
              />
            </div>
            <div>
              <label className="block text-xs font-bold text-slate-900 uppercase tracking-wider mb-1">
                Unit / Branch Name *
              </label>
              <input
                type="text"
                required
                value={editData.unitName}
                onChange={(e) => setEditData({ ...editData, unitName: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none p-2.5 text-sm text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
              />
            </div>
            <div>
              <label className="block text-xs font-bold text-slate-900 uppercase tracking-wider mb-1">
                Head of Unit (CO)
              </label>
              <input
                type="text"
                value={editData.headOfUnit}
                onChange={(e) => setEditData({ ...editData, headOfUnit: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none p-2.5 text-sm text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
              />
            </div>
            <div>
              <label className="block text-xs font-bold text-slate-900 uppercase tracking-wider mb-1">
                Contact Phone / Ext
              </label>
              <input
                type="text"
                value={editData.contactNumber}
                onChange={(e) => setEditData({ ...editData, contactNumber: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none p-2.5 text-sm text-slate-900 font-mono font-bold focus:border-purple-600 focus:outline-none"
              />
            </div>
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
                Unit Operational & Active
              </span>
            </label>
          </div>

          <div className="flex items-center justify-between pt-4 border-t border-slate-200 dark:border-slate-800">
            {selectedDept && (
              <div>
                {!isConfirmingDelete ? (
                  <button
                    type="button"
                    onClick={() => setIsConfirmingDelete(true)}
                    className="flex items-center gap-1.5 px-3 py-2 bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-300 text-xs font-bold rounded-none transition cursor-pointer"
                  >
                    <Trash2 className="w-3.5 h-3.5" />
                    <span>Delete Department</span>
                  </button>
                ) : (
                  <div className="flex items-center gap-2 bg-white p-1.5 border border-rose-300 rounded-none">
                    <span className="text-[11px] font-bold text-rose-700 pl-1">Confirm delete?</span>
                    <button
                      type="button"
                      onClick={() => handleDelete(selectedDept.id)}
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
                className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-semibold rounded-none transition cursor-pointer"
              >
                Cancel
              </button>
              <button
                type="submit"
                className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none transition cursor-pointer"
              >
                Save Changes
              </button>
            </div>
          </div>
        </form>
      </Modal>

      {/* CREATE MODAL */}
      <Modal isOpen={isCreateOpen} onClose={() => setIsCreateOpen(false)} title="Add Department" subtitle="Register new military unit or branch">
        <form onSubmit={handleCreate} className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 border border-rose-300 rounded-none text-rose-800 text-xs">
              {formError}
            </div>
          )}
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Unit Code *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. SIG-HQ"
                value={formData.unitCode}
                onChange={(e) => setFormData({ ...formData, unitCode: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none p-2.5 text-sm text-slate-900 font-mono font-bold uppercase focus:border-purple-600 focus:outline-none"
              />
            </div>
            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Department / Unit Name *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. Corps of Signals"
                value={formData.unitName}
                onChange={(e) => setFormData({ ...formData, unitName: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none p-2.5 text-sm text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
              />
            </div>
            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Head of Unit (CO)
              </label>
              <input
                type="text"
                placeholder="e.g. Col. V. Malhotra"
                value={formData.headOfUnit}
                onChange={(e) => setFormData({ ...formData, headOfUnit: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none p-2.5 text-sm text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
              />
            </div>
            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Contact Phone / Ext
              </label>
              <input
                type="text"
                placeholder="011-230101"
                value={formData.contactNumber}
                onChange={(e) => setFormData({ ...formData, contactNumber: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none p-2.5 text-sm text-slate-900 font-mono font-bold focus:border-purple-600 focus:outline-none"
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
              className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none transition cursor-pointer"
            >
              Save Department
            </button>
          </div>
        </form>
      </Modal>
    </div>
  );
};
