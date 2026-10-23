import React, { useState, useEffect } from 'react';
import { ScanFace, Plus, Play, Trash2, CheckCircle2, MapPin } from 'lucide-react';
import { mastersApi, integrationApi } from '../services/api';
import type { Device, Gate } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { StatusBadge } from '../components/common/StatusBadge';
import { Modal } from '../components/common/Modal';

export const FaceDeviceMasterPage: React.FC = () => {
  const [faceDevices, setFaceDevices] = useState<Device[]>([]);
  const [gates, setGates] = useState<Gate[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [editingId, setEditingId] = useState<string | null>(null);

  const [formData, setFormData] = useState({
    deviceName: '',
    deviceCode: '',
    ipAddress: '192.168.1.208',
    port: 7788,
    gateId: '',
    location: '',
    vendorModel: 'Mivanta Bioface-MSD50K',
    communicationProtocol: 'WebSocket Cloud Protocol',
    deviceType: 'FaceTerminal',
    direction: 'IN',
  });
  const [formError, setFormError] = useState('');
  const [feedbackMsg, setFeedbackMsg] = useState<string | null>(null);
  const [isConfirmingDelete, setIsConfirmingDelete] = useState(false);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const [devRes, gatesRes] = await Promise.all([
        mastersApi.getDevices(),
        mastersApi.getGates()
      ]);
      if (devRes.success) {
        // Filter specifically for Face Terminal devices
        const faces = devRes.data.filter((d) => d.deviceType === 'FaceTerminal');
        setFaceDevices(faces);
      }
      if (gatesRes.success) {
        setGates(gatesRes.data);
      }
    } catch (err) {
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const openAddModal = () => {
    setIsEditing(false);
    setEditingId(null);
    setFormError('');
    setIsConfirmingDelete(false);
    const defaultGate = gates.length > 0 ? gates[0] : null;
    setFormData({
      deviceName: defaultGate ? `${defaultGate.gateName} Face Scanner` : '',
      deviceCode: `FACE-${Date.now().toString().slice(-4)}`,
      ipAddress: '192.168.1.208',
      port: 7788,
      gateId: defaultGate ? defaultGate.id : '',
      location: defaultGate ? (defaultGate.location || defaultGate.gateName) : '',
      vendorModel: 'Mivanta Bioface-MSD50K',
      communicationProtocol: 'WebSocket Cloud Protocol',
      deviceType: 'FaceTerminal',
      direction: 'IN',
    });
    setIsModalOpen(true);
  };

  const openEditModal = (d: Device) => {
    setIsEditing(true);
    setEditingId(d.id);
    setFormError('');
    setIsConfirmingDelete(false);
    setFormData({
      deviceName: d.deviceName,
      deviceCode: d.deviceCode,
      ipAddress: d.ipAddress,
      port: d.port,
      gateId: d.gateId || '',
      location: d.location || '',
      vendorModel: d.vendorModel || 'Mivanta Bioface-MSD50K',
      communicationProtocol: d.communicationProtocol || 'WebSocket Cloud Protocol',
      deviceType: 'FaceTerminal',
      direction: d.direction || 'IN',
    });
    setIsModalOpen(true);
  };

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError('');
    try {
      if (isEditing && editingId) {
        const res = await mastersApi.updateDevice(editingId, formData);
        if (res.success) {
          setIsModalOpen(false);
          loadData();
          setFeedbackMsg('Face Machine updated successfully.');
          setTimeout(() => setFeedbackMsg(null), 3000);
        }
      } else {
        const res = await mastersApi.createDevice(formData);
        if (res.success) {
          setIsModalOpen(false);
          loadData();
          setFeedbackMsg('Face Machine registered successfully.');
          setTimeout(() => setFeedbackMsg(null), 3000);
        }
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Error saving device.');
    }
  };

  const handleDelete = async (id: string) => {
    setFormError('');
    try {
      const res = await mastersApi.deleteDevice(id);
      if (res.success) {
        setIsModalOpen(false);
        setIsConfirmingDelete(false);
        setEditingId(null);
        await loadData();
        setFeedbackMsg('Face Machine deleted successfully.');
        setTimeout(() => setFeedbackMsg(null), 3500);
      } else {
        setFormError(res.message || 'Failed to delete Face Machine.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || err.message || 'Failed to delete Face Machine.');
    }
  };

  const handleTestDoor = async (d: Device) => {
    try {
      await integrationApi.openBiofaceDoor();
      setFeedbackMsg(`Test pulse / Door open command sent to ${d.deviceName} (OK)`);
      setTimeout(() => setFeedbackMsg(null), 3000);
    } catch {
      setFeedbackMsg('Test pulse failed. Device offline or unreachable.');
      setTimeout(() => setFeedbackMsg(null), 3000);
    }
  };

  const columns: Column<Device>[] = [
    {
      header: 'Device Name & Code',
      render: (d) => (
        <div>
          <span className="font-bold text-slate-900 dark:text-white text-xs block">{d.deviceName}</span>
          <span className="text-[11px] font-mono font-bold text-purple-600 dark:text-purple-400">{d.deviceCode}</span>
        </div>
      ),
    },
    {
      header: 'Mapped Gate & Location',
      render: (d) => (
        <div>
          <div className="flex items-center gap-1.5 text-slate-900 dark:text-slate-200 text-xs font-semibold">
            <MapPin className="w-3.5 h-3.5 text-purple-600 dark:text-purple-400 shrink-0" />
            <span>{d.gateName || 'Main Gate 1'}</span>
          </div>
          <span className="text-[11px] text-slate-500 dark:text-slate-400 block pl-5 font-medium">
            {d.location || 'Perimeter Entrance'}
          </span>
        </div>
      ),
    },
    {
      header: 'IP Address : Port',
      render: (d) => (
        <div>
          <span className="font-mono text-xs text-slate-900 dark:text-slate-100 font-bold block">
            {d.ipAddress}:{d.port}
          </span>
          <span className="text-[11px] text-slate-400 font-mono">
            {d.communicationProtocol || 'WebSocket'}
          </span>
        </div>
      ),
    },
    {
      header: 'Make / Model',
      render: (d) => (
        <span className="text-xs text-slate-700 dark:text-slate-300 font-medium">
          {d.vendorModel || 'Mivanta Bioface-MSD50K'}
        </span>
      ),
    },
    {
      header: 'Status',
      render: (d) => <StatusBadge status={d.onlineStatus} />,
    },
    {
      header: 'Action',
      className: 'text-right',
      render: (d) => (
        <div className="flex items-center justify-end">
          <button
            onClick={() => openEditModal(d)}
            className="font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 hover:underline transition cursor-pointer"
            title="Edit Face Machine"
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
          <ScanFace className="w-5 h-5 text-purple-600 dark:text-purple-400 flex-shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white leading-tight">Face Devices</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">Biometric facial recognition terminals and controllers</p>
          </div>
        </div>

        <button
          onClick={openAddModal}
          className="flex items-center gap-1.5 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 text-white text-xs font-medium rounded shadow-xs transition cursor-pointer"
        >
          <Plus className="w-3.5 h-3.5" />
          Add Face Machine
        </button>
      </div>

      {feedbackMsg && (
        <div className="p-3 bg-emerald-50 dark:bg-emerald-950/80 border border-emerald-300 dark:border-emerald-800 rounded-none text-emerald-800 dark:text-emerald-300 text-xs flex items-center gap-2">
          <CheckCircle2 className="w-4 h-4 text-emerald-600 shrink-0" />
          <span>{feedbackMsg}</span>
        </div>
      )}

      {/* Face Devices Table */}
      <DataTable
        columns={columns}
        data={faceDevices}
        isLoading={isLoading}
        onRefresh={loadData}
        emptyMessage="No Face Recognition machines registered. Click 'Add Face Machine' to add one."
      />

      {/* Simple Add / Edit Modal */}
      <Modal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        title={isEditing ? 'Edit Face Machine' : 'Add New Face Machine'}
        size="md"
      >
        <form onSubmit={handleSave} className="space-y-4 text-xs">
          {formError && (
            <div className="p-2.5 bg-rose-50 border border-rose-200 text-rose-700 rounded-none">
              {formError}
            </div>
          )}

          <div>
            <label className="block font-semibold text-slate-700 dark:text-slate-300 mb-1">
              Select Gate / Location (From Gate Master) *
            </label>
            <select
              required
              value={formData.gateId}
              onChange={(e) => {
                const selectedGate = gates.find((g) => g.id === e.target.value);
                setFormData({
                  ...formData,
                  gateId: e.target.value,
                  location: selectedGate ? (selectedGate.location || selectedGate.gateName) : '',
                  deviceName: formData.deviceName || (selectedGate ? `${selectedGate.gateName} Face Machine` : '')
                });
              }}
              className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-800 rounded-none p-2 text-xs text-slate-900 dark:text-slate-100 font-semibold focus:outline-none focus:border-purple-500"
            >
              <option value="">-- Choose Gate from Gate Master --</option>
              {gates.map((g) => (
                <option key={g.id} value={g.id}>
                  {g.gateNumber} — {g.gateName} ({g.location || 'Base Entry'})
                </option>
              ))}
            </select>
            {formData.location && (
              <span className="text-[11px] text-purple-600 dark:text-purple-400 font-medium block mt-1">
                Mapped Location: {formData.location}
              </span>
            )}
          </div>

          <div>
            <label className="block font-semibold text-slate-700 dark:text-slate-300 mb-1">
              Machine Designation / Name *
            </label>
            <input
              type="text"
              required
              placeholder="e.g. Main Gate Face Terminal"
              value={formData.deviceName}
              onChange={(e) => setFormData({ ...formData, deviceName: e.target.value })}
              className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-800 rounded-none p-2 text-xs text-slate-900 dark:text-slate-100 focus:outline-none focus:border-purple-500"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block font-semibold text-slate-700 dark:text-slate-300 mb-1">
                IP Address *
              </label>
              <input
                type="text"
                required
                placeholder="192.168.1.105"
                value={formData.ipAddress}
                onChange={(e) => setFormData({ ...formData, ipAddress: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-800 rounded-none p-2 font-mono font-bold text-slate-900 dark:text-slate-100 focus:outline-none focus:border-purple-500"
              />
            </div>

            <div>
              <label className="block font-semibold text-slate-700 dark:text-slate-300 mb-1">
                Port *
              </label>
              <input
                type="number"
                required
                placeholder="7788"
                value={formData.port}
                onChange={(e) => setFormData({ ...formData, port: parseInt(e.target.value) || 7788 })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-800 rounded-none p-2 font-mono font-bold text-slate-900 dark:text-slate-100 focus:outline-none focus:border-purple-500"
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block font-semibold text-slate-700 dark:text-slate-300 mb-1">
                Device Code
              </label>
              <input
                type="text"
                placeholder="e.g. FACE-01"
                value={formData.deviceCode}
                onChange={(e) => setFormData({ ...formData, deviceCode: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-800 rounded-none p-2 font-mono uppercase text-slate-900 dark:text-slate-100 focus:outline-none focus:border-purple-500"
              />
            </div>

            <div>
              <label className="block font-semibold text-slate-700 dark:text-slate-300 mb-1">
                Make / Model
              </label>
              <input
                type="text"
                placeholder="Mivanta Bioface-MSD50K"
                value={formData.vendorModel}
                onChange={(e) => setFormData({ ...formData, vendorModel: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-800 rounded-none p-2 text-slate-900 dark:text-slate-100 focus:outline-none focus:border-purple-500"
              />
            </div>
          </div>

          {isEditing && editingId && (
            <div className="flex items-center gap-3 p-2.5 bg-white border border-slate-200 rounded-none text-xs">
              <span className="text-slate-600 font-semibold">Terminal Operations:</span>
              <button
                type="button"
                onClick={() => {
                  const device = faceDevices.find((d) => d.id === editingId);
                  if (device) handleTestDoor(device);
                }}
                className="text-purple-700 hover:underline font-bold cursor-pointer flex items-center gap-1"
              >
                <Play className="w-3.5 h-3.5 fill-purple-700" />
                <span>Test Door Pulse</span>
              </button>
            </div>
          )}

          <div className="flex items-center justify-between pt-3 border-t border-slate-200">
            <div>
              {isEditing && editingId && (
                !isConfirmingDelete ? (
                  <button
                    type="button"
                    onClick={() => setIsConfirmingDelete(true)}
                    className="flex items-center gap-1.5 px-3 py-2 bg-rose-50 hover:bg-rose-600 text-rose-700 hover:text-white border border-rose-300 text-xs font-bold rounded-none transition cursor-pointer"
                  >
                    <Trash2 className="w-3.5 h-3.5" />
                    <span>Delete Face Machine</span>
                  </button>
                ) : (
                  <div className="flex items-center gap-2 bg-rose-50 p-1.5 border border-rose-300 rounded-none">
                    <span className="text-[11px] font-bold text-rose-800 pl-1">Confirm delete?</span>
                    <button
                      type="button"
                      onClick={() => handleDelete(editingId)}
                      className="px-2.5 py-1 bg-red-600 hover:bg-red-700 text-white text-xs font-bold rounded shadow-xs transition cursor-pointer"
                      style={{ backgroundColor: '#dc2626', color: '#ffffff' }}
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
                )
              )}
            </div>
            <div className="flex items-center gap-2 ml-auto">
              <button
                type="button"
                onClick={() => setIsModalOpen(false)}
                className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 rounded-none text-xs font-semibold transition cursor-pointer"
              >
                Cancel
              </button>
              <button
                type="submit"
                className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white rounded-none text-xs font-bold shadow-sm transition"
              >
                {isEditing ? 'Update Face Machine' : 'Save Face Machine'}
              </button>
            </div>
          </div>
        </form>
      </Modal>
    </div>
  );
};
