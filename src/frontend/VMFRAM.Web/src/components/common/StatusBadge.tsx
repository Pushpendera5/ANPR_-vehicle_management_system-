import React from 'react';

interface StatusBadgeProps {
  status: string;
  className?: string;
}

export const StatusBadge: React.FC<StatusBadgeProps> = ({ status, className = '' }) => {
  const norm = (status || '').toLowerCase();

  let badgeStyle = 'bg-slate-100 text-slate-700 border-slate-300';

  if (['active', 'authorized', 'approved', 'inside', 'present', 'online', 'synced', 'executed', 'opened'].includes(norm)) {
    badgeStyle = 'bg-emerald-50 text-emerald-800 border-emerald-300 dark:bg-emerald-950/60 dark:text-emerald-300 dark:border-emerald-700';
  } else if (['inactive', 'unauthorized', 'rejected', 'denied', 'offline', 'failed', 'closed'].includes(norm)) {
    badgeStyle = 'bg-rose-50 text-rose-800 border-rose-300 dark:bg-rose-950/60 dark:text-rose-300 dark:border-rose-700';
  } else if (['pending', 'late', 'warning', 'degraded', 'syncpending'].includes(norm)) {
    badgeStyle = 'bg-amber-50 text-amber-800 border-amber-300 dark:bg-amber-950/60 dark:text-amber-300 dark:border-amber-700';
  } else if (['expired', 'overstayed', 'missingout'].includes(norm)) {
    badgeStyle = 'bg-red-50 text-red-800 border-red-300 animate-pulse dark:bg-red-950/60 dark:text-red-300 dark:border-red-700';
  } else if (['completed'].includes(norm)) {
    badgeStyle = 'bg-blue-50 text-blue-800 border-blue-300 dark:bg-blue-950/60 dark:text-blue-300 dark:border-blue-700';
  }

  return (
    <span
      className={`inline-flex items-center gap-1.5 text-[11px] font-bold px-2 py-0.5 rounded border ${badgeStyle} ${className}`}
    >
      <span className="w-1.5 h-1.5 rounded-full bg-current shrink-0"></span>
      {status}
    </span>
  );
};

