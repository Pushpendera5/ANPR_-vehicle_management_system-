import React, { useState, useMemo } from 'react';
import {
  ChevronLeft,
  ChevronRight,
  ChevronsLeft,
  ChevronsRight,
  Search,
  RefreshCw,
  Download,
} from 'lucide-react';

export interface Column<T> {
  header: string;
  accessor?: keyof T | string;
  render?: (row: T) => React.ReactNode;
  className?: string;
}

interface DataTableProps<T> {
  columns: Column<T>[];
  data: T[];
  totalCount?: number;
  pageNumber?: number;
  pageSize?: number;
  onPageChange?: (newPage: number) => void;
  onPageSizeChange?: (newSize: number) => void;
  isLoading?: boolean;
  searchTerm?: string;
  onSearchChange?: (term: string) => void;
  onRefresh?: () => void;
  onExport?: () => void;
  filterComponent?: React.ReactNode;
  emptyMessage?: string;
}

export function DataTable<T extends { id?: string | number; srNo?: number }>({
  columns,
  data,
  totalCount,
  pageNumber,
  pageSize = 10,
  onPageChange,
  onPageSizeChange,
  isLoading = false,
  searchTerm,
  onSearchChange,
  onRefresh,
  onExport,
  filterComponent,
  emptyMessage = 'No records found.',
}: DataTableProps<T>) {
  // Client-side pagination fallback if server pagination is not provided
  const [clientPage, setClientPage] = useState(1);
  const [clientPageSize, setClientPageSize] = useState(pageSize || 10);

  const isServerPaged = typeof onPageChange === 'function';

  const effectivePage = isServerPaged ? (pageNumber ?? 1) : clientPage;
  const effectivePageSize = isServerPaged ? pageSize : clientPageSize;
  const effectiveTotal = isServerPaged
    ? (totalCount ?? data.length)
    : data.length;

  const totalPages = Math.max(1, Math.ceil(effectiveTotal / effectivePageSize));

  // Determine current slice of rows
  const visibleData = useMemo(() => {
    if (isServerPaged) {
      return data;
    }
    const startIndex = (clientPage - 1) * clientPageSize;
    return data.slice(startIndex, startIndex + clientPageSize);
  }, [data, isServerPaged, clientPage, clientPageSize]);

  const handlePageChange = (newPage: number) => {
    const clamped = Math.max(1, Math.min(newPage, totalPages));
    if (isServerPaged) {
      onPageChange?.(clamped);
    } else {
      setClientPage(clamped);
    }
  };

  const handlePageSizeChange = (newSize: number) => {
    if (isServerPaged) {
      onPageSizeChange?.(newSize);
    } else {
      setClientPageSize(newSize);
      setClientPage(1);
    }
  };

  // Generate page numbers array for pagination buttons
  const pageNumbers = useMemo(() => {
    const pages: number[] = [];
    const maxButtons = 5;
    let start = Math.max(1, effectivePage - Math.floor(maxButtons / 2));
    let end = Math.min(totalPages, start + maxButtons - 1);
    if (end - start + 1 < maxButtons) {
      start = Math.max(1, end - maxButtons + 1);
    }
    for (let i = start; i <= end; i++) {
      pages.push(i);
    }
    return pages;
  }, [effectivePage, totalPages]);

  const startEntry = effectiveTotal === 0 ? 0 : (effectivePage - 1) * effectivePageSize + 1;
  const endEntry = Math.min(effectivePage * effectivePageSize, effectiveTotal);

  return (
    <div className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded-md shadow-xs overflow-hidden">
      {/* Controls Header */}
      <div className="p-2.5 border-b border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 flex flex-wrap items-center justify-between gap-2.5">
        <div className="flex items-center gap-2.5 flex-1 min-w-[240px]">
          {onSearchChange && (
            <div className="relative flex-1 max-w-sm">
              <Search className="w-3.5 h-3.5 absolute left-2.5 top-1/2 -translate-y-1/2 text-blue-900 dark:text-blue-400" />
              <input
                type="text"
                placeholder="Search records..."
                value={searchTerm || ''}
                onChange={(e) => onSearchChange(e.target.value)}
                className="w-full pl-8 pr-2.5 py-1.5 bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 rounded text-xs font-medium text-slate-900 dark:text-white placeholder-slate-400 focus:outline-none focus:border-[#0a2540] transition"
              />
            </div>
          )}
          {filterComponent}
        </div>

        <div className="flex items-center gap-2">
          {/* Items Per Page Selector */}
          <div className="flex items-center gap-1.5 text-xs font-semibold text-slate-700 dark:text-slate-300">
            <span>Show:</span>
            <select
              value={effectivePageSize}
              onChange={(e) => handlePageSizeChange(Number(e.target.value))}
              className="bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 rounded px-2 py-1 text-xs font-bold text-slate-900 dark:text-white focus:outline-none focus:border-[#0a2540] cursor-pointer"
            >
              <option value={10}>10</option>
              <option value={15}>15</option>
              <option value={25}>25</option>
              <option value={50}>50</option>
              <option value={100}>100</option>
            </select>
          </div>

          {onRefresh && (
            <button
              onClick={onRefresh}
              className="p-1.5 text-slate-700 dark:text-slate-300 hover:text-blue-900 hover:bg-blue-50 dark:hover:bg-slate-800 rounded border border-slate-300 dark:border-slate-700 transition cursor-pointer"
              title="Refresh"
            >
              <RefreshCw className={`w-3.5 h-3.5 ${isLoading ? 'animate-spin text-blue-900' : ''}`} />
            </button>
          )}

          {onExport && (
            <button
              onClick={onExport}
              className="flex items-center gap-1.5 px-2.5 py-1 bg-emerald-700 hover:bg-emerald-800 text-white rounded text-xs font-bold transition shadow-xs cursor-pointer"
            >
              <Download className="w-3.5 h-3.5" />
              <span>Export</span>
            </button>
          )}
        </div>
      </div>

      {/* Table Body */}
      <div className="overflow-x-auto">
        <table className="w-full text-left border-collapse">
          <thead>
            <tr className="border-b border-slate-200 dark:border-slate-800 bg-slate-50 dark:bg-slate-800/60 text-slate-700 dark:text-slate-300">
              {columns.map((col, idx) => (
                <th key={idx} className={`py-1.5 px-2.5 text-[11px] font-semibold uppercase tracking-wider select-none ${col.className || ''}`}>
                  {col.header}
                </th>
              ))}
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100 dark:divide-slate-800 bg-white dark:bg-slate-900 text-xs">
            {isLoading ? (
              <tr>
                <td colSpan={columns.length} className="py-8 text-center text-slate-600 dark:text-slate-400">
                  <div className="inline-flex items-center gap-2 text-xs font-medium">
                    <RefreshCw className="w-3.5 h-3.5 animate-spin text-purple-600" />
                    <span>Loading records...</span>
                  </div>
                </td>
              </tr>
            ) : visibleData.length === 0 ? (
              <tr>
                <td colSpan={columns.length} className="py-6 text-center text-slate-500 dark:text-slate-400 text-xs font-medium">
                  {emptyMessage}
                </td>
              </tr>
            ) : (
              visibleData.map((row, rIdx) => (
                <tr
                  key={row.id || rIdx}
                  className="hover:bg-slate-50 dark:hover:bg-slate-800/40 transition group"
                >
                  {columns.map((col, cIdx) => (
                    <td key={cIdx} className={`py-1.5 px-2.5 text-slate-700 dark:text-slate-300 text-xs leading-tight ${col.className || ''}`}>
                      {col.render
                        ? col.render(row)
                        : col.accessor
                        ? String((row as any)[col.accessor] ?? '—')
                        : '—'}
                    </td>
                  ))}
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      {/* Always Visible Pagination Footer */}
      <div className="p-2.5 border-t border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 flex flex-wrap items-center justify-between gap-2.5 text-xs text-slate-800 dark:text-slate-200 font-medium">
        <div>
          Showing <span className="font-bold text-slate-900 dark:text-white">{startEntry}</span> to{' '}
          <span className="font-bold text-slate-900 dark:text-white">{endEntry}</span> of{' '}
          <span className="font-bold text-blue-950 dark:text-blue-400">{effectiveTotal}</span> records
        </div>

        <div className="flex items-center gap-1">
          {/* First Page */}
          <button
            onClick={() => handlePageChange(1)}
            disabled={effectivePage <= 1 || isLoading}
            className="p-1.5 bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 rounded hover:bg-blue-50 hover:text-blue-900 disabled:opacity-30 disabled:pointer-events-none transition text-slate-800 dark:text-slate-200 font-bold cursor-pointer"
            title="First Page"
          >
            <ChevronsLeft className="w-3.5 h-3.5" />
          </button>

          {/* Previous Page */}
          <button
            onClick={() => handlePageChange(effectivePage - 1)}
            disabled={effectivePage <= 1 || isLoading}
            className="p-1.5 bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 rounded hover:bg-blue-50 hover:text-blue-900 disabled:opacity-30 disabled:pointer-events-none transition text-slate-800 dark:text-slate-200 font-bold cursor-pointer"
            title="Previous Page"
          >
            <ChevronLeft className="w-3.5 h-3.5" />
          </button>

          {/* Page Number Buttons */}
          {pageNumbers.map((p) => (
            <button
              key={p}
              onClick={() => handlePageChange(p)}
              disabled={isLoading}
              className={`min-w-[28px] h-7 px-1.5 rounded text-xs font-semibold transition cursor-pointer ${
                p === effectivePage
                  ? 'bg-blue-50 text-[#0a2540] font-black border-2 border-blue-600 shadow-2xs'
                  : 'bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 text-slate-700 dark:text-slate-300 hover:bg-blue-50 hover:text-blue-900'
              }`}
            >
              {p}
            </button>
          ))}

          {/* Next Page */}
          <button
            onClick={() => handlePageChange(effectivePage + 1)}
            disabled={effectivePage >= totalPages || isLoading}
            className="p-1.5 bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 rounded hover:bg-blue-50 hover:text-blue-900 disabled:opacity-30 disabled:pointer-events-none transition text-slate-800 dark:text-slate-200 font-bold cursor-pointer"
            title="Next Page"
          >
            <ChevronRight className="w-3.5 h-3.5" />
          </button>

          {/* Last Page */}
          <button
            onClick={() => handlePageChange(totalPages)}
            disabled={effectivePage >= totalPages || isLoading}
            className="p-1.5 bg-white dark:bg-slate-800 border border-slate-300 dark:border-slate-700 rounded hover:bg-blue-50 hover:text-blue-900 disabled:opacity-30 disabled:pointer-events-none transition text-slate-800 dark:text-slate-200 font-bold cursor-pointer"
            title="Last Page"
          >
            <ChevronsRight className="w-3.5 h-3.5" />
          </button>
        </div>
      </div>
    </div>
  );
}
