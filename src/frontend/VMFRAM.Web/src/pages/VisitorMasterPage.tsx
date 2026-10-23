import React, { useState, useEffect } from 'react';
import {
  UserCheck,
  Plus,
  History,
  CheckCircle2,
  XCircle,
  LogIn,
  LogOut,
  Eye,
  FileSpreadsheet,
  Trash2,
} from 'lucide-react';
import { visitorsApi, mastersApi, integrationApi, authApi } from '../services/api';
import type { Visitor, VisitorVisit, Gate, Department, User } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { StatusBadge } from '../components/common/StatusBadge';
import { Modal } from '../components/common/Modal';
import { BiofaceEnrollment } from '../components/common/BiofaceEnrollment';
import { toLocalDateTimeInputString } from '../utils/dateUtils';


export const VisitorMasterPage: React.FC = () => {
  const [visitors, setVisitors] = useState<Visitor[]>([]);
  const [gates, setGates] = useState<Gate[]>([]);
  const [departments, setDepartments] = useState<Department[]>([]);
  const [systemUsers, setSystemUsers] = useState<User[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [enrolledFacePhoto, setEnrolledFacePhoto] = useState<string>('');
  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('');
  const [onlyExpiringSoon, setOnlyExpiringSoon] = useState(false);
  const [onlyCurrentlyInside, setOnlyCurrentlyInside] = useState(false);
  const [isLoading, setIsLoading] = useState(true);

  // Modals
  const [isRegisterOpen, setIsRegisterOpen] = useState(false);
  const [isApproveOpen, setIsApproveOpen] = useState(false);
  const [isCheckInOpen, setIsCheckInOpen] = useState(false);
  const [isCheckOutOpen, setIsCheckOutOpen] = useState(false);
  const [isHistoryOpen, setIsHistoryOpen] = useState(false);
  const [isDetailsOpen, setIsDetailsOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);

  const [editData, setEditData] = useState({
    name: '',
    idNumber: '',
    idType: 'Aadhaar Card',
    mobileNumber: '',
    purpose: '',
    meetingWithWhom: '',
    hostDepartment: '',
    permissionValidFrom: '',
    permissionValidUntil: '',
    remarks: '',
  });

  const [selectedVisitor, setSelectedVisitor] = useState<Visitor | null>(null);
  const [visitsHistory, setVisitsHistory] = useState<VisitorVisit[]>([]);
  const [approvalComments, setApprovalComments] = useState('');

  // CheckIn state
  const [checkInGateId, setCheckInGateId] = useState('');
  const [checkInPassNumber, setCheckInPassNumber] = useState('');
  const [checkInVehicleNumber, setCheckInVehicleNumber] = useState('');
  const [checkInRemarks, setCheckInRemarks] = useState('');
  const [checkOutRemarks, setCheckOutRemarks] = useState('');

  // Form State
  const [formData, setFormData] = useState({
    name: '',
    idNumber: '',
    idType: 'Aadhaar Card',
    mobileNumber: '',
    purpose: '',
    meetingWithWhom: '',
    hostDepartment: 'Corps of Signals',
    validFrom: toLocalDateTimeInputString(),
    validUntil: toLocalDateTimeInputString(new Date(Date.now() + 24 * 3600 * 1000)),
    remarks: '',
  });
  const [formError, setFormError] = useState('');
  const [feedbackMsg, setFeedbackMsg] = useState<string | null>(null);
  const [isConfirmingDelete, setIsConfirmingDelete] = useState(false);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const [visRes, gatesRes, deptsRes, usersRes] = await Promise.all([
        visitorsApi.getVisitors({
          search,
          status: statusFilter,
          expiringSoon: onlyExpiringSoon ? true : undefined,
          currentlyInside: onlyCurrentlyInside ? true : undefined,
          page,
          pageSize: 12,
        }),
        mastersApi.getGates(),
        mastersApi.getDepartments(),
        authApi.getUsers(),
      ]);

      if (visRes.success) {
        setVisitors(visRes.data.items);
        setTotalCount(visRes.data.totalCount);
      }
      if (gatesRes.success) {
        setGates(gatesRes.data);
        if (gatesRes.data.length > 0 && !checkInGateId) setCheckInGateId(gatesRes.data[0].id);
      }
      if (deptsRes.success) setDepartments(deptsRes.data);
      if (usersRes.success) setSystemUsers(usersRes.data);
    } catch (err) {
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [page, search, statusFilter, onlyExpiringSoon, onlyCurrentlyInside]);

  const handleRegister = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError('');
    try {
      const calculatedValidFrom = formData.validFrom ? new Date(formData.validFrom).toISOString() : new Date().toISOString();
      const calculatedValidUntil = formData.validUntil ? new Date(formData.validUntil).toISOString() : new Date(Date.now() + 86400000).toISOString();

      const payload: any = {
        name: formData.name,
        idNumber: formData.idNumber,
        idType: formData.idType,
        mobileNumber: formData.mobileNumber,
        purpose: formData.purpose,
        meetingWithWhom: formData.meetingWithWhom,
        hostDepartment: formData.hostDepartment,
        permissionValidFrom: calculatedValidFrom,
        permissionValidUntil: calculatedValidUntil,
        remarks: formData.remarks,
        autoAuthorize: false,
      };

      payload.faceEnrollmentReference = enrolledFacePhoto || undefined;

      const isBase64 = enrolledFacePhoto && enrolledFacePhoto.length > 50 && (enrolledFacePhoto.startsWith('data:') || enrolledFacePhoto.includes(','));
      const res = await visitorsApi.registerVisitor(payload);
      if (res.success) {
        if (isBase64) {
          try {
            await integrationApi.enrollBioface({
              personId: formData.idNumber.trim().toUpperCase(),
              name: formData.name,
              photoBase64: enrolledFacePhoto,
              personType: 'Visitor',
              validUntil: calculatedValidUntil,
            });
          } catch (bioErr) {
            console.warn('Bioface visitor auto-sync notice:', bioErr);
          }
        }
        setIsRegisterOpen(false);
        setEnrolledFacePhoto('');
        setFormData({
          name: '',
          idNumber: '',
          idType: 'Aadhaar Card',
          mobileNumber: '',
          purpose: '',
          meetingWithWhom: '',
          hostDepartment: 'Corps of Signals',
          validFrom: toLocalDateTimeInputString(),
          validUntil: toLocalDateTimeInputString(new Date(Date.now() + 24 * 3600 * 1000)),
          remarks: '',
        });
        loadData();
        setFeedbackMsg('Visitor registered successfully and synced with Face Recognition Machine.');
        setTimeout(() => setFeedbackMsg(null), 3500);
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Failed to register visitor pass.');
    }
  };

  const handleApprove = async (approved: boolean) => {
    if (!selectedVisitor) return;
    try {
      if (approved) {
        await visitorsApi.approveVisitor(selectedVisitor.id, approvalComments);
      } else {
        await visitorsApi.rejectVisitor(selectedVisitor.id, approvalComments);
      }
      setIsApproveOpen(false);
      setApprovalComments('');
      loadData();
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Error processing clearance.');
    }
  };

  const handleCheckIn = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedVisitor) return;
    setFormError('');
    try {
      const res = await visitorsApi.checkIn({
        visitorId: selectedVisitor.id,
        gateId: checkInGateId,
        passNumber: checkInPassNumber,
        vehicleNumber: checkInVehicleNumber,
        remarks: checkInRemarks,
      });
      if (res.success) {
        setIsCheckInOpen(false);
        setCheckInPassNumber('');
        setCheckInVehicleNumber('');
        setCheckInRemarks('');
        loadData();
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Check-in failed. Verify authorization and validity.');
    }
  };

  const openHistory = async (v: Visitor) => {
    setSelectedVisitor(v);
    setIsHistoryOpen(true);
    try {
      const res = await visitorsApi.getVisits(v.id, { page: 1, pageSize: 20 });
      if (res.success) {
        setVisitsHistory(res.data.items);
      }
    } catch (err) {
      console.error(err);
    }
  };

  const openCheckOut = async (v: Visitor) => {
    setSelectedVisitor(v);
    setCheckOutRemarks('');
    setIsCheckOutOpen(true);
  };

  const handleExecuteCheckOut = async () => {
    if (!selectedVisitor) return;
    try {
      const visits = await visitorsApi.getVisits(selectedVisitor.id);
      const active = visits.data.items.find((vv) => vv.status === 'Inside');
      if (active) {
        await visitorsApi.checkOut(active.id, checkOutRemarks);
        setIsCheckOutOpen(false);
        loadData();
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Checkout failed.');
    }
  };

  const openEdit = (v: Visitor) => {
    setSelectedVisitor(v);
    setEditData({
      name: v.name,
      idNumber: v.idNumber,
      idType: v.idType || 'Aadhaar Card',
      mobileNumber: v.mobileNumber,
      purpose: v.purpose,
      meetingWithWhom: v.meetingWithWhom,
      hostDepartment: v.hostDepartment || '',
      permissionValidFrom: v.permissionValidFrom ? v.permissionValidFrom.slice(0, 16) : '',
      permissionValidUntil: v.permissionValidUntil ? v.permissionValidUntil.slice(0, 16) : '',
      remarks: v.remarks || '',
    });
    setFormError('');
    setIsConfirmingDelete(false);
    setIsEditOpen(true);
  };

  const handleUpdate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedVisitor) return;
    setFormError('');
    try {
      const res = await visitorsApi.updateVisitor(selectedVisitor.id, {
        name: editData.name,
        idNumber: editData.idNumber,
        idType: editData.idType,
        mobileNumber: editData.mobileNumber,
        purpose: editData.purpose,
        meetingWithWhom: editData.meetingWithWhom,
        hostDepartment: editData.hostDepartment,
        permissionValidFrom: editData.permissionValidFrom ? new Date(editData.permissionValidFrom).toISOString() : selectedVisitor.permissionValidFrom,
        permissionValidUntil: editData.permissionValidUntil ? new Date(editData.permissionValidUntil).toISOString() : selectedVisitor.permissionValidUntil,
        remarks: editData.remarks,
      });
      if (res.success) {
        setIsEditOpen(false);
        loadData();
        setFeedbackMsg('Visitor updated successfully.');
        setTimeout(() => setFeedbackMsg(null), 3000);
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Failed to update visitor.');
    }
  };

  const handleDeleteVisitor = async (id: string) => {
    setFormError('');
    try {
      const res = await visitorsApi.deleteVisitor(id);
      if (res.success) {
        setIsEditOpen(false);
        setIsConfirmingDelete(false);
        setSelectedVisitor(null);
        await loadData();
        setFeedbackMsg('Visitor pass deleted successfully and removed from Face Recognition Machine.');
        setTimeout(() => setFeedbackMsg(null), 3500);
      } else {
        setFormError(res.message || 'Failed to delete visitor pass.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || err.message || 'Failed to delete visitor pass.');
    }
  };

  const columns: Column<Visitor>[] = [
    {
      header: 'Sr No.',
      accessor: 'srNo',
      className: 'w-16 font-mono text-center font-bold text-xs text-slate-500 dark:text-slate-400',
    },
    {
      header: 'Visitor Name',
      render: (v) => (
        <span className="font-bold text-slate-900 dark:text-white text-xs block">{v.name}</span>
      ),
    },
    {
      header: 'ID Credentials',
      render: (v) => (
        <div>
          <span className="font-mono font-bold text-purple-600 dark:text-purple-400 text-xs block">{v.idNumber}</span>
          {v.idType && <span className="block text-[11px] text-slate-500 dark:text-slate-400 font-sans">{v.idType}</span>}
        </div>
      ),
    },
    {
      header: 'Mobile No.',
      render: (v) => (
        <span className="font-mono text-xs text-slate-800 dark:text-slate-200 font-medium">{v.mobileNumber || '—'}</span>
      ),
    },
    {
      header: 'Purpose',
      render: (v) => (
        <span className="text-xs text-slate-800 dark:text-slate-200 font-medium">{v.purpose}</span>
      ),
    },
    {
      header: 'Host Officer',
      render: (v) => (
        <div>
          <span className="font-semibold text-slate-900 dark:text-slate-200 text-xs block">{v.meetingWithWhom}</span>
          {v.hostDepartment && <span className="block text-[11px] text-slate-500 dark:text-slate-400">{v.hostDepartment}</span>}
        </div>
      ),
    },
    {
      header: 'Clearance',
      render: (v) => <StatusBadge status={v.authorizationStatus} />,
    },
    {
      header: 'Valid Until',
      render: (v) => (
        <span className="font-mono text-xs text-slate-800 dark:text-slate-300 font-medium">
          {new Date(v.permissionValidUntil).toLocaleDateString([], { day: '2-digit', month: 'short', year: 'numeric' })}
        </span>
      ),
    },
    {
      header: 'Action',
      className: 'text-right',
      render: (v) => (
        <div className="flex items-center justify-end">
          <button
            onClick={() => openEdit(v)}
            className="font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 hover:underline transition cursor-pointer"
            title="Edit Visitor Pass"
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
          <UserCheck className="w-5 h-5 text-purple-600 dark:text-purple-400 flex-shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white leading-tight">Visitors</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">Visitor entry passes, approvals, and clearance directory</p>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <a
            href="/api/v1/reports/visitors/export"
            download
            className="flex items-center gap-1.5 px-3 py-1.5 bg-slate-50 hover:bg-slate-100 dark:bg-slate-800 dark:hover:bg-slate-700 text-slate-700 dark:text-slate-200 text-xs font-medium rounded border border-slate-300 dark:border-slate-700 transition"
          >
            <FileSpreadsheet className="w-3.5 h-3.5 text-emerald-600" />
            Export Excel
          </a>
          <button
            onClick={() => {
              setFormError('');
              setIsRegisterOpen(true);
            }}
            className="flex items-center gap-1.5 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 text-white text-xs font-semibold rounded shadow-xs transition cursor-pointer"
          >
            <Plus className="w-3.5 h-3.5" />
            Register Visitor
          </button>
        </div>
      </div>

      {feedbackMsg && (
        <div className="p-3 bg-emerald-50 dark:bg-emerald-950/80 border border-emerald-300 dark:border-emerald-800 rounded-none text-emerald-800 dark:text-emerald-300 text-xs flex items-center gap-2">
          <CheckCircle2 className="w-4 h-4 text-emerald-600 shrink-0" />
          <span>{feedbackMsg}</span>
        </div>
      )}

      {/* Filter Row */}
      <DataTable
        columns={columns}
        data={visitors}
        totalCount={totalCount}
        pageNumber={page}
        pageSize={12}
        onPageChange={setPage}
        isLoading={isLoading}
        searchTerm={search}
        onSearchChange={setSearch}
        onRefresh={loadData}
        filterComponent={
          <div className="flex items-center gap-2 flex-wrap">
            <select
              value={statusFilter}
              onChange={(e) => setStatusFilter(e.target.value)}
              className="bg-white border border-slate-300 rounded-none px-3 py-1.5 text-xs text-slate-800 focus:outline-none focus:border-purple-600 cursor-pointer"
            >
              <option value="">All Authorizations</option>
              <option value="Authorized">Authorized</option>
              <option value="Pending">Pending Approval</option>
              <option value="Rejected">Rejected</option>
              <option value="Expired">Expired</option>
            </select>

            <button
              onClick={() => {
                setOnlyCurrentlyInside(!onlyCurrentlyInside);
                setOnlyExpiringSoon(false);
              }}
              className={`text-xs font-bold transition cursor-pointer px-2 py-1 ${
                onlyCurrentlyInside
                  ? 'text-emerald-400 underline font-extrabold'
                  : 'text-slate-400 hover:text-slate-200'
              }`}
            >
              Currently Inside
            </button>

            <button
              onClick={() => {
                setOnlyExpiringSoon(!onlyExpiringSoon);
                setOnlyCurrentlyInside(false);
              }}
              className={`text-xs font-bold transition cursor-pointer px-2 py-1 ${
                onlyExpiringSoon
                  ? 'text-amber-400 underline font-extrabold'
                  : 'text-slate-400 hover:text-slate-200'
              }`}
            >
              Expiring Soon
            </button>
          </div>
        }
      />

      {/* Register Visitor Modal */}
      <Modal
        isOpen={isRegisterOpen}
        onClose={() => setIsRegisterOpen(false)}
        title="Register Visitor"
        maxWidth="max-w-5xl"
      >
        <form onSubmit={handleRegister} className="space-y-3.5">
          {formError && (
            <div className="p-2.5 bg-rose-950/80 border border-rose-800 rounded-none text-rose-300 text-xs">
              {formError}
            </div>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-bold text-slate-800 dark:text-slate-200 uppercase tracking-wider mb-1">
                Visitor Name *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. Amitabh Sen"
                value={formData.name}
                onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-sm text-slate-900 dark:text-white focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 dark:text-slate-200 uppercase tracking-wider mb-1">
                ID Type & No *
              </label>
              <div className="flex gap-2">
                <select
                  value={formData.idType}
                  onChange={(e) => setFormData({ ...formData, idType: e.target.value })}
                  className="w-28 bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-2 py-2 text-xs text-slate-900 dark:text-white focus:border-purple-600 focus:outline-none shrink-0"
                >
                  <option value="Aadhaar Card">Aadhaar</option>
                  <option value="PAN Card">PAN Card</option>
                  <option value="Voter ID">Voter ID</option>
                  <option value="Passport">Passport</option>
                  <option value="Defence ID">Defence ID</option>
                </select>
                <input
                  type="text"
                  required
                  placeholder="ID Number..."
                  value={formData.idNumber}
                  onChange={(e) => setFormData({ ...formData, idNumber: e.target.value })}
                  className="flex-1 bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-sm text-slate-900 dark:text-white font-mono focus:border-purple-600 focus:outline-none"
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 dark:text-slate-200 uppercase tracking-wider mb-1">
                Mobile No *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. 9810102030"
                value={formData.mobileNumber}
                onChange={(e) => setFormData({ ...formData, mobileNumber: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-sm text-slate-900 dark:text-white font-mono focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 dark:text-slate-200 uppercase tracking-wider mb-1">
                Purpose of Visit *
              </label>
              <input
                type="text"
                required
                value={formData.purpose}
                onChange={(e) => setFormData({ ...formData, purpose: e.target.value })}
                placeholder="e.g. Official Meeting, Supply"
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-sm text-slate-900 dark:text-white placeholder-slate-400 focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 dark:text-slate-200 uppercase tracking-wider mb-1">
                Host Unit / Dept *
              </label>
              <select
                required
                value={formData.hostDepartment}
                onChange={(e) => setFormData({ ...formData, hostDepartment: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-sm text-slate-900 dark:text-white focus:border-purple-600 focus:outline-none"
              >
                <option value="">-- Select Unit --</option>
                {departments.map((d) => (
                  <option key={d.id} value={d.unitName}>
                    {d.unitName} ({d.unitCode})
                  </option>
                ))}
              </select>
            </div>

            <div className="col-span-1 sm:col-span-2 border border-slate-200 p-3 bg-white">
              <label className="block text-xs font-bold text-slate-900 uppercase tracking-wider mb-1 flex items-center justify-between">
                <span>Meeting With (Host Officer / Registered User) *</span>
                <span className="text-[10px] text-emerald-600 dark:text-emerald-400 font-mono normal-case">⚡ Instant pass dispatch alert will be sent</span>
              </label>
              
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-2">
                <select
                  value={
                    systemUsers.some((u) => u.username === formData.meetingWithWhom || u.fullName === formData.meetingWithWhom)
                      ? formData.meetingWithWhom
                      : formData.meetingWithWhom
                      ? '__manual__'
                      : ''
                  }
                  onChange={(e) => {
                    const val = e.target.value;
                    if (val !== '__manual__') {
                      setFormData({ ...formData, meetingWithWhom: val });
                    }
                  }}
                  className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-xs text-slate-900 dark:text-white focus:border-purple-600 focus:outline-none"
                >
                  <option value="">-- Choose Registered Officer / User --</option>
                  {systemUsers.map((u) => (
                    <option key={u.id} value={u.username}>
                      {u.fullName} ({u.username} — {u.role})
                    </option>
                  ))}
                  <option value="__manual__">✍️ Other / Manual Host Name</option>
                </select>

                <input
                  type="text"
                  required
                  placeholder="Or enter officer name / designation..."
                  value={formData.meetingWithWhom}
                  onChange={(e) => setFormData({ ...formData, meetingWithWhom: e.target.value })}
                  className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-xs text-slate-900 dark:text-white placeholder-slate-400 focus:border-purple-600 focus:outline-none font-mono"
                />
              </div>

              {formData.meetingWithWhom && (
                <p className="text-[11px] text-slate-600 dark:text-slate-400 mt-1.5 flex items-center gap-1 font-mono">
                  <span>📨 Dispatch Target:</span>
                  <strong className="text-purple-700 dark:text-purple-300">
                    {systemUsers.find((u) => u.username === formData.meetingWithWhom || u.fullName === formData.meetingWithWhom)?.fullName || formData.meetingWithWhom}
                  </strong>
                  <span>will receive an instant security dispatch alert in their notification console.</span>
                </p>
              )}
            </div>

            {/* Direct Validity Dates */}
            <div>
              <label className="block text-xs font-bold text-slate-800 dark:text-slate-200 uppercase tracking-wider mb-1">
                Valid From (Date & Time) *
              </label>
              <input
                type="datetime-local"
                required
                value={formData.validFrom}
                onChange={(e) => setFormData({ ...formData, validFrom: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-xs text-slate-900 dark:text-white font-mono focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 dark:text-slate-200 uppercase tracking-wider mb-1">
                Valid Until (Date & Time) *
              </label>
              <input
                type="datetime-local"
                required
                value={formData.validUntil}
                onChange={(e) => setFormData({ ...formData, validUntil: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-xs text-slate-900 dark:text-white font-mono focus:border-purple-600 focus:outline-none"
              />
            </div>

            {/* Remarks - 1 col */}
            <div>
              <label className="block text-xs font-bold text-slate-800 dark:text-slate-200 uppercase tracking-wider mb-1">
                Security Remarks
              </label>
              <input
                type="text"
                placeholder="Optional security notes..."
                value={formData.remarks}
                onChange={(e) => setFormData({ ...formData, remarks: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-xs text-slate-900 dark:text-white placeholder-slate-400 focus:border-purple-600 focus:outline-none"
              />
            </div>
          </div>

          {/* Mivanta Bioface Face Registration */}
          <BiofaceEnrollment
            onFaceCaptured={(photo) => setEnrolledFacePhoto(photo)}
            targetPersonId={formData.idNumber}
            targetPersonName={formData.name}
            isVisitor={true}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-slate-200 dark:border-slate-800">
            <button
              type="button"
              onClick={() => setIsRegisterOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 text-xs font-semibold rounded-none transition cursor-pointer"
            >
              Cancel
            </button>
            <button
              type="submit"
              className="px-5 py-2 bg-emerald-600 hover:bg-emerald-500 text-white text-xs font-bold rounded-none shadow-md transition cursor-pointer"
            >
              Submit Clearance
            </button>
          </div>
        </form>
      </Modal>


      {/* Approve / Reject Modal */}
      <Modal
        isOpen={isApproveOpen}
        onClose={() => setIsApproveOpen(false)}
        title="Supervisor Security Clearance Decision"
        subtitle={`Visitor: ${selectedVisitor?.name} | Host: ${selectedVisitor?.meetingWithWhom}`}
      >
        <div className="space-y-4">
          <p className="text-xs text-slate-700">
            As Security Supervisor, review visitor purpose (<span className="text-purple-700 font-bold">{selectedVisitor?.purpose}</span>) and approve or deny base access.
          </p>

          <div>
            <label className="block text-xs font-bold text-slate-900 uppercase tracking-wider mb-1">
              Clearance Remarks / Security Comments
            </label>
            <textarea
              rows={3}
              placeholder="e.g. Clearance verified with host office. Entry authorized."
              value={approvalComments}
              onChange={(e) => setApprovalComments(e.target.value)}
              className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none p-3 text-sm text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-slate-200 dark:border-slate-800">
            <button
              onClick={() => handleApprove(false)}
              className="flex items-center gap-1.5 px-4 py-2 bg-rose-50 hover:bg-rose-100 dark:bg-rose-950/80 dark:hover:bg-rose-900 text-rose-700 dark:text-rose-300 border border-rose-300 dark:border-rose-800 text-xs font-bold rounded-none transition cursor-pointer"
            >
              <XCircle className="w-4 h-4" /> Reject Clearance
            </button>
            <button
              onClick={() => handleApprove(true)}
              className="flex items-center gap-1.5 px-5 py-2 bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-bold rounded-none shadow-md transition cursor-pointer uppercase"
            >
              <CheckCircle2 className="w-4 h-4" /> Approve & Authorize
            </button>
          </div>
        </div>
      </Modal>

      {/* Gate Check-In Modal */}
      <Modal
        isOpen={isCheckInOpen}
        onClose={() => setIsCheckInOpen(false)}
        title="Visitor Gate Check-In"
        subtitle={`Issuing physical access for ${selectedVisitor?.name}`}
      >
        <form onSubmit={handleCheckIn} className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 dark:bg-rose-950/80 border border-rose-300 dark:border-rose-800 rounded-none text-rose-800 dark:text-rose-300 text-xs">
              {formError}
            </div>
          )}

          <div className="space-y-3">
            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Gate Entry Point
              </label>
              <select
                value={checkInGateId}
                onChange={(e) => setCheckInGateId(e.target.value)}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-sm text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
              >
                {gates.map((g) => (
                  <option key={g.id} value={g.id}>
                    {g.gateName} ({g.gateNumber})
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Pass / Badge Number Issued
              </label>
              <input
                type="text"
                required
                value={checkInPassNumber}
                onChange={(e) => setCheckInPassNumber(e.target.value)}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-sm text-slate-900 dark:text-white font-mono focus:border-purple-500 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Visitor Vehicle Number (If accompanying vehicle)
              </label>
              <input
                type="text"
                placeholder="Optional vehicle plate..."
                value={checkInVehicleNumber}
                onChange={(e) => setCheckInVehicleNumber(e.target.value)}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-sm text-slate-900 dark:text-white font-mono uppercase focus:border-purple-500 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Entry Remarks
              </label>
              <input
                type="text"
                placeholder="e.g. Escort assigned by duty guard..."
                value={checkInRemarks}
                onChange={(e) => setCheckInRemarks(e.target.value)}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-sm text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
              />
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-slate-200">
            <button
              type="button"
              onClick={() => setIsCheckInOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 text-xs font-semibold rounded-none border border-slate-300 transition cursor-pointer"
            >
              Cancel
            </button>
            <button
              type="submit"
              className="px-5 py-2 bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-bold rounded-none shadow-md transition cursor-pointer uppercase"
            >
              Confirm Check-In
            </button>
          </div>
        </form>
      </Modal>

      {/* Gate Check-Out Modal */}
      <Modal
        isOpen={isCheckOutOpen}
        onClose={() => setIsCheckOutOpen(false)}
        title="Visitor Gate Check-Out"
        subtitle={`Closing visit session for ${selectedVisitor?.name}`}
      >
        <div className="space-y-4">
          <p className="text-xs text-slate-600 dark:text-slate-300">
            Confirm badge retrieval and close visitor visit entry. Visitor will be recorded as exited.
          </p>

          <div>
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
              Exit Remarks / Badge Return Confirmation
            </label>
            <input
              type="text"
              placeholder="e.g. Badge returned intact, escorted to exit gate..."
              value={checkOutRemarks}
              onChange={(e) => setCheckOutRemarks(e.target.value)}
              className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-none px-3 py-2 text-sm text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-slate-200">
            <button
              onClick={() => setIsCheckOutOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 text-xs font-semibold rounded-none border border-slate-300 transition cursor-pointer"
            >
              Cancel
            </button>
            <button
              onClick={handleExecuteCheckOut}
              className="px-5 py-2 bg-blue-600 hover:bg-blue-700 text-white text-xs font-bold rounded-none shadow-md transition cursor-pointer uppercase"
            >
              Confirm Gate Check-Out
            </button>
          </div>
        </div>
      </Modal>

      {/* Visit History Modal */}
      <Modal
        isOpen={isHistoryOpen}
        onClose={() => setIsHistoryOpen(false)}
        title={`Visit History Ledger: ${selectedVisitor?.name}`}
        subtitle={`Total Visits Record for ID: ${selectedVisitor?.idNumber}`}
        maxWidth="max-w-4xl"
      >
        <div className="space-y-4">
          <div className="max-h-96 overflow-y-auto border border-purple-500/20 dark:border-purple-900/40 rounded-none border-t-2 border-t-purple-600">
            <table className="w-full text-left text-xs">
              <thead className="bg-purple-50/40 dark:bg-purple-950/30 text-purple-950 dark:text-purple-200 sticky top-0 uppercase font-bold text-[11px] border-b border-purple-200 dark:border-purple-900/40">
                <tr>
                  <th className="p-2.5">Visit No.</th>
                  <th className="p-2.5">Pass No.</th>
                  <th className="p-2.5">Gate</th>
                  <th className="p-2.5">In Time</th>
                  <th className="p-2.5">Out Time</th>
                  <th className="p-2.5">Status</th>
                  <th className="p-2.5">Vehicle</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-purple-100/40 dark:divide-slate-800/60">
                {visitsHistory.length === 0 ? (
                  <tr>
                    <td colSpan={7} className="text-center py-8 text-slate-500">
                      No visits recorded yet for this visitor identity.
                    </td>
                  </tr>
                ) : (
                  visitsHistory.map((vv) => (
                    <tr key={vv.id} className="hover:bg-purple-50/40 dark:hover:bg-slate-800/40">
                      <td className="p-3 font-mono text-purple-700 dark:text-cyan-400 font-semibold">{vv.visitNumber}</td>
                      <td className="p-3 font-mono text-slate-900 dark:text-slate-200">{vv.passNumber}</td>
                      <td className="p-3 text-slate-700 dark:text-slate-300">{vv.gateName}</td>
                      <td className="p-3 font-mono text-emerald-700 dark:text-emerald-400">
                        {new Date(vv.inTime).toLocaleString()}
                      </td>
                      <td className="p-3 font-mono text-blue-700 dark:text-blue-400">
                        {vv.outTime ? new Date(vv.outTime).toLocaleString() : '—'}
                      </td>
                      <td className="p-3">
                        <StatusBadge status={vv.status} />
                      </td>
                      <td className="p-3 font-mono text-slate-600 dark:text-slate-400">{vv.vehicleNumber || '—'}</td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>

          <div className="flex justify-end">
            <button
              onClick={() => setIsHistoryOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 text-xs font-semibold rounded-none border border-slate-300 transition cursor-pointer"
            >
              Close Ledger
            </button>
          </div>
        </div>
      </Modal>

      {/* Visitor Dossier Modal */}
      <Modal
        isOpen={isDetailsOpen}
        onClose={() => setIsDetailsOpen(false)}
        title="Visitor Dossier & Clearance Profile"
        subtitle={`System ID: ${selectedVisitor?.id}`}
      >
        {selectedVisitor && (
          <div className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4 p-4 bg-white rounded-none border border-slate-200">
              <div>
                <span className="text-slate-500 font-mono block">Sr. Number:</span>
                <span className="text-base font-bold text-slate-900">{selectedVisitor.srNo}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Full Name:</span>
                <span className="text-base font-bold text-emerald-700">{selectedVisitor.name}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">ID Credentials:</span>
                <span className="text-slate-800 font-semibold font-mono">{selectedVisitor.idType}: {selectedVisitor.idNumber}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Mobile:</span>
                <span className="text-slate-800 font-mono">{selectedVisitor.mobileNumber}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Purpose:</span>
                <span className="text-slate-800">{selectedVisitor.purpose}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Host Officer:</span>
                <span className="text-slate-800 font-semibold">{selectedVisitor.meetingWithWhom}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Valid From:</span>
                <span className="text-slate-800 font-mono">{new Date(selectedVisitor.permissionValidFrom).toLocaleString()}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Valid Until:</span>
                <span className="text-slate-800 font-mono">{new Date(selectedVisitor.permissionValidUntil).toLocaleString()}</span>
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Authorization Decision:</span>
                <StatusBadge status={selectedVisitor.authorizationStatus} />
              </div>
              <div>
                <span className="text-slate-500 font-mono block">Current In/Out Status:</span>
                <span className={selectedVisitor.isCurrentlyInside ? 'text-emerald-700 font-bold' : 'text-slate-600'}>
                  {selectedVisitor.isCurrentlyInside ? 'CURRENTLY INSIDE BASE' : 'OUTSIDE BASE'}
                </span>
              </div>
            </div>

            {selectedVisitor.remarks && (
              <div className="p-3 bg-white rounded-none border border-slate-200 text-slate-800">
                <span className="font-bold text-slate-700 block">Security Notes:</span>
                <span>{selectedVisitor.remarks}</span>
              </div>
            )}

            <div className="flex justify-end pt-2">
              <button
                onClick={() => setIsDetailsOpen(false)}
                className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 text-xs font-semibold rounded-none border border-slate-300 transition cursor-pointer"
              >
                Close Dossier
              </button>
            </div>
          </div>
        )}
      </Modal>

      {/* ALL-IN-ONE EDIT VISITOR MODAL */}
      <Modal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title={`Edit Visitor: ${selectedVisitor?.name}`}
        maxWidth="max-w-4xl"
      >
        <form onSubmit={handleUpdate} className="space-y-3.5">
          {formError && (
            <div className="p-2.5 bg-rose-950/80 border border-rose-800 rounded-none text-rose-300 text-xs">
              {formError}
            </div>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Full Name *
              </label>
              <input
                type="text"
                required
                value={editData.name}
                onChange={(e) => setEditData({ ...editData, name: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                ID Type
              </label>
              <select
                value={editData.idType}
                onChange={(e) => setEditData({ ...editData, idType: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 focus:border-purple-600 focus:outline-none"
              >
                <option value="Aadhaar Card">Aadhaar Card</option>
                <option value="PAN Card">PAN Card</option>
                <option value="Voter ID">Voter ID</option>
                <option value="Driving License">Driving License</option>
                <option value="Defence Dependent Card">Defence Dependent Card</option>
                <option value="Govt Contractor Pass">Govt Contractor Pass</option>
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                ID Number *
              </label>
              <input
                type="text"
                required
                value={editData.idNumber}
                onChange={(e) => setEditData({ ...editData, idNumber: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-mono focus:border-purple-600 focus:outline-none uppercase"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Mobile Number *
              </label>
              <input
                type="text"
                required
                value={editData.mobileNumber}
                onChange={(e) => setEditData({ ...editData, mobileNumber: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 font-mono focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Purpose of Visit *
              </label>
              <input
                type="text"
                required
                value={editData.purpose}
                onChange={(e) => setEditData({ ...editData, purpose: e.target.value })}
                placeholder="e.g. Official Meeting, Supply"
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 placeholder-slate-400 focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Host Unit / Dept *
              </label>
              <select
                required
                value={editData.hostDepartment}
                onChange={(e) => setEditData({ ...editData, hostDepartment: e.target.value })}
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
                Meeting With (Host Officer / Personnel) *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. Major Vikram Malhotra, Adjutant"
                value={editData.meetingWithWhom}
                onChange={(e) => setEditData({ ...editData, meetingWithWhom: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none px-3 py-2 text-sm text-slate-900 placeholder-slate-400 focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Valid Until
              </label>
              <input
                type="datetime-local"
                value={editData.permissionValidUntil}
                onChange={(e) => setEditData({ ...editData, permissionValidUntil: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none p-2.5 text-sm text-slate-900 font-mono focus:border-purple-600 focus:outline-none"
              />
            </div>

            <div className="md:col-span-2">
              <label className="block text-xs font-bold text-slate-800 uppercase tracking-wider mb-1">
                Security Remarks
              </label>
              <input
                type="text"
                value={editData.remarks}
                onChange={(e) => setEditData({ ...editData, remarks: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none p-2.5 text-sm text-slate-900 focus:border-purple-600 focus:outline-none"
              />
            </div>
          </div>

          {selectedVisitor && (
            <div className="flex items-center gap-3 p-2.5 bg-white border border-slate-200 rounded-none text-xs flex-wrap">
              <span className="text-slate-700 font-bold">Pass Actions:</span>
              <button
                type="button"
                onClick={() => setIsDetailsOpen(true)}
                className="text-purple-700 hover:text-purple-900 font-bold hover:underline cursor-pointer flex items-center gap-1"
              >
                <Eye className="w-3.5 h-3.5" />
                <span>Full Details</span>
              </button>
              <button
                type="button"
                onClick={() => openHistory(selectedVisitor)}
                className="text-emerald-700 hover:text-emerald-900 font-bold hover:underline cursor-pointer flex items-center gap-1"
              >
                <History className="w-3.5 h-3.5" />
                <span>Visit Ledger</span>
              </button>
              {selectedVisitor.authorizationStatus === 'Pending' && (
                <button
                  type="button"
                  onClick={() => {
                    setApprovalComments('');
                    setIsApproveOpen(true);
                  }}
                  className="text-cyan-700 hover:text-cyan-900 font-bold hover:underline cursor-pointer flex items-center gap-1"
                >
                  <CheckCircle2 className="w-3.5 h-3.5" />
                  <span>Clearance Approval</span>
                </button>
              )}
              {selectedVisitor.authorizationStatus === 'Authorized' && !selectedVisitor.isCurrentlyInside && !selectedVisitor.isExpired && (
                <button
                  type="button"
                  onClick={() => {
                    setCheckInPassNumber(`PASS-${Math.floor(100 + Math.random() * 900)}`);
                    setCheckInVehicleNumber('');
                    setCheckInRemarks('');
                    setFormError('');
                    setIsCheckInOpen(true);
                  }}
                  className="text-emerald-700 hover:text-emerald-900 font-bold hover:underline cursor-pointer flex items-center gap-1"
                >
                  <LogIn className="w-3.5 h-3.5" />
                  <span>Gate Check-In</span>
                </button>
              )}
              {selectedVisitor.isCurrentlyInside && (
                <button
                  type="button"
                  onClick={() => openCheckOut(selectedVisitor)}
                  className="text-blue-700 hover:text-blue-900 font-bold hover:underline cursor-pointer flex items-center gap-1"
                >
                  <LogOut className="w-3.5 h-3.5" />
                  <span>Gate Check-Out</span>
                </button>
              )}
            </div>
          )}

          <div className="flex items-center justify-between pt-4 border-t border-slate-200">
            {selectedVisitor && (
              <div>
                {!isConfirmingDelete ? (
                  <button
                    type="button"
                    onClick={() => setIsConfirmingDelete(true)}
                    className="flex items-center gap-1.5 px-3 py-2 bg-rose-50 hover:bg-rose-600 text-rose-700 hover:text-white border border-rose-300 text-xs font-bold rounded-none transition cursor-pointer"
                  >
                    <Trash2 className="w-3.5 h-3.5" />
                    <span>Delete Visitor Pass</span>
                  </button>
                ) : (
                  <div className="flex items-center gap-2 bg-rose-50 p-1.5 border border-rose-300 rounded-none">
                    <span className="text-[11px] font-bold text-rose-800 pl-1">Confirm delete?</span>
                    <button
                      type="button"
                      onClick={() => handleDeleteVisitor(selectedVisitor.id)}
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
                className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none transition cursor-pointer shadow-xs"
              >
                Save Changes
              </button>
            </div>
          </div>
        </form>
      </Modal>
    </div>
  );
};
