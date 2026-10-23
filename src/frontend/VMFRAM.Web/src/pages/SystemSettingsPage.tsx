import React, { useState, useEffect } from 'react';
import { Sliders, Save, Check, RefreshCw, AlertTriangle } from 'lucide-react';
import { mastersApi } from '../services/api';
import type { SystemSetting } from '../types';

export const SystemSettingsPage: React.FC = () => {
  const [settings, setSettings] = useState<SystemSetting[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [editingValues, setEditingValues] = useState<{ [key: string]: string }>({});
  const [savingKey, setSavingKey] = useState<string | null>(null);
  const [savedSuccessKey, setSavedSuccessKey] = useState<string | null>(null);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const res = await mastersApi.getSettings();
      if (res.success && res.data) {
        setSettings(res.data);
        const map: { [key: string]: string } = {};
        res.data.forEach((s) => {
          map[s.settingKey] = s.settingValue;
        });
        setEditingValues(map);
      }
    } catch (err: any) {
      console.error(err);
      setErrorMsg('Failed to load system settings');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const handleSave = async (key: string) => {
    setSavingKey(key);
    setErrorMsg(null);
    try {
      const value = editingValues[key] || '';
      const res = await mastersApi.updateSetting(key, value);
      if (res.success) {
        setSavedSuccessKey(key);
        setTimeout(() => setSavedSuccessKey(null), 3000);
      } else {
        setErrorMsg(res.message || 'Failed to update setting');
      }
    } catch (err: any) {
      console.error(err);
      setErrorMsg('Network error saving setting');
    } finally {
      setSavingKey(null);
    }
  };

  const grouped = settings.reduce((acc, curr) => {
    const groupName = curr.group || 'General Settings';
    if (!acc[groupName]) acc[groupName] = [];
    acc[groupName].push(curr);
    return acc;
  }, {} as Record<string, SystemSetting[]>);

  return (
    <div className="space-y-4">
      {/* Header */}
      <div className="flex flex-wrap items-center justify-between gap-3 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3.5 rounded shadow-xs">
        <div className="flex items-center gap-2.5">
          <Sliders className="w-5 h-5 text-purple-600 flex-shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white">Settings</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">
              Manage system configuration, barrier timings, and operational thresholds
            </p>
          </div>
        </div>

        <button
          onClick={loadData}
          disabled={isLoading}
          className="flex items-center gap-1.5 px-3 py-1.5 bg-slate-50 hover:bg-slate-100 dark:bg-slate-800 dark:hover:bg-slate-700 text-slate-700 dark:text-slate-200 text-xs font-medium rounded border border-slate-300 dark:border-slate-700 shadow-xs transition cursor-pointer"
        >
          <RefreshCw className={`w-3.5 h-3.5 ${isLoading ? 'animate-spin' : ''}`} />
          Reload
        </button>
      </div>

      {errorMsg && (
        <div className="p-2.5 bg-rose-50 border border-rose-200 rounded text-rose-700 text-xs flex items-center gap-2">
          <AlertTriangle className="w-4 h-4 text-rose-600 shrink-0" />
          <span>{errorMsg}</span>
        </div>
      )}

      {/* Settings Grid */}
      {isLoading ? (
        <div className="flex items-center justify-center py-16 text-slate-500 text-xs">
          <RefreshCw className="w-4 h-4 animate-spin mr-2 text-purple-600" /> Loading configuration parameters...
        </div>
      ) : (
        <div className="space-y-4">
          {Object.entries(grouped).map(([groupName, groupItems]) => (
            <div key={groupName} className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded p-4 shadow-xs space-y-3">
              <h3 className="text-xs font-semibold text-slate-700 dark:text-slate-300 uppercase tracking-wider flex items-center gap-2 border-b border-slate-100 dark:border-slate-800 pb-2">
                <span className="w-1.5 h-1.5 rounded-full bg-purple-600"></span>
                {groupName}
              </h3>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
                {groupItems.map((s) => (
                  <div
                    key={s.id}
                    className="p-3.5 bg-white dark:bg-slate-800/80 border border-slate-200 dark:border-slate-700/80 rounded-md flex flex-col justify-between hover:border-purple-400 dark:hover:border-purple-500 transition shadow-2xs"
                  >
                    <div>
                      <div className="flex items-center justify-between gap-2 mb-1.5">
                        <span className="font-mono text-xs font-bold text-purple-700 dark:text-purple-300">{s.settingKey}</span>
                        {savedSuccessKey === s.settingKey && (
                          <span className="flex items-center gap-1 text-[11px] font-bold text-emerald-600 dark:text-emerald-400">
                            <Check className="w-3 h-3" /> Saved
                          </span>
                        )}
                      </div>
                      <p className="text-xs text-slate-600 dark:text-slate-300 mb-2.5 leading-relaxed">{s.description}</p>
                    </div>

                    <div className="flex items-center gap-2 pt-2.5 border-t border-slate-100 dark:border-slate-700/60">
                      <input
                        type="text"
                        value={editingValues[s.settingKey] ?? s.settingValue}
                        onChange={(e) =>
                          setEditingValues({ ...editingValues, [s.settingKey]: e.target.value })
                        }
                        className="flex-1 bg-slate-50 dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded px-2.5 py-1.5 text-xs text-slate-900 dark:text-slate-100 font-mono focus:bg-white focus:border-purple-600 focus:outline-none transition"
                      />
                      <button
                        onClick={() => handleSave(s.settingKey)}
                        disabled={savingKey === s.settingKey}
                        className="flex items-center gap-1 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 disabled:opacity-50 text-white rounded text-xs font-bold shadow-xs transition shrink-0 cursor-pointer"
                      >
                        {savingKey === s.settingKey ? (
                          <RefreshCw className="w-3.5 h-3.5 animate-spin" />
                        ) : (
                          <Save className="w-3.5 h-3.5" />
                        )}
                        Save
                      </button>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};
