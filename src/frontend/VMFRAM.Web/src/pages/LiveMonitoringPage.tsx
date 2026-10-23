import React, { useState, useEffect } from 'react';
import {
  Radio,
  Car,
  ScanFace,
  Unlock,
  Terminal,
} from 'lucide-react';
import { integrationApi, mastersApi } from '../services/api';
import { getSignalRConnection } from '../services/signalr';
import type { Gate, Device } from '../types';
import { getIstCurrentTimeString } from '../utils/dateUtils';

export const LiveMonitoringPage: React.FC = () => {
  const [gates, setGates] = useState<Gate[]>([]);
  const [selectedGateId, setSelectedGateId] = useState('');
  const [devices, setDevices] = useState<Device[]>([]);

  // Barrier Visual State
  const [barrierState, setBarrierState] = useState<'CLOSED' | 'OPENING' | 'OPENED' | 'CLOSING'>('CLOSED');
  const [isManualTriggering, setIsManualTriggering] = useState(false);
  const [overrideMessage, setOverrideMessage] = useState<string | null>(null);

  // Live incoming event streams
  const [lastAnprEvent, setLastAnprEvent] = useState<any>(null);
  const [lastFaceEvent, setLastFaceEvent] = useState<any>(null);

  // Live Terminal Logs
  const [terminalLogs, setTerminalLogs] = useState<string[]>([]);

  const addLog = (msg: string) => {
    const timestamp = getIstCurrentTimeString();
    setTerminalLogs((prev) => [`[${timestamp} IST] ${msg}`, ...prev.slice(0, 50)]);
  };

  useEffect(() => {
    mastersApi.getGates().then((res) => {
      if (res.success && res.data.length > 0) {
        setGates(res.data);
        setSelectedGateId(res.data[0].id);
      }
    });

    mastersApi.getDevices().then((res) => {
      if (res.success) {
        setDevices(res.data);
      }
    });

    addLog('SYSTEM ONLINE: Hardware telemetry stream active via SignalR.');

    const conn = getSignalRConnection();

    conn.on('AnprEventReceived', (data) => {
      setLastAnprEvent(data);
      addLog(`[ANPR] Plate [${data.vehicleNumber || 'UNKNOWN'}] [${data.direction || 'OUT'} Lane] Decision: ${data.decision} - Barrier Trigger: ${data.triggerBarrier ? 'OPEN PULSE SENT' : 'NO'}`);

      if (data.triggerBarrier) {
        setBarrierState('OPENING');
        setTimeout(() => setBarrierState('OPENED'), 600);
        setTimeout(() => {
          setBarrierState('CLOSING');
          setTimeout(() => setBarrierState('CLOSED'), 600);
        }, 4000);
      }
    });

    conn.on('FaceEventReceived', (data) => {
      setLastFaceEvent(data);
      addLog(`[FACE] Personnel [${data.armyNumber}] -> Decision: ${data.decision} (${data.employeeName || 'Unknown'})`);
    });

    conn.on('BarrierCommandExecuted', (data) => {
      addLog(`[BARRIER] Controller relay execution acknowledged -> ${data.outcomeMessage || 'Boom Barrier Triggered'}`);
      setBarrierState('OPENING');
      setTimeout(() => setBarrierState('OPENED'), 600);
      setTimeout(() => {
        setBarrierState('CLOSING');
        setTimeout(() => setBarrierState('CLOSED'), 600);
      }, 3500);
    });

    return () => {
      conn.off('AnprEventReceived');
      conn.off('FaceEventReceived');
      conn.off('BarrierCommandExecuted');
    };
  }, []);

  const gateDevices = devices.filter((d) => d.gateId === selectedGateId);
  const barrierController = gateDevices.find((d) => d.deviceType === 'BoomBarrierController')
    || devices.find((d) => d.deviceType === 'BoomBarrierController');
  const faceTerminal = gateDevices.find((d) => d.deviceType === 'FaceTerminal' || d.deviceType === 'FaceRecognitionTerminal')
    || devices.find((d) => d.deviceType === 'FaceTerminal');

  const handleManualOpenBarrier = async () => {
    setIsManualTriggering(true);
    setOverrideMessage(null);
    try {
      const relayIdx = barrierController?.relayChannel === 'Relay 2' ? 2 : 1;
      const res = await integrationApi.openBarrierViaController({
        vehicleNumber: 'MANUAL_OVERRIDE',
        controllerIp: barrierController?.ipAddress || '192.168.0.66',
        controllerPort: barrierController?.port || 2000,
        relayIndex: relayIdx,
        pulseDurationMs: barrierController?.pulseDurationMs || 1500,
        triggerSource: 'Security Console Manual Override',
      });

      if (res.success) {
        setOverrideMessage('Boom Barrier open pulse dispatched to controller successfully.');
        addLog(`[MANUAL OVERRIDE] Barrier pulse dispatched to controller [${barrierController?.ipAddress || '192.168.0.66'}] Relay ${relayIdx}`);
        setBarrierState('OPENING');
        setTimeout(() => setBarrierState('OPENED'), 600);
        setTimeout(() => {
          setBarrierState('CLOSING');
          setTimeout(() => setBarrierState('CLOSED'), 600);
        }, 4000);
      } else {
        setOverrideMessage(res.message || 'Failed to dispatch command to controller.');
      }
    } catch (err: any) {
      setOverrideMessage(err.message || 'Network error communicating with controller.');
      addLog(`[ERROR] Barrier manual override failed: ${err.message}`);
    } finally {
      setIsManualTriggering(false);
      setTimeout(() => setOverrideMessage(null), 5000);
    }
  };

  return (
    <div className="space-y-3">
      {/* Top Gate Status & Selector Bar */}
      <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3 rounded-md shadow-xs flex flex-wrap items-center justify-between gap-3">
        <div className="flex items-center gap-2.5">
          <Radio className="w-5 h-5 text-rose-500 animate-pulse flex-shrink-0" />
          <div>
            <div className="flex items-center gap-2">
              <h1 className="text-sm font-bold text-slate-900 dark:text-white leading-tight">
                Live Monitoring
              </h1>
              <span className="flex items-center gap-1 px-1.5 py-0.5 bg-emerald-50 dark:bg-emerald-950/60 text-emerald-700 dark:text-emerald-300 border border-emerald-200 dark:border-emerald-800 text-[10px] font-medium rounded">
                <span className="w-1.5 h-1.5 rounded-full bg-emerald-500"></span>
                Online
              </span>
            </div>
            <p className="text-xs text-slate-500 dark:text-slate-400">
              Real-time gate telemetry, camera feeds, and barrier status
            </p>
          </div>
        </div>

        {/* Gate Selection Dropdown */}
        <div className="flex items-center gap-2 bg-slate-50 dark:bg-slate-800/80 border border-slate-300 dark:border-slate-700 px-2.5 py-1 rounded shadow-xs">
          <label className="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider">Active Gate:</label>
          <select
            value={selectedGateId}
            onChange={(e) => setSelectedGateId(e.target.value)}
            className="bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 text-slate-900 dark:text-white text-xs font-bold px-2.5 py-0.5 rounded focus:border-purple-600 focus:outline-none"
          >
            {gates.map((g) => (
              <option key={g.id} value={g.id}>
                {g.gateNumber} — {g.gateName} ({g.gateType})
              </option>
            ))}
          </select>
        </div>
      </div>

      {/* Main 2-Column Live Feed Display */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-3">
        {/* Module 1: Vehicle ANPR & Boom Barrier Actuation */}
        <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3.5 rounded-md shadow-xs space-y-3">
          <div className="flex items-center justify-between border-b border-slate-200 dark:border-slate-800 pb-2.5">
            <div className="flex items-center gap-2">
              <Car className="w-4 h-4 text-purple-600 dark:text-purple-400" />
              <h3 className="text-xs font-bold text-slate-900 dark:text-white uppercase tracking-wider">
                Vehicle ANPR & Boom Barrier
              </h3>
            </div>
            <span className="text-xs font-mono font-bold text-emerald-700 dark:text-emerald-300 bg-emerald-50 dark:bg-emerald-950/60 border border-emerald-300 dark:border-emerald-800 px-2 py-0.5">
              ● LPR Online
            </span>
          </div>

          {/* Boom Barrier Live Position & Controller Info */}
          <div className="p-4 bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-800 space-y-3">
            <div className="flex items-center justify-between">
              <div>
                <span className="text-xs font-bold text-slate-800 dark:text-slate-200 block uppercase tracking-wider">
                  Boom Barrier Status:
                </span>
                <span className="text-xs text-slate-500 dark:text-slate-400 font-mono">
                  Target Controller: <strong className="text-slate-700 dark:text-slate-300">{barrierController?.ipAddress || '192.168.0.66'}</strong> ({barrierController?.relayChannel || 'Relay 1'})
                </span>
              </div>
              <span
                className={`font-mono font-black px-4 py-1.5 text-xs tracking-wider uppercase ${
                  barrierState === 'OPENED'
                    ? 'bg-emerald-100 text-emerald-800 border border-emerald-300 dark:bg-emerald-950 dark:text-emerald-300 animate-pulse'
                    : barrierState === 'OPENING' || barrierState === 'CLOSING'
                    ? 'bg-amber-100 text-amber-800 border border-amber-300 dark:bg-amber-950 dark:text-amber-300 animate-bounce'
                    : 'bg-slate-200 dark:bg-slate-700 text-slate-800 dark:text-slate-200 border border-slate-300 dark:border-slate-600'
                }`}
              >
                ● {barrierState}
              </span>
            </div>

            {/* Manual Emergency Barrier Open Button */}
            <button
              onClick={handleManualOpenBarrier}
              disabled={isManualTriggering}
              className="w-full py-2.5 px-4 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold shadow flex items-center justify-center gap-2 transition disabled:opacity-50 cursor-pointer"
            >
              <Unlock className={`w-4 h-4 ${isManualTriggering ? 'animate-spin' : ''}`} />
              {isManualTriggering ? 'Dispatching Pulse...' : 'Manual Emergency Boom Barrier Open (Pulse Relay)'}
            </button>

            {overrideMessage && (
              <p className="text-xs font-mono text-center text-purple-800 dark:text-purple-300 bg-purple-50 dark:bg-purple-950/60 p-2 border border-purple-200 dark:border-purple-800 font-bold">
                {overrideMessage}
              </p>
            )}
          </div>

          {/* Latest Live ANPR Recognition Card */}
          <div className="bg-slate-50 dark:bg-slate-800/40 border border-slate-200 dark:border-slate-800 p-4 space-y-2.5">
            <span className="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider block">
              Last Detected Vehicle:
            </span>
            {lastAnprEvent ? (
              <div className="space-y-2">
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-2.5">
                    <span className="text-xl font-black font-mono text-purple-600 dark:text-purple-400 tracking-wider">
                      {lastAnprEvent.vehicleNumber}
                    </span>
                    <span className="text-xs font-mono font-bold px-2 py-0.5 bg-slate-200 dark:bg-slate-700 text-slate-800 dark:text-slate-200">
                      {lastAnprEvent.direction || 'OUT'} LANE
                    </span>
                  </div>
                  <span
                    className={`text-xs font-bold px-2.5 py-0.5 ${
                      lastAnprEvent.decision === 'Authorized'
                        ? 'text-emerald-700 dark:text-emerald-300 bg-emerald-50 dark:bg-emerald-950/60 border border-emerald-300 dark:border-emerald-800'
                        : 'text-rose-700 dark:text-rose-300 bg-rose-50 dark:bg-rose-950/60 border border-rose-300 dark:border-rose-800'
                    }`}
                  >
                    ● {lastAnprEvent.decision}
                  </span>
                </div>
                <p className="text-xs text-slate-700 dark:text-slate-300 font-medium">{lastAnprEvent.reason}</p>
                {lastAnprEvent.ownerName && (
                  <div className="text-xs text-slate-600 dark:text-slate-400 pt-1.5 border-t border-slate-200 dark:border-slate-700">
                    Owner: <strong className="text-slate-900 dark:text-white">{lastAnprEvent.ownerName}</strong> ({lastAnprEvent.ownerOrganisation})
                  </div>
                )}
              </div>
            ) : (
              <div className="text-center py-6 text-slate-400 dark:text-slate-500 text-xs">
                <Car className="w-8 h-8 mx-auto mb-2 opacity-30 text-purple-600" />
                Awaiting camera plate capture from OUT or IN lanes...
              </div>
            )}
          </div>
        </div>

        {/* Module 2: Turnstile & Personnel Biometric Face Recognition */}
        <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3.5 rounded-md shadow-xs space-y-3">
          <div className="flex items-center justify-between border-b border-slate-200 dark:border-slate-800 pb-2.5">
            <div className="flex items-center gap-2">
              <ScanFace className="w-4 h-4 text-purple-600 dark:text-purple-400" />
              <h3 className="text-xs font-bold text-slate-900 dark:text-white uppercase tracking-wider">
                Turnstile Biometric Face Stream
              </h3>
            </div>
            <span className="text-[11px] font-mono font-bold text-purple-700 dark:text-purple-300 bg-purple-50 dark:bg-purple-950/60 px-2 py-0.5 border border-purple-200 dark:border-purple-800 rounded">
              ● Bioface Online
            </span>
          </div>

          {/* Biometric Terminal Telemetry */}
          <div className="p-3 bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-800 rounded flex items-center justify-between">
            <div>
              <h4 className="text-xs font-bold text-slate-900 dark:text-white">Mivanta Bioface-MSD50K</h4>
              <p className="text-[11px] text-slate-500 dark:text-slate-400 font-mono mt-0.5">
                IP: {faceTerminal?.ipAddress || '192.168.1.208'} • Port: {faceTerminal?.port || 7788}
              </p>
              <p className="text-[11px] text-emerald-700 dark:text-emerald-400 font-mono font-bold mt-0.5">
                ● Live Anti-Spoofing & Deduplication Active
              </p>
            </div>
            <div className="text-right">
              <span className="text-[11px] font-mono px-2 py-0.5 bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 text-slate-800 dark:text-slate-200 font-bold block mb-0.5 rounded">
                WebSocket Protocol
              </span>
              <span className="text-[11px] text-slate-500 dark:text-slate-400 font-mono">50,000 Capacity</span>
            </div>
          </div>

          {/* Latest Live Face Recognition Card */}
          <div className="bg-slate-50 dark:bg-slate-800/40 border border-slate-200 dark:border-slate-800 p-3 rounded space-y-2">
            <span className="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider block">
              Last Verified Personnel / Visitor:
            </span>
            {lastFaceEvent ? (
              <div className="space-y-1.5">
                <div className="flex items-center justify-between">
                  <div>
                    <span className="text-xs font-bold text-purple-600 dark:text-purple-400">
                      {lastFaceEvent.rank || ''} {lastFaceEvent.employeeName || 'Unknown Personnel'}
                    </span>
                    <span className="block text-[11px] font-mono text-slate-500 dark:text-slate-400">
                      Army / ID No: {lastFaceEvent.armyNumber}
                    </span>
                  </div>
                  <span
                    className={`px-2 py-0.5 text-xs font-bold ${
                      lastFaceEvent.decision === 'Authorized'
                        ? 'bg-emerald-50 dark:bg-emerald-950/60 text-emerald-700 dark:text-emerald-300 border border-emerald-300 dark:border-emerald-800'
                        : 'bg-rose-50 dark:bg-rose-950/60 text-rose-700 dark:text-rose-300 border border-rose-300 dark:border-rose-800'
                    }`}
                  >
                    ● {lastFaceEvent.decision}
                  </span>
                </div>
                <p className="text-xs text-slate-700 dark:text-slate-300 font-medium">{lastFaceEvent.reason}</p>
                <div className="text-[11px] text-emerald-700 dark:text-emerald-400 font-mono font-bold pt-1 border-t border-slate-200 dark:border-slate-700">
                  Turnstile pulse dispatched • Attendance / Visit recorded in SQL Server.
                </div>
              </div>
            ) : (
              <div className="text-center py-4 text-slate-400 dark:text-slate-500 text-xs">
                <ScanFace className="w-6 h-6 mx-auto mb-1.5 opacity-30 text-purple-600" />
                Awaiting personnel / visitor facial recognition at turnstile...
              </div>
            )}
          </div>
        </div>
      </div>

      {/* Terminal Live Telemetry Stream */}
      <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3 rounded-md shadow-xs">
        <div className="flex items-center justify-between mb-2 border-b border-slate-200 dark:border-slate-800 pb-1.5">
          <div className="flex items-center gap-2 text-xs font-bold text-purple-700 dark:text-purple-400 uppercase tracking-wider">
            <Terminal className="w-3.5 h-3.5 text-purple-600 dark:text-purple-400" />
            <span>Hardware Telemetry Stream (SignalR Hub)</span>
          </div>
          <button
            onClick={() => setTerminalLogs([])}
            className="text-xs text-slate-500 hover:text-purple-600 dark:text-slate-400 dark:hover:text-purple-400 font-semibold transition cursor-pointer"
          >
            Clear Log
          </button>
        </div>

        <div className="h-32 overflow-y-auto font-mono text-xs space-y-1 bg-slate-950 text-emerald-400 p-2.5 rounded border border-slate-800">
          {terminalLogs.length === 0 ? (
            <span className="text-slate-500">Awaiting hardware integration events...</span>
          ) : (
            terminalLogs.map((log, idx) => (
              <div key={idx} className="font-mono leading-relaxed">
                {log}
              </div>
            ))
          )}
        </div>
      </div>
    </div>
  );
};
