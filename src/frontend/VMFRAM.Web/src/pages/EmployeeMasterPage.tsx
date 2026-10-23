import React, { useState, useEffect } from 'react';
import {
  Users,
  Plus,
  History,
  Eye,
  FileSpreadsheet,
  AlertOctagon,
  Trash2,
  CheckCircle,
} from 'lucide-react';
import { employeesApi, mastersApi, integrationApi, exportReportToExcel } from '../services/api';
import type { Employee, AttendanceEvent, Department, Shift, Rank } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { StatusBadge } from '../components/common/StatusBadge';
import { Modal } from '../components/common/Modal';
import { BiofaceEnrollment } from '../components/common/BiofaceEnrollment';

export const EmployeeMasterPage: React.FC = () => {
  const [employees, setEmployees] = useState<Employee[]>([]);
  const [departments, setDepartments] = useState<Department[]>([]);
  const [shifts, setShifts] = useState<Shift[]>([]);
  const [ranks, setRanks] = useState<Rank[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [isExporting, setIsExporting] = useState(false);
  const [enrolledFacePhoto, setEnrolledFacePhoto] = useState<string>('');
  const [search, setSearch] = useState('');
  const [departmentFilter, setDepartmentFilter] = useState('');
  const [statusFilter, setStatusFilter] = useState('');
  const [isLoading, setIsLoading] = useState(true);

  // Modals
  const [isRegisterOpen, setIsRegisterOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [isHistoryOpen, setIsHistoryOpen] = useState(false);
  const [isDetailsOpen, setIsDetailsOpen] = useState(false);
  const [isDeactivateOpen, setIsDeactivateOpen] = useState(false);

  const [selectedEmployee, setSelectedEmployee] = useState<Employee | null>(null);
  const [attendanceHistory, setAttendanceHistory] = useState<AttendanceEvent[]>([]);
  const [deactivationReason, setDeactivationReason] = useState('');
  const [feedbackMsg, setFeedbackMsg] = useState<string | null>(null);
  const [isConfirmingDelete, setIsConfirmingDelete] = useState(false);

  // Form State
  const [formData, setFormData] = useState({
    armyNumber: '',
    rank: '',
    name: '',
    unitBranch: '',
    appointment: '',
    mobileNumber: '',
    departmentId: '',
    shiftId: '',
  });
  const [formError, setFormError] = useState('');

  const loadData = async () => {
    setIsLoading(true);
    try {
      const [empRes, deptsRes, shiftsRes, ranksRes] = await Promise.all([
        employeesApi.getEmployees({
          search,
          department: departmentFilter,
          status: statusFilter,
          page,
          pageSize: 12,
        }),
        mastersApi.getDepartments(),
        mastersApi.getShifts(),
        mastersApi.getRanks(),
      ]);

      if (empRes.success) {
        setEmployees(empRes.data.items);
        setTotalCount(empRes.data.totalCount);
      }
      if (deptsRes.success) setDepartments(deptsRes.data);
      if (shiftsRes.success) setShifts(shiftsRes.data);
      if (ranksRes.success) setRanks(ranksRes.data);
    } catch (err) {
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [page, search, departmentFilter, statusFilter]);

  const handleRegister = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError('');
    try {
      const isBase64 = enrolledFacePhoto && enrolledFacePhoto.length > 50 && (enrolledFacePhoto.startsWith('data:') || enrolledFacePhoto.includes(','));
      const res = await employeesApi.registerEmployee({
        ...formData,
        departmentId: formData.departmentId || undefined,
        shiftId: formData.shiftId || undefined,
        faceEnrollmentReference: enrolledFacePhoto || undefined,
      });
      if (res.success) {
        if (isBase64) {
          try {
            await integrationApi.enrollBioface({
              personId: formData.armyNumber.trim().toUpperCase(),
              name: `${formData.rank} ${formData.name}`,
              photoBase64: enrolledFacePhoto,
              personType: 'Employee',
            });
          } catch (bioErr) {
            console.warn('Bioface auto-sync notice:', bioErr);
          }
        }
        setIsRegisterOpen(false);
        setEnrolledFacePhoto('');
        setFormData({
          armyNumber: '',
          rank: 'Major',
          name: '',
          unitBranch: 'Corps of Signals',
          appointment: '',
          mobileNumber: '',
          departmentId: '',
          shiftId: '',
        });
        loadData();
        setFeedbackMsg('Personnel registered successfully and synced with Face Recognition Machine.');
        setTimeout(() => setFeedbackMsg(null), 3500);
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Registration failed. Army Number must be unique.');
    }
  };

  const handleUpdate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedEmployee) return;
    setFormError('');
    try {
      const res = await employeesApi.updateEmployee(selectedEmployee.id, {
        ...formData,
        departmentId: formData.departmentId || undefined,
        shiftId: formData.shiftId || undefined,
        faceEnrollmentReference: enrolledFacePhoto || undefined,
      });
      if (res.success) {
        setIsEditOpen(false);
        loadData();
        setFeedbackMsg('Personnel updated successfully.');
        setTimeout(() => setFeedbackMsg(null), 3500);
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Update failed.');
    }
  };

  const handleDelete = async (id: string) => {
    setFormError('');
    try {
      const res = await employeesApi.deleteEmployee(id);
      if (res.success) {
        setIsEditOpen(false);
        setIsConfirmingDelete(false);
        setSelectedEmployee(null);
        await loadData();
        setFeedbackMsg('Personnel record deleted successfully and removed from Face Recognition Machine.');
        setTimeout(() => setFeedbackMsg(null), 3500);
      } else {
        setFormError(res.message || 'Failed to delete personnel.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || err.message || 'Failed to delete personnel.');
    }
  };

  const handleToggleStatus = async () => {
    if (!selectedEmployee) return;
    try {
      if (selectedEmployee.authorizationStatus === 'Authorized') {
        if (!deactivationReason.trim()) {
          setFormError('Audit reason is required for marking personnel unauthorized.');
          return;
        }
        await employeesApi.deactivateEmployee(selectedEmployee.id, deactivationReason);
      } else {
        await employeesApi.activateEmployee(selectedEmployee.id);
      }
      setIsDeactivateOpen(false);
      setDeactivationReason('');
      loadData();
    } catch (err) {
      console.error(err);
    }
  };

  const openHistory = async (e: Employee) => {
    setSelectedEmployee(e);
    setIsHistoryOpen(true);
    try {
      const res = await employeesApi.getAttendanceHistory(e.id, { page: 1, pageSize: 20 });
      if (res.success) {
        setAttendanceHistory(res.data.items);
      }
    } catch (err) {
      console.error(err);
    }
  };

  const openEdit = (e: Employee) => {
    setSelectedEmployee(e);
    setIsConfirmingDelete(false);
    setFormData({
      armyNumber: e.armyNumber,
      rank: e.rank,
      name: e.name,
      unitBranch: e.unitBranch,
      appointment: e.appointment,
      mobileNumber: e.mobileNumber,
      departmentId: e.departmentId || '',
      shiftId: e.shiftId || '',
    });
    setFormError('');
    setIsEditOpen(true);
  };

  const openDeactivateModal = (e: Employee) => {
    setSelectedEmployee(e);
    setDeactivationReason('');
    setFormError('');
    setIsDeactivateOpen(true);
  };

  const columns: Column<Employee>[] = [
    {
      header: 'Sr No.',
      accessor: 'srNo',
      className: 'w-16 font-mono text-center font-bold text-xs text-slate-500 dark:text-slate-400',
    },
    {
      header: 'Army No.',
      render: (e) => (
        <span className="font-mono font-bold text-purple-600 dark:text-purple-400 text-xs">
          {e.armyNumber}
        </span>
      ),
    },
    {
      header: 'Rank',
      render: (e) => (
        <span className="font-semibold text-slate-800 dark:text-slate-200 text-xs">{e.rank}</span>
      ),
    },
    {
      header: 'Personnel Name',
      render: (e) => (
        <span className="font-bold text-slate-900 dark:text-white text-xs block">
          {e.name}
        </span>
      ),
    },
    {
      header: 'Unit / Branch',
      render: (e) => (
        <span className="font-medium text-slate-800 dark:text-slate-200 text-xs">{e.unitBranch}</span>
      ),
    },
    {
      header: 'Appointment',
      render: (e) => (
        <span className="text-slate-700 dark:text-slate-300 text-xs">{e.appointment || '—'}</span>
      ),
    },
    {
      header: 'Status',
      render: (e) => <StatusBadge status={e.authorizationStatus} />,
    },
    {
      header: 'Face Biometrics',
      render: (e) => (
        e.faceEnrollmentReference ? (
          <span className="inline-flex items-center gap-1.5 text-xs font-bold text-emerald-600 dark:text-emerald-400">
            <span className="w-1.5 h-1.5 rounded-full bg-emerald-500 inline-block" /> Enrolled
          </span>
        ) : (
          <span className="inline-flex items-center gap-1.5 text-xs font-bold text-purple-600 dark:text-purple-400">
            <span className="w-1.5 h-1.5 rounded-full bg-purple-500 inline-block" /> Pending
          </span>
        )
      ),
    },
    {
      header: 'Action',
      className: 'text-right',
      render: (e) => (
        <div className="flex items-center justify-end">
          <button
            onClick={() => openEdit(e)}
            className="font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 hover:underline transition cursor-pointer"
            title="Edit Personnel"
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
      <div className="flex flex-wrap items-center justify-between gap-3 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3 rounded-md shadow-xs">
        <div className="flex items-center gap-2.5">
          <Users className="w-5 h-5 text-purple-600 dark:text-purple-400 flex-shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white leading-tight">Employees</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">Personnel records and biometric clearance directory</p>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <button
            onClick={async () => {
              try {
                setIsExporting(true);
                await exportReportToExcel('attendance');
              } catch (err) {
                console.error('Failed to export attendance report', err);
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
                armyNumber: '',
                rank: ranks.length > 0 ? ranks[0].rankName : '',
                name: '',
                unitBranch: departments.length > 0 ? departments[0].unitName : '',
                appointment: '',
                mobileNumber: '',
                departmentId: departments.length > 0 ? departments[0].id : '',
                shiftId: shifts.length > 0 ? shifts[0].id : '',
              });
              setFormError('');
              setEnrolledFacePhoto('');
              setIsRegisterOpen(true);
            }}
            className="flex items-center gap-1.5 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 text-white text-xs font-semibold rounded shadow-xs transition cursor-pointer"
          >
            <Plus className="w-3.5 h-3.5" />
            Register Employee
          </button>
        </div>
      </div>

      {feedbackMsg && (
        <div className="p-3 bg-emerald-50 dark:bg-emerald-950/80 border border-emerald-300 dark:border-emerald-800 rounded-none text-emerald-800 dark:text-emerald-300 text-xs flex items-center gap-2">
          <CheckCircle className="w-4 h-4 text-emerald-600 shrink-0" />
          <span>{feedbackMsg}</span>
        </div>
      )}

      {/* Filter Row */}
      <DataTable
        columns={columns}
        data={employees}
        totalCount={totalCount}
        pageNumber={page}
        pageSize={12}
        onPageChange={setPage}
        isLoading={isLoading}
        searchTerm={search}
        onSearchChange={setSearch}
        onRefresh={loadData}
        filterComponent={
          <div className="flex items-center gap-2">
            <select
              value={departmentFilter}
              onChange={(e) => setDepartmentFilter(e.target.value)}
              className="bg-white border border-slate-300 rounded-none px-3 py-1.5 text-xs text-slate-900 font-bold focus:outline-none focus:border-purple-600"
            >
              <option value="">All Units</option>
              {departments.map((d) => (
                <option key={d.id} value={d.id}>
                  {d.unitName}
                </option>
              ))}
            </select>
            <select
              value={statusFilter}
              onChange={(e) => setStatusFilter(e.target.value)}
              className="bg-white border border-slate-300 rounded-none px-3 py-1.5 text-xs text-slate-900 font-bold focus:outline-none focus:border-purple-600"
            >
              <option value="">All Authorizations</option>
              <option value="Authorized">Authorized</option>
              <option value="Unauthorized">Unauthorized</option>
            </select>
          </div>
        }
      />

      {/* Register Personnel Modal */}
      <Modal
        isOpen={isRegisterOpen}
        onClose={() => setIsRegisterOpen(false)}
        title="Register Personnel"
        maxWidth="max-w-5xl"
      >
        <form onSubmit={handleRegister} className="space-y-3.5">
          {formError && (
            <div className="p-2.5 bg-rose-50 border border-rose-300 rounded-none text-rose-800 text-xs flex items-center gap-2">
              <AlertOctagon className="w-4 h-4 shrink-0 text-rose-600" />
              <span>{formError}</span>
            </div>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-3">
            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Army No *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. IC-61245P"
                value={formData.armyNumber}
                onChange={(e) => setFormData({ ...formData, armyNumber: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-mono font-bold uppercase focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Rank *
              </label>
              <select
                required
                value={formData.rank}
                onChange={(e) => setFormData({ ...formData, rank: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
              >
                <option value="">-- Select Rank --</option>
                {ranks.map((r) => (
                  <option key={r.id} value={r.rankName}>
                    {r.rankName} ({r.rankCode})
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Full Name *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. Vikram Malhotra"
                value={formData.name}
                onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Unit / Branch *
              </label>
              <select
                required
                value={formData.departmentId}
                onChange={(e) => {
                  const deptId = e.target.value;
                  const selectedDept = departments.find((d) => d.id === deptId);
                  setFormData({
                    ...formData,
                    departmentId: deptId,
                    unitBranch: selectedDept ? selectedDept.unitName : '',
                  });
                }}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
              >
                <option value="">-- Select Unit --</option>
                {departments.map((d) => (
                  <option key={d.id} value={d.id}>
                    {d.unitName} ({d.unitCode})
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Appointment / Role
              </label>
              <input
                type="text"
                value={formData.appointment}
                onChange={(e) => setFormData({ ...formData, appointment: e.target.value })}
                placeholder="e.g. CO, Adjutant, 2IC"
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 placeholder-slate-500 font-bold focus:border-purple-600 focus:outline-none"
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
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-mono font-bold focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div className="sm:col-span-2">
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Shift
              </label>
              <select
                value={formData.shiftId}
                onChange={(e) => setFormData({ ...formData, shiftId: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
              >
                <option value="">General Shift</option>
                {shifts.map((s) => (
                  <option key={s.id} value={s.id}>
                    {s.shiftName} ({s.startTime} - {s.endTime})
                  </option>
                ))}
              </select>
            </div>
          </div>

          {/* Mivanta Bioface Face Registration */}
          <BiofaceEnrollment
            onFaceCaptured={(photo) => setEnrolledFacePhoto(photo)}
            targetPersonId={formData.armyNumber}
            targetPersonName={formData.name}
            isVisitor={false}
          />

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

      {/* Edit Personnel Modal */}
      <Modal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title="Edit Personnel Records"
        subtitle={`Army No: ${selectedEmployee?.armyNumber}`}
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
                Army No
              </label>
              <input
                type="text"
                required
                value={formData.armyNumber}
                onChange={(e) => setFormData({ ...formData, armyNumber: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-mono font-bold uppercase focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Rank *
              </label>
              <select
                required
                value={formData.rank}
                onChange={(e) => setFormData({ ...formData, rank: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
              >
                <option value="">-- Select Rank --</option>
                {ranks.map((r) => (
                  <option key={r.id} value={r.rankName}>
                    {r.rankName} ({r.rankCode})
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Full Name *
              </label>
              <input
                type="text"
                required
                value={formData.name}
                onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Unit / Branch *
              </label>
              <select
                required
                value={formData.departmentId || ''}
                onChange={(e) => {
                  const deptId = e.target.value;
                  const selectedDept = departments.find((d) => d.id === deptId);
                  setFormData({
                    ...formData,
                    departmentId: deptId,
                    unitBranch: selectedDept ? selectedDept.unitName : '',
                  });
                }}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-bold focus:border-purple-600 focus:outline-none"
              >
                <option value="">-- Select Unit --</option>
                {departments.map((d) => (
                  <option key={d.id} value={d.id}>
                    {d.unitName} ({d.unitCode})
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Appointment / Role
              </label>
              <input
                type="text"
                value={formData.appointment}
                onChange={(e) => setFormData({ ...formData, appointment: e.target.value })}
                placeholder="e.g. CO, Adjutant, 2IC"
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 placeholder-slate-500 font-bold focus:border-purple-600 focus:outline-none"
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
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-mono font-bold focus:border-purple-600 focus:outline-none"
              />
            </div>
          </div>

          {selectedEmployee && (
            <div className="flex items-center gap-4 p-2.5 bg-purple-50 border border-purple-200 rounded-none text-xs">
              <span className="text-slate-700 font-bold">Records & Dossier:</span>
              <button
                type="button"
                onClick={() => setIsDetailsOpen(true)}
                className="text-purple-400 hover:text-purple-300 font-bold hover:underline cursor-pointer flex items-center gap-1"
              >
                <Eye className="w-3.5 h-3.5" />
                <span>Full Dossier</span>
              </button>
              <button
                type="button"
                onClick={() => openHistory(selectedEmployee)}
                className="text-emerald-400 hover:text-emerald-300 font-bold hover:underline cursor-pointer flex items-center gap-1"
              >
                <History className="w-3.5 h-3.5" />
                <span>Attendance Logs</span>
              </button>
              <button
                type="button"
                onClick={() => {
                  setIsEditOpen(false);
                  openDeactivateModal(selectedEmployee);
                }}
                className="text-amber-600 hover:text-amber-500 font-bold hover:underline cursor-pointer flex items-center gap-1"
              >
                <span>{selectedEmployee.authorizationStatus === 'Authorized' ? 'Revoke Auth' : 'Restore Auth'}</span>
              </button>
            </div>
          )}

          <div className="flex items-center justify-between pt-4 border-t border-slate-800">
            {selectedEmployee && (
              <div>
                {!isConfirmingDelete ? (
                  <button
                    type="button"
                    onClick={() => setIsConfirmingDelete(true)}
                    className="flex items-center gap-1.5 px-3 py-2 bg-rose-50 hover:bg-rose-100 text-rose-700 border border-rose-300 text-xs font-bold rounded-none transition cursor-pointer"
                  >
                    <Trash2 className="w-3.5 h-3.5" />
                    <span>Delete Personnel</span>
                  </button>
                ) : (
                  <div className="flex items-center gap-2 bg-white p-1.5 border border-rose-300 rounded-none">
                    <span className="text-[11px] font-bold text-rose-700 pl-1">Confirm delete?</span>
                    <button
                      type="button"
                      onClick={() => handleDelete(selectedEmployee.id)}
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
                className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none transition cursor-pointer shadow-sm"
              >
                Save Changes
              </button>
            </div>
          </div>
        </form>
      </Modal>

      {/* Deactivate Modal */}
      <Modal
        isOpen={isDeactivateOpen}
        onClose={() => setIsDeactivateOpen(false)}
        title={selectedEmployee?.authorizationStatus === 'Authorized' ? 'Mark Personnel Unauthorized' : 'Reauthorize Personnel'}
        subtitle={`Personnel: ${selectedEmployee?.rank} ${selectedEmployee?.name} (${selectedEmployee?.armyNumber})`}
      >
        <div className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 border border-rose-300 rounded-none text-rose-800 text-xs">
              {formError}
            </div>
          )}

          {selectedEmployee?.authorizationStatus === 'Authorized' ? (
            <div>
              <p className="text-xs text-slate-700 mb-3">
                Marking unauthorized will deny physical entry at face turnstiles and flag attempts for military police.
              </p>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Justification / Military Police Order *
              </label>
              <textarea
                rows={3}
                required
                placeholder="e.g. Disciplinary suspension, posting order transferred, medical leave..."
                value={deactivationReason}
                onChange={(e) => setDeactivationReason(e.target.value)}
                className="w-full bg-white border border-slate-300 rounded-none p-3 text-sm text-slate-900 font-medium focus:border-rose-500 focus:outline-none"
              />
            </div>
          ) : (
            <p className="text-xs text-emerald-600 font-bold">
              Confirm re-authorization for this personnel to reinstate access clearance.
            </p>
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
              className={`px-5 py-2 text-xs font-bold rounded-none transition ${selectedEmployee?.authorizationStatus === 'Authorized'
                  ? 'bg-rose-600 hover:bg-rose-500 text-white'
                  : 'bg-emerald-600 hover:bg-emerald-500 text-white'
                }`}
            >
              Confirm Status Change
            </button>
          </div>
        </div>
      </Modal>

      {/* Attendance History Modal */}
      <Modal
        isOpen={isHistoryOpen}
        onClose={() => setIsHistoryOpen(false)}
        title={`Attendance Recognition History: ${selectedEmployee?.armyNumber}`}
        subtitle={`${selectedEmployee?.rank} ${selectedEmployee?.name} | ${selectedEmployee?.unitBranch}`}
        maxWidth="max-w-4xl"
      >
        <div className="space-y-4">
          <div className="max-h-96 overflow-y-auto border border-purple-500/20 dark:border-purple-900/40 rounded-none border-t-2 border-t-purple-600">
            <table className="w-full text-left text-xs">
              <thead className="bg-purple-50/40 dark:bg-purple-950/30 text-purple-950 dark:text-purple-200 sticky top-0 uppercase font-bold text-[11px] border-b border-purple-200 dark:border-purple-900/40">
                <tr>
                  <th className="p-2.5">Event Timestamp</th>
                  <th className="p-2.5">Direction</th>
                  <th className="p-2.5">Gate Terminal</th>
                  <th className="p-2.5">Device Code</th>
                  <th className="p-2.5">Confidence Score</th>
                  <th className="p-2.5">Mode</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-purple-100/40 dark:divide-slate-800/60">
                {attendanceHistory.length === 0 ? (
                  <tr>
                    <td colSpan={6} className="text-center py-8 text-slate-500">
                      No raw attendance events logged yet for this personnel.
                    </td>
                  </tr>
                ) : (
                  attendanceHistory.map((ae) => (
                    <tr key={ae.id} className="hover:bg-purple-50">
                      <td className="p-3 font-mono text-slate-800 font-semibold">
                        {new Date(ae.eventTime).toLocaleString()}
                      </td>
                      <td className="p-3">
                        <span
                          className={`font-mono font-bold text-xs ${ae.direction === 'IN' ? 'text-emerald-700' : 'text-purple-700'
                            }`}
                        >
                          {ae.direction}
                        </span>
                      </td>
                      <td className="p-3 text-slate-800 font-medium">{ae.gateName || 'Main Turnstile'}</td>
                      <td className="p-3 font-mono text-slate-600 font-semibold">{ae.deviceCode || 'FACE-T1'}</td>
                      <td className="p-3 font-mono text-emerald-700 font-bold">
                        {ae.confidenceScore ? `${(ae.confidenceScore * 100).toFixed(1)}%` : '—'}
                      </td>
                      <td className="p-3">
                        <span className="text-[10px] text-emerald-700 font-mono font-bold">
                          BIOFACE TERMINAL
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
              Close History
            </button>
          </div>
        </div>
      </Modal>

      {/* Personnel Dossier Modal */}
      <Modal
        isOpen={isDetailsOpen}
        onClose={() => setIsDetailsOpen(false)}
        title="Personnel Military Dossier"
        subtitle={`Army No: ${selectedEmployee?.armyNumber}`}
      >
        {selectedEmployee && (
          <div className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4 p-4 bg-white rounded-none border border-slate-200 shadow-sm">
              <div>
                <span className="text-slate-500 font-mono block">Sr. Display No:</span>
                <span className="text-base font-bold text-slate-900">{selectedEmployee.srNo}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Army Number:</span>
                <span className="text-base font-bold text-purple-700 font-mono">{selectedEmployee.armyNumber}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Rank & Name:</span>
                <span className="text-slate-900 font-bold">{selectedEmployee.rank} {selectedEmployee.name}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Unit / Branch:</span>
                <span className="text-slate-800 font-semibold">{selectedEmployee.unitBranch}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Appointment:</span>
                <span className="text-slate-800 font-mono">{selectedEmployee.appointment || '—'}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Mobile:</span>
                <span className="text-slate-800 font-mono">{selectedEmployee.mobileNumber}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Clearance Status:</span>
                <StatusBadge status={selectedEmployee.authorizationStatus} />
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Face Recognition Status:</span>
                <span className="text-slate-800 font-mono">{selectedEmployee.faceEnrollmentStatus}</span>
              </div>
            </div>

            {selectedEmployee.deactivationReason && (
              <div className="p-3 bg-rose-50 border border-rose-200 rounded-none text-rose-700">
                <span className="font-bold block">Status Revocation Reason:</span>
                <span>{selectedEmployee.deactivationReason}</span>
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
