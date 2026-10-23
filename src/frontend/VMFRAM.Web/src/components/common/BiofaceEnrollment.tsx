import React, { useState, useRef, useEffect } from 'react';
import { Camera, Upload, CheckCircle2, ScanFace, Radio, X } from 'lucide-react';
import { integrationApi } from '../../services/api';
import { getSignalRConnection } from '../../services/signalr';

interface BiofaceEnrollmentProps {
  onFaceCaptured: (photoBase64: string, terminalId?: string) => void;
  initialPhoto?: string | null;
  targetPersonId?: string;
  targetPersonName?: string;
  isVisitor?: boolean;
}

export const BiofaceEnrollment: React.FC<BiofaceEnrollmentProps> = ({
  onFaceCaptured,
  initialPhoto,
  targetPersonId,
  targetPersonName,
  isVisitor = false,
}) => {
  const [photoPreview, setPhotoPreview] = useState<string | null>(initialPhoto || null);
  const [isCameraActive, setIsCameraActive] = useState(false);
  const [cameraError, setCameraError] = useState<string | null>(null);
  const selectedTerminal = 'AYTK27153689';
  const [syncStatus, setSyncStatus] = useState<'idle' | 'scanning_machine' | 'enrolled_on_machine' | 'captured'>('idle');
  const [isTriggering, setIsTriggering] = useState(false);

  const videoRef = useRef<HTMLVideoElement | null>(null);
  const streamRef = useRef<MediaStream | null>(null);
  const fileInputRef = useRef<HTMLInputElement | null>(null);

  useEffect(() => {
    if (initialPhoto) {
      setPhotoPreview(initialPhoto);
      setSyncStatus('captured');
    }
  }, [initialPhoto]);

  useEffect(() => {
    // Listen for live machine enrollment events over SignalR
    const conn = getSignalRConnection();
    const handleUserEnrolled = (data: any) => {
      if (data?.photoBase64) {
        setPhotoPreview(data.photoBase64);
        setSyncStatus('enrolled_on_machine');
        onFaceCaptured(data.photoBase64, data.terminalSn || selectedTerminal);
      }
    };

    conn.on('TerminalUserEnrolled', handleUserEnrolled);

    return () => {
      conn.off('TerminalUserEnrolled', handleUserEnrolled);
      stopCamera();
    };
  }, [onFaceCaptured]);

  const handleTriggerMachineCamera = async () => {
    setIsTriggering(true);
    setCameraError(null);
    setSyncStatus('scanning_machine');

    try {
      const numericId = targetPersonId
        ? (Math.abs(targetPersonId.split('').reduce((acc, char) => ((acc << 5) - acc) + char.charCodeAt(0), 0)) % 9999 + 1)
        : Math.floor(Math.random() * 9000 + 1000);

      const displayName = targetPersonName || (isVisitor ? 'Visitor' : 'Employee');

      const res = await integrationApi.triggerBiofaceEnroll({
        enrollId: numericId,
        name: displayName,
        terminalSn: selectedTerminal,
        personId: targetPersonId,
        personType: isVisitor ? 'Visitor' : 'Employee',
      });

      if (res.success) {
        setSyncStatus('enrolled_on_machine');
        const photo = res.data?.photoBase64 || photoPreview;
        if (photo) {
          setPhotoPreview(photo);
          onFaceCaptured(photo, selectedTerminal);
        } else {
          onFaceCaptured(numericId.toString(), selectedTerminal);
        }
      } else {
        setCameraError(res.message || 'Face machine trigger failed.');
        setSyncStatus('idle');
      }
    } catch (err: any) {
      console.error(err);
      setCameraError(err.response?.data?.message || err.message || 'Terminal connection error');
      setSyncStatus('idle');
    } finally {
      setIsTriggering(false);
    }
  };

  const startCamera = async () => {
    setCameraError(null);
    try {
      const stream = await navigator.mediaDevices.getUserMedia({
        video: { width: { ideal: 400 }, height: { ideal: 400 }, facingMode: 'user' },
      });
      streamRef.current = stream;
      if (videoRef.current) {
        videoRef.current.srcObject = stream;
        videoRef.current.play();
      }
      setIsCameraActive(true);
    } catch (err: any) {
      setCameraError(err?.message || 'Webcam not accessible');
      setIsCameraActive(false);
    }
  };

  const stopCamera = () => {
    if (streamRef.current) {
      streamRef.current.getTracks().forEach((track) => track.stop());
      streamRef.current = null;
    }
    setIsCameraActive(false);
  };

  const captureWebcamPhoto = () => {
    if (!videoRef.current) return;
    const canvas = document.createElement('canvas');
    canvas.width = 300;
    canvas.height = 300;
    const ctx = canvas.getContext('2d');
    if (ctx) {
      ctx.drawImage(videoRef.current, 0, 0, 300, 300);
      const dataUrl = canvas.toDataURL('image/jpeg', 0.85);
      setPhotoPreview(dataUrl);
      setSyncStatus('captured');
      onFaceCaptured(dataUrl, selectedTerminal);
      stopCamera();
    }
  };

  const handleFileUpload = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;
    const reader = new FileReader();
    reader.onload = () => {
      const result = reader.result as string;
      setPhotoPreview(result);
      setSyncStatus('captured');
      onFaceCaptured(result, selectedTerminal);
    };
    reader.readAsDataURL(file);
  };

  const clearPhoto = () => {
    setPhotoPreview(null);
    setSyncStatus('idle');
    onFaceCaptured('', selectedTerminal);
    if (fileInputRef.current) fileInputRef.current.value = '';
  };

  return (
    <div className="bg-white border border-slate-200 rounded-none p-3 space-y-2.5 shadow-sm">
      {/* Top Header Row */}
      <div className="flex flex-wrap items-center justify-between gap-3">
        {/* Device & Status */}
        <div className="flex items-center gap-3">
          <div className="w-8 h-8 rounded-none bg-purple-50 border border-purple-200 flex items-center justify-center shrink-0">
            <ScanFace className="w-4 h-4 text-purple-700" />
          </div>
          <div>
            <div className="flex items-center gap-2">
              <span className="text-xs font-bold text-slate-900 uppercase tracking-wider">
                Face Biometrics
              </span>
              <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded-none text-[10px] font-bold bg-emerald-50 text-emerald-700 border border-emerald-200">
                <span className="w-1.5 h-1.5 rounded-full bg-emerald-600 animate-pulse"></span>
                Machine Online
              </span>
            </div>
            <span className="text-[11px] text-slate-600 font-mono">
              Terminal: {selectedTerminal}
            </span>
          </div>
        </div>

        {/* Action Buttons */}
        <div className="flex items-center gap-2 flex-wrap ml-auto">
          {syncStatus === 'scanning_machine' || isTriggering ? (
            <div className="flex items-center gap-2 px-3 py-1.5 bg-purple-50 border border-purple-300 rounded-none text-purple-700 text-xs font-bold animate-pulse">
              <Radio className="w-3.5 h-3.5 animate-spin text-purple-700" />
              <span>Scanning on Machine...</span>
            </div>
          ) : (
            <button
              type="button"
              onClick={handleTriggerMachineCamera}
              disabled={isTriggering}
              className="px-3.5 py-1.5 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-none shadow transition flex items-center gap-2 disabled:opacity-60 cursor-pointer"
            >
              <Radio className="w-3.5 h-3.5 animate-pulse text-white" />
              <span>Scan on Machine</span>
            </button>
          )}

          {/* Secondary Photo Upload */}
          <button
            type="button"
            onClick={() => fileInputRef.current?.click()}
            className="px-2.5 py-1.5 bg-white hover:bg-purple-50 text-slate-800 border border-slate-300 rounded-none text-xs font-bold transition flex items-center gap-1.5 cursor-pointer"
            title="Upload Photo"
          >
            <Upload className="w-3.5 h-3.5" />
            <span>Upload</span>
          </button>
          <input
            ref={fileInputRef}
            type="file"
            accept="image/jpeg,image/png,image/webp"
            onChange={handleFileUpload}
            className="hidden"
          />

          {/* Secondary Webcam */}
          {!isCameraActive ? (
            <button
              type="button"
              onClick={startCamera}
              className="px-2.5 py-1.5 bg-white hover:bg-purple-50 text-slate-800 border border-slate-300 rounded-none text-xs font-bold transition flex items-center gap-1.5 cursor-pointer"
              title="Laptop Webcam"
            >
              <Camera className="w-3.5 h-3.5" />
              <span>Webcam</span>
            </button>
          ) : (
            <div className="flex items-center gap-1">
              <button
                type="button"
                onClick={captureWebcamPhoto}
                className="px-2.5 py-1 bg-emerald-600 hover:bg-emerald-700 text-white rounded-none text-xs font-bold cursor-pointer"
              >
                Capture
              </button>
              <button
                type="button"
                onClick={stopCamera}
                className="px-2 py-1 bg-white hover:bg-slate-50 text-slate-800 border border-slate-300 rounded-none text-xs cursor-pointer"
              >
                Cancel
              </button>
            </div>
          )}
        </div>
      </div>

      {/* Verified Photo Preview Card (User can verify: right person register hua hai) */}
      {photoPreview && (
        <div className="flex items-center gap-3 p-2.5 bg-emerald-50/50 border border-emerald-300 rounded-none shadow-sm">
          {/* Photo Frame with Biometric Reticle Corners */}
          <div className="relative w-16 h-16 shrink-0 bg-white border-2 border-emerald-600 overflow-hidden rounded-none shadow">
            <img
              src={photoPreview}
              alt="Registered Person Face"
              className="w-full h-full object-cover"
            />
            <div className="absolute top-0 left-0 w-2 h-2 border-t-2 border-l-2 border-emerald-600" />
            <div className="absolute top-0 right-0 w-2 h-2 border-t-2 border-r-2 border-emerald-600" />
            <div className="absolute bottom-0 left-0 w-2 h-2 border-b-2 border-l-2 border-emerald-600" />
            <div className="absolute bottom-0 right-0 w-2 h-2 border-b-2 border-r-2 border-emerald-600" />
          </div>

          {/* Verification Details */}
          <div className="flex-1 min-w-0">
            <div className="flex items-center gap-1.5">
              <CheckCircle2 className="w-3.5 h-3.5 text-emerald-600 shrink-0" />
              <span className="text-[11px] font-bold text-emerald-700 uppercase tracking-wider">
                Face Registered & Verified
              </span>
            </div>
            <div className="text-xs font-bold text-slate-900 truncate mt-0.5">
              {targetPersonName || 'Registered Person'} {targetPersonId ? `• ${targetPersonId}` : ''}
            </div>
            <div className="text-[10px] text-slate-600 font-mono mt-0.5">
              Machine: {selectedTerminal} • Biometric ID Synced
            </div>
          </div>

          {/* Action Buttons */}
          <div className="flex items-center gap-1.5 shrink-0">
            <button
              type="button"
              onClick={handleTriggerMachineCamera}
              disabled={isTriggering}
              className="px-2.5 py-1 bg-white hover:bg-slate-50 text-slate-800 border border-slate-300 text-[11px] font-bold rounded-none cursor-pointer transition"
              title="Scan Face Again on Terminal"
            >
              Re-Scan
            </button>
            <button
              type="button"
              onClick={clearPhoto}
              className="p-1 text-slate-500 hover:text-rose-600 cursor-pointer transition"
              title="Remove Enrolled Face"
            >
              <X className="w-4 h-4" />
            </button>
          </div>
        </div>
      )}

      {/* Webcam Live Stream if active */}
      {isCameraActive && (
        <div className="mt-2.5 pt-2 border-t border-slate-200 flex items-center justify-center">
          <div className="w-28 h-28 rounded-none overflow-hidden border border-purple-500 relative">
            <video ref={videoRef} autoPlay playsInline muted className="w-full h-full object-cover" />
          </div>
        </div>
      )}

      {cameraError && (
        <p className="text-[11px] text-rose-600 mt-1 font-mono font-bold">{cameraError}</p>
      )}
    </div>
  );
};
