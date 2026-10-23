import React from 'react';

interface StatusBadgeProps {
  status: string;
  className?: string;
}

export const StatusBadge: React.FC<StatusBadgeProps> = ({ status, className = '' }) => {
  const norm = (status || '').toLowerCase();

  let dotColor = 'bg-slate-400';
  let textColor = 'text-slate-600 dark:text-slate-400';

  if (['active', 'authorized', 'approved', 'inside', 'present', 'online', 'synced', 'executed', 'opened'].includes(norm)) {
    dotColor = 'bg-emerald-500';
    textColor = 'text-emerald-700 dark:text-emerald-400';
  } else if (['inactive', 'unauthorized', 'rejected', 'denied', 'offline', 'failed', 'closed'].includes(norm)) {
    dotColor = 'bg-rose-500';
    textColor = 'text-rose-700 dark:text-rose-400';
  } else if (['pending', 'late', 'warning', 'degraded', 'syncpending'].includes(norm)) {
    dotColor = 'bg-amber-500';
    textColor = 'text-amber-700 dark:text-amber-400';
  } else if (['expired', 'overstayed', 'missingout'].includes(norm)) {
    dotColor = 'bg-red-500 animate-pulse';
    textColor = 'text-red-700 dark:text-red-400';
  } else if (['completed'].includes(norm)) {
    dotColor = 'bg-blue-500';
    textColor = 'text-blue-700 dark:text-blue-400';
  }

  return (
    <span className={`inline-flex items-center gap-1.5 text-xs font-semibold ${textColor} ${className}`}>
      <span className={`w-1.5 h-1.5 rounded-full ${dotColor} shrink-0`}></span>
      <span>{status}</span>
    </span>
  );
};
