import React, { useState, useEffect } from 'react';
import { History } from 'lucide-react';
import { auditApi } from '../services/api';
import type { AuditLog } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { formatIstDateTime } from '../utils/dateUtils';

export const AuditLogsPage: React.FC = () => {
  const [logs, setLogs] = useState<AuditLog[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [actionFilter, setActionFilter] = useState('');
  const [entityFilter, setEntityFilter] = useState('');
  const [isLoading, setIsLoading] = useState(true);

  const loadLogs = async () => {
    setIsLoading(true);
    try {
      const res = await auditApi.getLogs({
        action: actionFilter,
        entityName: entityFilter,
        page,
        pageSize: 20,
      });
      if (res.success) {
        setLogs(res.data.items);
        setTotalCount(res.data.totalCount);
      }
    } catch (err) {
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadLogs();
  }, [page, actionFilter, entityFilter]);

  const columns: Column<AuditLog>[] = [
    {
      header: 'Timestamp (IST)',
      render: (a) => (
        <span className="font-mono text-xs text-slate-700 dark:text-slate-300 font-medium">
          {formatIstDateTime(a.timestamp)}
        </span>
      ),
    },
    {
      header: 'Operator',
      accessor: 'userName',
      className: 'font-bold text-purple-600 dark:text-purple-400 font-mono text-xs',
    },
    {
      header: 'Action',
      render: (a) => (
        <span className="text-xs font-mono font-bold text-purple-600 dark:text-purple-400">
          {a.action}
        </span>
      ),
    },
    {
      header: 'Entity & Target',
      render: (a) => (
        <div>
          <span className="font-bold text-slate-900 dark:text-white block text-xs">{a.entityName}</span>
          <span className="text-[11px] font-mono text-slate-500">
            {a.entityId ? (a.entityId.length > 12 ? `${a.entityId.slice(0, 12)}...` : a.entityId) : '—'}
          </span>
        </div>
      ),
    },
    {
      header: 'Audit Reason',
      render: (a) => (
        <span className="text-xs text-slate-700 dark:text-slate-300 italic font-medium">
          {a.reason || '—'}
        </span>
      ),
    },
    {
      header: 'Change Details',
      render: (a) => (
        <div className="max-w-xs truncate text-[11px] font-mono text-slate-500 dark:text-slate-400" title={`Old: ${a.oldValues}\nNew: ${a.newValues}`}>
          {a.newValues || a.oldValues || '—'}
        </div>
      ),
    },
  ];

  return (
    <div className="space-y-3">
      {/* Header */}
      <div className="flex flex-wrap items-center justify-between gap-3 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3 rounded-md shadow-xs">
        <div className="flex items-center gap-2.5">
          <History className="w-5 h-5 text-purple-600 dark:text-purple-400 flex-shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white">Audit Logs</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">Security activity, user actions, and audit trail records</p>
          </div>
        </div>
      </div>

      <DataTable
        columns={columns}
        data={logs}
        totalCount={totalCount}
        pageNumber={page}
        pageSize={20}
        onPageChange={setPage}
        isLoading={isLoading}
        onRefresh={loadLogs}
        filterComponent={
          <div className="flex items-center gap-3">
            <input
              type="text"
              placeholder="Filter Action (e.g. UPDATE)..."
              value={actionFilter}
              onChange={(e) => setActionFilter(e.target.value)}
              className="bg-white border border-slate-300 rounded-none px-3 py-1.5 text-xs text-slate-900 placeholder-slate-400 font-bold focus:outline-none focus:border-purple-600"
            />
            <select
              value={entityFilter}
              onChange={(e) => setEntityFilter(e.target.value)}
              className="bg-white border border-slate-300 rounded-none px-3 py-1.5 text-xs text-slate-900 font-bold focus:outline-none focus:border-purple-600"
            >
              <option value="">All Entities</option>
              <option value="Vehicle">Vehicle</option>
              <option value="Visitor">Visitor</option>
              <option value="Employee">Employee</option>
              <option value="AttendanceSession">AttendanceSession</option>
              <option value="VehicleMovement">VehicleMovement</option>
            </select>
          </div>
        }
      />
    </div>
  );
};
