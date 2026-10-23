import React, { useState, useEffect, useRef } from 'react';
import {
  Menu,
  Clock,
  ShieldCheck,
  Bell,
  CheckCheck,
  Trash2,
  FileText,
  DoorOpen,
  AlertTriangle,
  Check,
  Sun,
  Moon,
  User,
} from 'lucide-react';
import { useAuth } from '../../context/AuthContext';
import { useTheme } from '../../context/ThemeContext';
import { getIstCurrentTimeString } from '../../utils/dateUtils';
import { notificationsApi } from '../../services/api';
import { getSignalRConnection } from '../../services/signalr';
import type { UserNotification } from '../../types';

interface HeaderProps {
  onToggleSidebar: () => void;
  title?: string;
}

export const Header: React.FC<HeaderProps> = ({ onToggleSidebar, title = 'Command & Control' }) => {
  const { user } = useAuth();
  const { theme, toggleTheme } = useTheme();
  const [istTime, setIstTime] = useState<string>('');

  // Notification state
  const [notifications, setNotifications] = useState<UserNotification[]>([]);
  const [unreadCount, setUnreadCount] = useState<number>(0);
  const [isOpen, setIsOpen] = useState<boolean>(false);
  const [activeTab, setActiveTab] = useState<'all' | 'VisitorPass' | 'CheckIn' | 'unread'>('all');
  const [newToast, setNewToast] = useState<UserNotification | null>(null);
  const panelRef = useRef<HTMLDivElement>(null);
  const bellButtonRef = useRef<HTMLButtonElement>(null);

  // IST Clock
  useEffect(() => {
    const update = () => {
      setIstTime(getIstCurrentTimeString());
    };
    update();
    const interval = setInterval(update, 1000);
    return () => clearInterval(interval);
  }, []);

  // Fetch notifications
  const fetchNotifications = async () => {
    if (!user) return;
    try {
      const [listRes, countRes] = await Promise.all([
        notificationsApi.getNotifications(),
        notificationsApi.getUnreadCount(),
      ]);
      if (listRes.success && listRes.data) {
        setNotifications(listRes.data);
      }
      if (countRes.success && typeof countRes.data === 'number') {
        setUnreadCount(countRes.data);
      }
    } catch (err) {
      console.warn('Failed to fetch notifications', err);
    }
  };

  useEffect(() => {
    fetchNotifications();
    const interval = setInterval(fetchNotifications, 20000);
    return () => clearInterval(interval);
  }, [user]);

  // SignalR real-time listener for incoming visitor notifications
  useEffect(() => {
    if (!user) return;
    const conn = getSignalRConnection();

    const handleReceive = (notif: UserNotification) => {
      const myUsername = user.username?.toLowerCase();
      const myFullName = user.fullName?.toLowerCase();
      const target = notif.targetUsername?.toLowerCase();

      const isForMe =
        !target ||
        target === myUsername ||
        target === myFullName ||
        target === '*' ||
        target === 'all';

      if (isForMe) {
        setNotifications((prev) => [notif, ...prev.filter((n) => n.id !== notif.id)]);
        setUnreadCount((prev) => prev + 1);

        // Flash toast banner
        setNewToast(notif);
        setTimeout(() => {
          setNewToast(null);
        }, 6000);
      }
    };

    conn.on('ReceiveNotification', handleReceive);

    return () => {
      conn.off('ReceiveNotification', handleReceive);
    };
  }, [user]);

  // Close panel when clicking outside
  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (
        panelRef.current &&
        !panelRef.current.contains(event.target as Node) &&
        bellButtonRef.current &&
        !bellButtonRef.current.contains(event.target as Node)
      ) {
        setIsOpen(false);
      }
    };

    if (isOpen) {
      document.addEventListener('mousedown', handleClickOutside);
    }
    return () => {
      document.removeEventListener('mousedown', handleClickOutside);
    };
  }, [isOpen]);

  const handleMarkAsRead = async (id: string, e?: React.MouseEvent) => {
    if (e) e.stopPropagation();
    try {
      await notificationsApi.markAsRead(id);
      setNotifications((prev) =>
        prev.map((n) => (n.id === id ? { ...n, isRead: true } : n))
      );
      setUnreadCount((prev) => Math.max(0, prev - 1));
    } catch (err) {
      console.error(err);
    }
  };

  const handleMarkAllRead = async () => {
    try {
      await notificationsApi.markAllAsRead();
      setNotifications((prev) => prev.map((n) => ({ ...n, isRead: true })));
      setUnreadCount(0);
    } catch (err) {
      console.error(err);
    }
  };

  const handleClearAll = async () => {
    try {
      await notificationsApi.clearAll();
      setNotifications([]);
      setUnreadCount(0);
    } catch (err) {
      console.error(err);
    }
  };

  const filteredNotifications = notifications.filter((n) => {
    if (activeTab === 'unread') return !n.isRead;
    if (activeTab === 'VisitorPass') return n.category === 'VisitorPass';
    if (activeTab === 'CheckIn') return n.category === 'CheckIn';
    return true;
  });

  const getCategoryIcon = (category: string) => {
    switch (category) {
      case 'VisitorPass':
        return <FileText className="w-4 h-4 text-amber-600 dark:text-amber-400" />;
      case 'CheckIn':
        return <DoorOpen className="w-4 h-4 text-emerald-600 dark:text-emerald-400" />;
      default:
        return <AlertTriangle className="w-4 h-4 text-purple-600 dark:text-purple-400" />;
    }
  };

  const formatRelativeTime = (isoString: string) => {
    try {
      const date = new Date(isoString);
      const diffSec = Math.floor((Date.now() - date.getTime()) / 1000);
      if (diffSec < 60) return 'Just now';
      if (diffSec < 3600) return `${Math.floor(diffSec / 60)}m ago`;
      if (diffSec < 86400) return `${Math.floor(diffSec / 3600)}h ago`;
      return date.toLocaleDateString('en-IN', { day: '2-digit', month: 'short' });
    } catch {
      return '';
    }
  };

  return (
    <>
      <header className="h-16 bg-white dark:bg-slate-900 border-b border-slate-200 dark:border-slate-800 px-4 sm:px-6 flex items-center justify-between sticky top-0 z-30 shadow-xs relative overflow-hidden">
        {/* Government Tricolor Top Accent Strip - 3.5px pure CSS ribbon */}
        <div className="absolute top-0 left-0 right-0 h-[3.5px] flex z-40">
          <div className="h-full flex-1 bg-[#ff9933]" />
          <div className="h-full flex-1 bg-white border-y border-slate-200" />
          <div className="h-full flex-1 bg-[#138808]" />
        </div>

        <div className="flex items-center gap-3">
          <button
            onClick={onToggleSidebar}
            className="p-2 text-slate-700 hover:text-[#0a2540] hover:bg-blue-50 dark:text-slate-300 dark:hover:bg-slate-800 rounded-md transition cursor-pointer"
            title="Toggle Sidebar"
          >
            <Menu className="w-5 h-5" />
          </button>
          <h2 className="text-base sm:text-lg font-extrabold text-[#0a2540] dark:text-white tracking-normal truncate">
            {title}
          </h2>
        </div>

        {/* Right Controls */}
        <div className="flex items-center gap-2.5 sm:gap-3.5">
          {/* Unified IST Clock with National Security Telemetry indicator */}
          <div className="hidden md:flex items-center gap-2 bg-blue-50/80 dark:bg-slate-800 border border-blue-200/90 dark:border-slate-700 px-3 py-1.5 rounded-md text-xs font-mono shadow-2xs">
            <span className="w-2 h-2 rounded-full bg-emerald-500 animate-pulse"></span>
            <Clock className="w-4 h-4 text-blue-800 dark:text-blue-400" />
            <span className="font-bold text-blue-950 dark:text-slate-200">
              IST {istTime}
            </span>
          </div>

          {/* Theme Toggle Button */}
          <button
            onClick={toggleTheme}
            className="p-2 rounded-md border border-slate-300 dark:border-slate-700 bg-white dark:bg-slate-800 text-slate-700 dark:text-slate-300 hover:bg-slate-100 dark:hover:bg-slate-700 transition cursor-pointer"
            title={`Switch to ${theme === 'dark' ? 'Light' : 'Dark'} Mode`}
            id="theme-toggle-btn"
          >
            {theme === 'dark' ? (
              <Sun className="w-4 h-4 text-amber-400" />
            ) : (
              <Moon className="w-4 h-4 text-slate-600" />
            )}
          </button>

          {/* Notification Bell */}
          <div className="relative">
            <button
              ref={bellButtonRef}
              onClick={() => setIsOpen((prev) => !prev)}
              className={`relative p-2 rounded-md border transition flex items-center justify-center cursor-pointer ${
                unreadCount > 0
                  ? 'bg-amber-50 border-amber-400 text-amber-800 hover:bg-amber-100 shadow-2xs'
                  : 'bg-white dark:bg-slate-800 border-slate-300 dark:border-slate-700 text-slate-700 dark:text-slate-300 hover:bg-slate-50'
              }`}
              title="Notifications"
              id="notification-bell-btn"
            >
              <Bell className="w-4.5 h-4.5" />
              {unreadCount > 0 && (
                <span className="absolute -top-1 -right-1 bg-red-600 text-white text-[10px] font-black px-1.5 py-0.2 rounded shadow-md animate-pulse border border-red-300">
                  {unreadCount > 99 ? '99+' : unreadCount}
                </span>
              )}
            </button>

            {/* Notification Drawer Popover */}
            {isOpen && (
              <div
                ref={panelRef}
                className="absolute right-0 mt-2 w-[340px] sm:w-[420px] bg-white border border-slate-200 shadow-2xl z-50 rounded-none flex flex-col max-h-[85vh] animate-in fade-in slide-in-from-top-2 duration-150 text-slate-900"
              >
                {/* Header */}
                <div className="px-4 py-3 border-b border-slate-200 bg-white flex items-center justify-between">
                  <div className="flex items-center gap-2">
                    <span className="w-2 h-2 rounded-full bg-emerald-500 animate-ping inline-block" />
                    <span className="text-xs font-black tracking-wider text-slate-900 uppercase">
                      Security Dispatches
                    </span>
                    {unreadCount > 0 && (
                      <span className="bg-amber-100 text-amber-800 border border-amber-300 text-[10px] font-bold px-1.5 py-0.5 rounded-none font-mono">
                        {unreadCount} UNREAD
                      </span>
                    )}
                  </div>
                  <div className="flex items-center gap-1">
                    {unreadCount > 0 && (
                      <button
                        onClick={handleMarkAllRead}
                        className="p-1 text-slate-600 hover:text-emerald-700 hover:bg-purple-50 rounded-none transition cursor-pointer"
                        title="Mark all as read"
                      >
                        <CheckCheck className="w-3.5 h-3.5" />
                      </button>
                    )}
                    {notifications.length > 0 && (
                      <button
                        onClick={handleClearAll}
                        className="p-1 text-slate-600 hover:text-red-700 hover:bg-rose-50 rounded-none transition cursor-pointer"
                        title="Clear all dispatches"
                      >
                        <Trash2 className="w-3.5 h-3.5" />
                      </button>
                    )}
                  </div>
                </div>

                {/* Filter Tabs */}
                <div className="flex border-b border-slate-200 bg-white text-[11px] font-bold">
                  <button
                    onClick={() => setActiveTab('all')}
                    className={`flex-1 py-1.5 px-2 text-center border-b-2 transition uppercase ${
                      activeTab === 'all'
                        ? 'border-[#0a2540] text-[#0a2540] bg-blue-50/50 font-black'
                        : 'border-transparent text-slate-600 hover:text-[#0a2540]'
                    }`}
                  >
                    All ({notifications.length})
                  </button>
                  <button
                    onClick={() => setActiveTab('VisitorPass')}
                    className={`flex-1 py-1.5 px-2 text-center border-b-2 transition uppercase ${
                      activeTab === 'VisitorPass'
                        ? 'border-[#0a2540] text-[#0a2540] bg-blue-50/50 font-black'
                        : 'border-transparent text-slate-600 hover:text-[#0a2540]'
                    }`}
                  >
                    Passes
                  </button>
                  <button
                    onClick={() => setActiveTab('CheckIn')}
                    className={`flex-1 py-1.5 px-2 text-center border-b-2 transition uppercase ${
                      activeTab === 'CheckIn'
                        ? 'border-[#0a2540] text-[#0a2540] bg-blue-50/50 font-black'
                        : 'border-transparent text-slate-600 hover:text-[#0a2540]'
                    }`}
                  >
                    Arrivals
                  </button>
                  <button
                    onClick={() => setActiveTab('unread')}
                    className={`flex-1 py-1.5 px-2 text-center border-b-2 transition uppercase ${
                      activeTab === 'unread'
                        ? 'border-[#0a2540] text-[#0a2540] bg-blue-50/50 font-black'
                        : 'border-transparent text-slate-600 hover:text-[#0a2540]'
                    }`}
                  >
                    Unread ({unreadCount})
                  </button>
                </div>

                {/* Notifications List */}
                <div className="overflow-y-auto max-h-[380px] divide-y divide-slate-200 font-sans">
                  {filteredNotifications.length === 0 ? (
                    <div className="py-12 text-center text-slate-400">
                      <Bell className="w-8 h-8 mx-auto text-slate-400 mb-2 opacity-50" />
                      <p className="text-xs font-bold uppercase tracking-wider text-slate-600">
                        No active dispatches
                      </p>
                      <p className="text-[11px] text-slate-500 mt-0.5">
                        Pass dispatches and gate arrivals will be listed here.
                      </p>
                    </div>
                  ) : (
                    filteredNotifications.map((notif) => (
                      <div
                        key={notif.id}
                        onClick={() => !notif.isRead && handleMarkAsRead(notif.id)}
                        className={`p-3 transition cursor-pointer relative group flex gap-3 ${
                          !notif.isRead
                            ? 'bg-amber-50 hover:bg-amber-100/70 border-l-4 border-amber-500'
                            : 'bg-white hover:bg-slate-50 border-l-4 border-transparent'
                        }`}
                      >
                        <div className="mt-0.5 shrink-0">
                          <div className="w-7 h-7 rounded-none bg-purple-50 border border-purple-200 flex items-center justify-center">
                            {getCategoryIcon(notif.category)}
                          </div>
                        </div>

                        <div className="flex-1 min-w-0">
                          <div className="flex items-center justify-between gap-1 mb-1">
                            <h4
                              className={`text-xs font-bold truncate ${
                                !notif.isRead
                                  ? 'text-slate-900 font-black'
                                  : 'text-slate-800'
                              }`}
                            >
                              {notif.title}
                            </h4>
                            <span className="text-[10px] text-slate-500 shrink-0 font-mono">
                              {formatRelativeTime(notif.createdAt)}
                            </span>
                          </div>

                          <p className="text-[11px] text-slate-700 leading-snug break-words">
                            {notif.message}
                          </p>

                          <div className="mt-2 flex items-center justify-between">
                            <span className="inline-block text-[9px] font-mono uppercase tracking-wider px-1.5 py-0.2 bg-purple-50 border border-purple-200 text-purple-700 font-semibold">
                              {notif.category === 'VisitorPass'
                                ? 'PASS DISPATCH'
                                : notif.category === 'CheckIn'
                                ? 'GATE ARRIVAL'
                                : 'SECURITY'}
                            </span>

                            {!notif.isRead && (
                              <button
                                onClick={(e) => handleMarkAsRead(notif.id, e)}
                                className="text-[10px] text-amber-700 hover:underline flex items-center gap-1 font-bold"
                              >
                                <Check className="w-3 h-3" /> Mark read
                              </button>
                            )}
                          </div>
                        </div>
                      </div>
                    ))
                  )}
                </div>

                {/* Footer */}
                <div className="px-4 py-2 border-t border-slate-200 bg-white text-[10px] font-mono text-slate-600 flex items-center justify-between">
                  <span>TERMINAL: CONSOLE #{user?.username || 'GUEST'}</span>
                  <span className="text-emerald-700 font-bold">ENCRYPTED DISPATCH</span>
                </div>
              </div>
            )}
          </div>

          {/* User Info */}
          <div className="flex items-center gap-2.5 sm:gap-3 pl-2.5 sm:pl-3.5 border-l border-slate-200 dark:border-slate-800">
            <div className="w-9 h-9 rounded-md bg-purple-100 dark:bg-purple-950/70 border border-purple-200 dark:border-purple-800 flex items-center justify-center text-purple-700 dark:text-purple-300 shadow-2xs">
              <User className="w-4.5 h-4.5" />
            </div>
            <div className="text-left hidden sm:block">
              <p className="text-sm font-bold text-slate-900 dark:text-white leading-tight truncate max-w-[220px]">
                {user?.fullName || user?.username || 'admin'}
              </p>
              <span className="text-[11px] text-slate-500 dark:text-slate-400 font-semibold tracking-wider uppercase inline-flex items-center gap-1 mt-0.5">
                <ShieldCheck className="w-3.5 h-3.5 text-emerald-600 dark:text-emerald-400" />
                {user?.role || 'Super Administrator'}
              </span>
            </div>
          </div>
        </div>
      </header>

      {/* Real-time Toast Popup Alert when a notification is dispatched to this user */}
      {newToast && (
        <div className="fixed top-20 right-6 z-50 max-w-md w-full bg-white border-2 border-amber-500 shadow-2xl p-4 rounded-none animate-in fade-in slide-in-from-top-4 duration-300 font-sans text-slate-900">
          <div className="flex items-start gap-3">
            <div className="w-8 h-8 rounded-none bg-amber-50 border border-amber-500 flex items-center justify-center shrink-0">
              {getCategoryIcon(newToast.category)}
            </div>
            <div className="flex-1">
              <div className="flex items-center justify-between">
                <span className="text-[10px] font-black uppercase tracking-wider text-amber-700 font-mono">
                  NEW DISPATCH RECEIVED
                </span>
                <span className="text-[10px] text-slate-500 font-mono">NOW</span>
              </div>
              <h5 className="text-xs font-bold text-slate-900 mt-0.5">{newToast.title}</h5>
              <p className="text-[11px] text-slate-700 mt-1">{newToast.message}</p>
            </div>
          </div>
          <div className="mt-3 flex justify-end gap-2">
            <button
              onClick={() => {
                handleMarkAsRead(newToast.id);
                setNewToast(null);
              }}
              className="px-2.5 py-1 text-[11px] bg-amber-500 hover:bg-amber-400 text-slate-950 font-black rounded-none transition uppercase cursor-pointer"
            >
              Acknowledge
            </button>
          </div>
        </div>
      )}
    </>
  );
};
