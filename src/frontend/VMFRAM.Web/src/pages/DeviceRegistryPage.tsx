import React, { useState, useEffect } from 'react';
import { Plus, Play, Trash2, CheckCircle2, GitFork, Camera, Zap, ArrowRight } from 'lucide-react';
import { mastersApi, integrationApi } from '../services/api';
import type { Lane, Gate } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { StatusBadge } from '../components/common/StatusBadge';
import { Modal } from '../components/common/Modal';

export const DeviceRegistryPage: React.FC = () => {
  const [lanes, setLanes] = useState<Lane[]>([]);
  const [gates, setGates] = useState<Gate[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [directionFilter, setDirectionFilter] = useState<string>('ALL');

  // Modal State
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [editingId, setEditingId] = useState<string | null>(null);

  // Simple Add/Edit Lane Form State
  const [formData, setFormData] = useState({
    location: 'Main Gate',
    laneName: 'Lane 1',
    direction: 'IN',
    gateId: '',
    cameraIp: '192.168.1.101',
    cameraPort: 8000,
    cameraUsername: 'admin',
    cameraPassword: '',
    controllerIp: '192.168.1.110',
    controllerPort: 2000,
    relayChannel: 'Relay 1',
    pulseDurationMs: 1500,
  });

  const [formError, setFormError] = useState('');
  const [feedbackMsg, setFeedbackMsg] = useState<string | null>(null);
  const [isConfirmingDelete, setIsConfirmingDelete] = useState(false);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const [laneRes, gateRes] = await Promise.all([
        mastersApi.getLanes(),
        mastersApi.getGates(),
      ]);
      if (laneRes.success) {
        setLanes(laneRes.data);
      }
      if (gateRes.success) {
        setGates(gateRes.data);
      }
    } catch (err) {
      console.error('Failed to load lane data:', err);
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
    const nextLaneNum = lanes.length + 1;
    setFormData({
      location: gates.length > 0 ? gates[0].gateName : 'Main Gate',
      laneName: `Lane ${nextLaneNum}`,
      direction: 'IN',
      gateId: gates.length > 0 ? gates[0].id : '',
      cameraIp: `192.168.1.${100 + nextLaneNum}`,
      cameraPort: 8000,
      cameraUsername: 'admin',
      cameraPassword: '',
      controllerIp: '192.168.1.110',
      controllerPort: 2000,
      relayChannel: `Relay ${nextLaneNum <= 4 ? nextLaneNum : 1}`,
      pulseDurationMs: 1500,
    });
    setIsModalOpen(true);
  };

  const openEditModal = (lane: Lane) => {
    setIsEditing(true);
    setEditingId(lane.id);
    setFormError('');
    setIsConfirmingDelete(false);
    setFormData({
      location: lane.location || '',
      laneName: lane.laneName || '',
      direction: lane.direction || 'IN',
      gateId: lane.gateId || '',
      cameraIp: lane.cameraIp || '192.168.1.101',
      cameraPort: lane.cameraPort || 8000,
      cameraUsername: lane.cameraUsername || 'admin',
      cameraPassword: lane.cameraPassword || '',
      controllerIp: lane.controllerIp || '192.168.1.110',
      controllerPort: lane.controllerPort || 2000,
      relayChannel: lane.relayChannel || 'Relay 1',
      pulseDurationMs: lane.pulseDurationMs || 1500,
    });
    setIsModalOpen(true);
  };

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError('');
    if (!formData.laneName.trim()) {
      setFormError('Please enter a lane name (e.g. Lane 1).');
      return;
    }
    if (!formData.location.trim()) {
      setFormError('Please enter a location (e.g. Main Gate).');
      return;
    }
    if (!formData.cameraIp.trim()) {
      setFormError('Please enter Camera IP address.');
      return;
    }
    if (!formData.controllerIp.trim()) {
      setFormError('Please enter Controller IP address.');
      return;
    }

    try {
      if (isEditing && editingId) {
        const res = await mastersApi.updateLane(editingId, formData);
        if (res.success) {
          setIsModalOpen(false);
          loadData();
          setFeedbackMsg(`Lane "${formData.laneName}" updated successfully.`);
          setTimeout(() => setFeedbackMsg(null), 3000);
        }
      } else {
        const res = await mastersApi.createLane(formData);
        if (res.success) {
          setIsModalOpen(false);
          loadData();
          setFeedbackMsg(`Lane "${formData.laneName}" merged & created successfully.`);
          setTimeout(() => setFeedbackMsg(null), 3000);
        }
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Error saving lane configuration.');
    }
  };

  const handleDelete = async (id: string) => {
    setFormError('');
    try {
      const res = await mastersApi.deleteLane(id);
      if (res.success) {
        setIsModalOpen(false);
        setIsConfirmingDelete(false);
        setEditingId(null);
        await loadData();
        setFeedbackMsg('Lane deleted successfully.');
        setTimeout(() => setFeedbackMsg(null), 3500);
      } else {
        setFormError(res.message || 'Failed to delete lane.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || err.message || 'Failed to delete lane.');
    }
  };

  // Trigger Boom Barrier pulse directly to this merged controller IP/port
  const handleTestPulse = async (lane: Lane) => {
    try {
      await integrationApi.openBarrierViaController({
        vehicleNumber: 'TEST-RELAY',
        controllerIp: lane.controllerIp,
        controllerPort: lane.controllerPort,
        relayIndex: parseInt(lane.relayChannel.replace(/\D/g, '')) || 1,
        pulseDurationMs: lane.pulseDurationMs,
        triggerSource: `Manual Test on ${lane.laneName} (${lane.controllerIp})`,
      });
      setFeedbackMsg(`Barrier trigger pulse sent to ${lane.controllerIp}:${lane.controllerPort} (${lane.relayChannel}) - SUCCESS`);
      setTimeout(() => setFeedbackMsg(null), 3500);
    } catch {
      setFeedbackMsg(`Failed to trigger barrier controller on ${lane.controllerIp}`);
      setTimeout(() => setFeedbackMsg(null), 3500);
    }
  };

  const filteredLanes = lanes.filter((l) => {
    if (directionFilter === 'ALL') return true;
    return l.direction.toUpperCase() === directionFilter.toUpperCase();
  });


  const columns: Column<Lane>[] = [
    {
      header: 'Lane & Location',
      render: (l) => (
        <div>
          <div className="flex items-center gap-1.5">
            <span className="font-bold text-slate-900 dark:text-white text-xs">{l.laneName}</span>
            <span
              className={`font-mono text-[11px] font-bold ${
                l.direction === 'IN'
                  ? 'text-emerald-700 dark:text-emerald-400'
                  : 'text-purple-700 dark:text-purple-400'
              }`}
            >
              ({l.direction})
            </span>
          </div>
          <span className="text-[11px] text-slate-500 dark:text-slate-400 mt-0.5 block font-medium">{l.location}</span>
        </div>
      ),
    },
    {
      header: 'ANPR Camera',
      render: (l) => (
        <div>
          <div className="flex items-center gap-1.5 font-mono text-xs font-bold text-purple-700 dark:text-purple-400">
            <Camera className="w-3.5 h-3.5 text-purple-600" />
            <span>{l.cameraIp}:{l.cameraPort}</span>
          </div>
          <span className="text-[11px] text-slate-500 dark:text-slate-400 font-mono">
            User: {l.cameraUsername || 'admin'}
          </span>
        </div>
      ),
    },
    {
      header: 'Barrier Controller',
      render: (l) => (
        <div>
          <div className="flex items-center gap-1.5 font-mono text-xs font-bold text-emerald-700 dark:text-emerald-400">
            <Zap className="w-3.5 h-3.5 text-emerald-600" />
            <span>{l.controllerIp}:{l.controllerPort}</span>
          </div>
          <span className="text-[11px] text-slate-500 dark:text-slate-400 font-medium">
            {l.relayChannel} ({l.pulseDurationMs}ms pulse)
          </span>
        </div>
      ),
    },
    {
      header: 'Trigger Flow',
      render: (l) => (
        <div className="text-xs text-slate-700 dark:text-slate-300 flex items-center gap-1.5 font-mono font-bold">
          <span className="text-purple-700 dark:text-purple-400">Cam {l.cameraIp.split('.').slice(-2).join('.')}</span>
          <ArrowRight className="w-3 h-3 text-slate-500" />
          <span className="text-emerald-700 dark:text-emerald-400">Ctrl {l.controllerIp.split('.').slice(-2).join('.')}</span>
        </div>
      ),
    },
    {
      header: 'Status',
      render: (l) => <StatusBadge status={l.onlineStatus || 'Online'} />,
    },
    {
      header: 'Action',
      className: 'text-right',
      render: (l) => (
        <div className="flex items-center justify-end">
          <button
            onClick={() => openEditModal(l)}
            title="Edit Lane"
            className="font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 hover:underline transition cursor-pointer"
          >
            Edit
          </button>
        </div>
      ),
    },
  ];

  return (
    <div className="space-y-3">
      {/* Feedback banner */}
      {feedbackMsg && (
        <div className="bg-purple-50 dark:bg-purple-950/80 border border-purple-200 dark:border-purple-800 text-purple-800 dark:text-purple-300 px-3 py-2 rounded-md flex items-center gap-2 text-xs font-semibold shadow-xs">
          <CheckCircle2 className="w-4 h-4 text-purple-600 shrink-0" />
          <span>{feedbackMsg}</span>
        </div>
      )}

      {/* Main Header */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded-md p-3 shadow-xs">
        <div>
          <div className="flex items-center gap-2.5">
            <GitFork className="w-5 h-5 text-purple-600 dark:text-purple-400 flex-shrink-0" />
            <div>
              <h1 className="text-sm font-bold text-slate-900 dark:text-white leading-tight">
                Devices & Lanes
              </h1>
              <p className="text-xs text-slate-500 dark:text-slate-400">
                Gate hardware, barrier controllers, and ANPR camera lanes
              </p>
            </div>
          </div>
        </div>

        <div className="flex items-center gap-2">
          {/* Direction filters */}
          <div className="flex items-center p-0.5 bg-slate-100 dark:bg-slate-800 rounded border border-slate-200 dark:border-slate-700">
            {['ALL', 'IN', 'OUT'].map((dir) => (
              <button
                key={dir}
                onClick={() => setDirectionFilter(dir)}
                className={`px-2.5 py-1 text-xs font-bold transition cursor-pointer rounded ${
                  directionFilter === dir
                    ? 'bg-purple-600 text-white shadow-xs'
                    : 'text-slate-700 dark:text-slate-300 hover:text-purple-600'
                }`}
              >
                {dir}
              </button>
            ))}
          </div>

          <button
            onClick={openAddModal}
            className="flex items-center gap-1.5 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 text-white font-semibold rounded text-xs transition shadow-xs cursor-pointer"
          >
            <Plus className="w-3.5 h-3.5" />
            <span>Add Lane</span>
          </button>
        </div>
      </div>

      {/* DataTable */}
      <DataTable
        columns={columns}
        data={filteredLanes}
        isLoading={isLoading}
        emptyMessage="No lanes configured. Click '+ Add Lane' to configure a merged Camera & Barrier Lane."
      />

      {/* Simple Add/Edit Lane Modal */}
      <Modal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        title={isEditing ? 'Edit Lane Hardware' : 'Add New Lane (Merged Camera + Controller)'}
        size="lg"
      >
        <form onSubmit={handleSave} className="space-y-4 text-xs">
          {formError && (
            <div className="p-2.5 bg-rose-50 border border-rose-200 text-rose-700 font-semibold rounded-none">
              {formError}
            </div>
          )}

          {/* Section 1: Lane Information */}
          <div className="p-3 bg-white border border-slate-200 space-y-3">
            <h3 className="font-bold uppercase tracking-wider text-[11px] text-purple-700">
              1. Lane & Location Details
            </h3>

            <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
              <div>
                <label className="block font-bold text-slate-800 mb-1">
                  Gate / Location (Gate Master) *
                </label>
                <select
                  value={formData.gateId}
                  onChange={(e) => {
                    const selectedGate = gates.find((g) => g.id === e.target.value);
                    setFormData({
                      ...formData,
                      gateId: e.target.value,
                      location: selectedGate ? (selectedGate.location || selectedGate.gateName) : '',
                    });
                  }}
                  className="w-full bg-white border border-slate-300 rounded-none p-2 text-slate-900 font-bold focus:outline-none focus:border-purple-600"
                  required
                >
                  <option value="">-- Select Gate Master --</option>
                  {gates.map((g) => (
                    <option key={g.id} value={g.id}>
                      {g.gateNumber} — {g.gateName} ({g.location || 'Perimeter'})
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <label className="block font-bold text-slate-800 mb-1">
                  Lane Name *
                </label>
                <input
                  type="text"
                  placeholder="e.g. Lane 1, Lane 2"
                  value={formData.laneName}
                  onChange={(e) => setFormData({ ...formData, laneName: e.target.value })}
                  className="w-full bg-white border border-slate-300 rounded-none p-2 text-slate-900 font-bold focus:outline-none focus:border-purple-600"
                  required
                />
              </div>

              <div>
                <label className="block font-bold text-slate-800 mb-1">
                  Direction *
                </label>
                <div className="grid grid-cols-2 gap-1 bg-white p-1 border border-slate-300">
                  <button
                    type="button"
                    onClick={() => setFormData({ ...formData, direction: 'IN' })}
                    className={`py-1 text-center font-bold text-xs transition ${
                      formData.direction === 'IN'
                        ? 'bg-purple-600 text-white'
                        : 'text-slate-600 hover:text-slate-900 hover:bg-slate-50'
                    }`}
                  >
                    IN (Entry)
                  </button>
                  <button
                    type="button"
                    onClick={() => setFormData({ ...formData, direction: 'OUT' })}
                    className={`py-1 text-center font-bold text-xs transition ${
                      formData.direction === 'OUT'
                        ? 'bg-purple-600 text-white'
                        : 'text-slate-600 hover:text-slate-900 hover:bg-slate-50'
                    }`}
                  >
                    OUT (Exit)
                  </button>
                </div>
              </div>
            </div>
          </div>

          {/* Section 2: Camera Configuration */}
          <div className="p-3 bg-purple-50/50 border border-purple-200 space-y-3">
            <div className="flex items-center gap-2 text-[11px] font-bold text-purple-700 uppercase tracking-wider">
              <Camera className="w-4 h-4 text-purple-700" />
              <span>2. ANPR Camera Configuration</span>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-4 gap-3">
              <div className="sm:col-span-2">
                <label className="block font-bold text-slate-800 mb-1">
                  Camera IP Address *
                </label>
                <input
                  type="text"
                  placeholder="192.168.1.101"
                  value={formData.cameraIp}
                  onChange={(e) => setFormData({ ...formData, cameraIp: e.target.value })}
                  className="w-full bg-white border border-slate-300 rounded-none p-2 font-mono font-bold text-purple-700 focus:outline-none focus:border-purple-600"
                  required
                />
              </div>

              <div>
                <label className="block font-bold text-slate-800 mb-1">
                  Camera Port *
                </label>
                <input
                  type="number"
                  placeholder="8000"
                  value={formData.cameraPort}
                  onChange={(e) => setFormData({ ...formData, cameraPort: parseInt(e.target.value) || 0 })}
                  className="w-full bg-white border border-slate-300 rounded-none p-2 font-mono font-bold text-slate-900 focus:outline-none focus:border-purple-600"
                  required
                />
              </div>

              <div>
                <label className="block font-bold text-slate-800 mb-1">
                  Camera User ID
                </label>
                <input
                  type="text"
                  placeholder="admin"
                  value={formData.cameraUsername}
                  onChange={(e) => setFormData({ ...formData, cameraUsername: e.target.value })}
                  className="w-full bg-white border border-slate-300 rounded-none p-2 font-mono font-bold text-slate-900 focus:outline-none focus:border-purple-600"
                />
              </div>
            </div>

            <div>
              <label className="block font-bold text-slate-800 mb-1">
                Camera Password
              </label>
              <input
                type="password"
                placeholder="Camera Password"
                value={formData.cameraPassword}
                onChange={(e) => setFormData({ ...formData, cameraPassword: e.target.value })}
                className="w-full bg-white border border-slate-300 rounded-none p-2 font-mono text-slate-900 focus:outline-none focus:border-purple-600"
              />
            </div>
          </div>

          {/* Section 3: Controller Configuration */}
          <div className="p-3 bg-emerald-50/50 border border-emerald-200 space-y-3">
            <div className="flex items-center gap-2 text-[11px] font-bold text-emerald-700 uppercase tracking-wider">
              <Zap className="w-4 h-4 text-emerald-700" />
              <span>3. Merged Boom Barrier Controller</span>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-4 gap-3">
              <div className="sm:col-span-2">
                <label className="block font-bold text-slate-800 mb-1">
                  Controller IP Address *
                </label>
                <input
                  type="text"
                  placeholder="192.168.1.110"
                  value={formData.controllerIp}
                  onChange={(e) => setFormData({ ...formData, controllerIp: e.target.value })}
                  className="w-full bg-white border border-slate-300 rounded-none p-2 font-mono font-bold text-emerald-700 focus:outline-none focus:border-emerald-600"
                  required
                />
              </div>

              <div>
                <label className="block font-bold text-slate-800 mb-1">
                  Controller Port *
                </label>
                <input
                  type="number"
                  placeholder="2000"
                  value={formData.controllerPort}
                  onChange={(e) => setFormData({ ...formData, controllerPort: parseInt(e.target.value) || 0 })}
                  className="w-full bg-white border border-slate-300 rounded-none p-2 font-mono font-bold text-slate-900 focus:outline-none focus:border-emerald-600"
                  required
                />
              </div>

              <div>
                <label className="block font-bold text-slate-800 mb-1">
                  Relay Channel
                </label>
                <select
                  value={formData.relayChannel}
                  onChange={(e) => setFormData({ ...formData, relayChannel: e.target.value })}
                  className="w-full bg-white border border-slate-300 rounded-none p-2 font-bold text-slate-900 focus:outline-none focus:border-emerald-600"
                >
                  <option value="Relay 1">Relay 1</option>
                  <option value="Relay 2">Relay 2</option>
                  <option value="Relay 3">Relay 3</option>
                  <option value="Relay 4">Relay 4</option>
                </select>
              </div>
            </div>

            <div className="p-2 bg-white border border-slate-200 text-[11px] text-slate-700 font-mono">
              <span className="text-purple-700 font-bold">Merge Logic:</span> When Camera ({formData.cameraIp}) reads an authorized plate, the system fires barrier relay pulse to Controller ({formData.controllerIp}:{formData.controllerPort} - {formData.relayChannel}).
            </div>
          </div>

          {isEditing && editingId && (
            <div className="flex items-center gap-3 p-2.5 bg-white border border-slate-200 text-xs">
              <span className="text-slate-600 font-semibold">Live Testing:</span>
              <button
                type="button"
                onClick={() => {
                  const lane = lanes.find((x) => x.id === editingId);
                  if (lane) handleTestPulse(lane);
                }}
                className="text-purple-700 hover:text-purple-800 font-bold hover:underline cursor-pointer flex items-center gap-1"
              >
                <Play className="w-3.5 h-3.5 fill-purple-700" />
                <span>Test Barrier Pulse</span>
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
                    className="px-3 py-2 bg-rose-50 hover:bg-rose-600 border border-rose-300 text-rose-700 hover:text-white rounded-none text-xs font-bold transition flex items-center gap-1.5 cursor-pointer"
                  >
                    <Trash2 className="w-3.5 h-3.5" />
                    <span>Delete Lane</span>
                  </button>
                ) : (
                  <div className="flex items-center gap-2 bg-rose-50 p-1.5 border border-rose-300 rounded-none">
                    <span className="text-[11px] font-bold text-rose-800 pl-1">Confirm delete?</span>
                    <button
                      type="button"
                      onClick={() => handleDelete(editingId)}
                      className="px-2.5 py-1 bg-rose-600 hover:bg-rose-700 text-white text-xs font-bold rounded-none transition cursor-pointer"
                    >
                      Yes, Delete
                    </button>
                    <button
                      type="button"
                      onClick={() => setIsConfirmingDelete(false)}
                      className="px-2 py-1 bg-white hover:bg-slate-50 border border-slate-300 text-slate-700 text-xs font-medium rounded-none transition cursor-pointer"
                    >
                      Cancel
                    </button>
                  </div>
                )
              )}
            </div>
            <div className="flex items-center gap-2">
              <button
                type="button"
                onClick={() => setIsModalOpen(false)}
                className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 border border-slate-300 rounded-none text-xs font-semibold transition cursor-pointer"
              >
                Cancel
              </button>
              <button
                type="submit"
                className="px-5 py-2 bg-purple-600 hover:bg-purple-500 text-white rounded-none text-xs font-bold tracking-wider uppercase transition shadow-md shadow-purple-950"
              >
                {isEditing ? 'Update Lane' : 'Save & Merge Lane'}
              </button>
            </div>
          </div>
        </form>
      </Modal>
    </div>
  );
};
