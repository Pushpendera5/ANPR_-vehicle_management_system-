import React, { useState, useEffect } from 'react';
import {
  UserCog,
  ShieldCheck,
  Shield,
  UserPlus,
  Pencil,
  Trash2,
  CheckCircle,
  Key,
  Users,
  Settings,
  Plus,
  CheckSquare,
  Square,
  Layers,
  Lock,
} from 'lucide-react';
import { authApi } from '../services/api';
import type { User, Role, PermissionDefinition } from '../types';
import { DataTable, Column } from '../components/common/DataTable';
import { Modal } from '../components/common/Modal';
import { formatIstDate } from '../utils/dateUtils';

export const UsersPage: React.FC = () => {
  const [activeTab, setActiveTab] = useState<'users' | 'roles'>('users');
  const [users, setUsers] = useState<User[]>([]);
  const [roles, setRoles] = useState<Role[]>([]);
  const [allPermissions, setAllPermissions] = useState<PermissionDefinition[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  // User Modals
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [selectedUser, setSelectedUser] = useState<User | null>(null);

  // Role Modals
  const [isRolePermModalOpen, setIsRolePermModalOpen] = useState(false);
  const [isCreateRoleOpen, setIsCreateRoleOpen] = useState(false);
  const [selectedRole, setSelectedRole] = useState<Role | null>(null);
  const [rolePermissionsDraft, setRolePermissionsDraft] = useState<string[]>([]);
  const [roleDescDraft, setRoleDescDraft] = useState<string>('');

  // Create Role State
  const [newRoleData, setNewRoleData] = useState({
    name: '',
    description: '',
    permissions: [] as string[],
  });

  // Create User State
  const [createData, setCreateData] = useState({
    username: '',
    fullName: '',
    email: '',
    password: '',
    role: 'Gate Security Operator',
  });

  // Edit User State
  const [editData, setEditData] = useState({
    fullName: '',
    email: '',
    role: '',
    isActive: true,
    newPassword: '',
  });

  const [formError, setFormError] = useState('');
  const [actionSuccess, setActionSuccess] = useState('');
  const [isConfirmingDelete, setIsConfirmingDelete] = useState(false);

  const loadData = async () => {
    setIsLoading(true);
    try {
      const [usersRes, rolesRes, permRes] = await Promise.all([
        authApi.getUsers(),
        authApi.getRoles(),
        authApi.getPermissions(),
      ]);
      if (usersRes.success) setUsers(usersRes.data);
      if (rolesRes.success) setRoles(rolesRes.data);
      if (permRes.success) setAllPermissions(permRes.data);
    } catch (err) {
      console.error('Failed to load access control data', err);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const showSuccess = (msg: string) => {
    setActionSuccess(msg);
    setTimeout(() => setActionSuccess(''), 4000);
  };

  // Open Edit User Modal
  const handleOpenEditUser = (u: User) => {
    setSelectedUser(u);
    setIsConfirmingDelete(false);
    setEditData({
      fullName: u.fullName,
      email: u.email,
      role: u.role,
      isActive: u.isActive,
      newPassword: '',
    });
    setFormError('');
    setIsEditOpen(true);
  };

  // Create User Submit
  const handleCreateUserSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError('');
    try {
      const res = await authApi.createUser(createData);
      if (res.success) {
        setIsCreateOpen(false);
        setCreateData({
          username: '',
          fullName: '',
          email: '',
          password: '',
          role: 'Gate Security Operator',
        });
        showSuccess('User account created successfully.');
        loadData();
      } else {
        setFormError(res.message || 'Failed to create user');
      }
    } catch (err: any) {
      setFormError(
        err.response?.data?.message ||
          err.response?.data?.errors?.[0] ||
          'Failed to create user. Please check requirements.'
      );
    }
  };

  // Edit User Submit
  const handleEditUserSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedUser) return;
    setFormError('');

    try {
      const updateRes = await authApi.updateUser(selectedUser.id, {
        fullName: editData.fullName,
        email: editData.email,
        role: editData.role,
        isActive: editData.isActive,
      });

      if (!updateRes.success) {
        setFormError(updateRes.message || 'Failed to update user profile');
        return;
      }

      if (editData.newPassword.trim().length > 0) {
        const passRes = await authApi.resetPassword(selectedUser.id, editData.newPassword.trim());
        if (!passRes.success) {
          setFormError('Profile updated, but password reset failed: ' + passRes.message);
          loadData();
          return;
        }
      }

      setIsEditOpen(false);
      showSuccess(`User "${selectedUser.username}" updated successfully.`);
      loadData();
    } catch (err: any) {
      setFormError(
        err.response?.data?.message ||
          err.response?.data?.errors?.[0] ||
          'Failed to update user profile.'
      );
    }
  };

  // Delete User
  const handleDeleteUser = async () => {
    if (!selectedUser) return;
    try {
      const res = await authApi.deleteUser(selectedUser.id);
      if (res.success) {
        setIsEditOpen(false);
        showSuccess(`User "${selectedUser.username}" removed.`);
        loadData();
      } else {
        setFormError(res.message || 'Cannot delete this user.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Error deleting user.');
    }
  };

  // Role Permissions Modal Open
  const handleOpenRolePermissions = (role: Role) => {
    setSelectedRole(role);
    setRoleDescDraft(role.description || '');
    setRolePermissionsDraft([...role.permissions]);
    setFormError('');
    setIsRolePermModalOpen(true);
  };

  // Toggle single permission
  const handleTogglePermission = (code: string) => {
    setRolePermissionsDraft((prev) =>
      prev.includes(code) ? prev.filter((p) => p !== code) : [...prev, code]
    );
  };

  // Toggle whole category
  const handleToggleCategory = (category: string) => {
    const categoryCodes = allPermissions
      .filter((p) => p.category === category)
      .map((p) => p.code);
    const allSelected = categoryCodes.every((c) => rolePermissionsDraft.includes(c));

    if (allSelected) {
      setRolePermissionsDraft((prev) => prev.filter((p) => !categoryCodes.includes(p)));
    } else {
      setRolePermissionsDraft((prev) => Array.from(new Set([...prev, ...categoryCodes])));
    }
  };

  // Save Role Privileges
  const handleSaveRolePrivileges = async () => {
    if (!selectedRole) return;
    setFormError('');
    try {
      const res = await authApi.updateRole(selectedRole.name, {
        description: roleDescDraft,
        permissions: rolePermissionsDraft,
      });
      if (res.success) {
        setIsRolePermModalOpen(false);
        showSuccess(`Role "${selectedRole.name}" privileges updated successfully.`);
        loadData();
      } else {
        setFormError(res.message || 'Failed to update privileges.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Failed to update role privileges.');
    }
  };

  // Create Role Submit
  const handleCreateRoleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError('');
    try {
      const res = await authApi.createRole({
        name: newRoleData.name.trim(),
        description: newRoleData.description.trim(),
        permissions: newRoleData.permissions,
      });
      if (res.success) {
        setIsCreateRoleOpen(false);
        setNewRoleData({ name: '', description: '', permissions: [] });
        showSuccess(`New role "${newRoleData.name}" created successfully.`);
        loadData();
      } else {
        setFormError(res.message || 'Failed to create role.');
      }
    } catch (err: any) {
      setFormError(err.response?.data?.message || 'Failed to create role.');
    }
  };

  // Delete Custom Role
  const handleDeleteRole = async (roleName: string) => {
    if (!confirm(`Are you sure you want to delete role "${roleName}"?`)) return;
    try {
      const res = await authApi.deleteRole(roleName);
      if (res.success) {
        showSuccess(`Role "${roleName}" deleted.`);
        loadData();
      } else {
        alert(res.message || 'Cannot delete protected role.');
      }
    } catch (err: any) {
      alert(err.response?.data?.message || 'Failed to delete role.');
    }
  };

  // Group permissions by category
  const categories = Array.from(new Set(allPermissions.map((p) => p.category)));

  // Protected system roles
  const protectedRoles = [
    'Super Administrator',
    'System Administrator',
    'Security Supervisor',
    'Gate Security Operator',
    'Attendance/HR Operator',
    'Reporting/Auditor',
  ];

  // User table columns
  const userColumns: Column<User>[] = [
    {
      header: 'Username',
      accessor: 'username',
      render: (u: User) => (
        <div>
          <span className="font-mono font-bold text-slate-900 dark:text-white text-xs block">{u.username}</span>
          <span className="text-[11px] text-slate-500 dark:text-slate-400">{u.email || 'No email registered'}</span>
        </div>
      ),
    },
    {
      header: 'Officer / Operator Name',
      accessor: 'fullName',
      render: (u: User) => <span className="text-xs font-semibold text-slate-900 dark:text-slate-100">{u.fullName}</span>,
    },
    {
      header: 'Assigned Role',
      accessor: 'role',
      render: (u: User) => (
        <span className="inline-flex items-center gap-1.5 text-xs font-semibold text-purple-700 dark:text-purple-300 font-mono">
          <ShieldCheck className="w-3.5 h-3.5 text-emerald-600 dark:text-emerald-400" />
          {u.role}
        </span>
      ),
    },
    {
      header: 'Status',
      accessor: 'isActive',
      render: (u: User) =>
        u.isActive ? (
          <span className="inline-flex items-center gap-1.5 text-xs font-bold text-emerald-600 dark:text-emerald-400 font-mono">
            <span className="w-1.5 h-1.5 rounded-full bg-emerald-500 inline-block" /> ACTIVE
          </span>
        ) : (
          <span className="inline-flex items-center gap-1.5 text-xs font-bold text-rose-600 dark:text-rose-400 font-mono">
            <span className="w-1.5 h-1.5 rounded-full bg-rose-500 inline-block" /> DISABLED
          </span>
        ),
    },
    {
      header: 'Created On',
      accessor: 'createdAt',
      render: (u: User) => (
        <span className="text-xs text-slate-600 dark:text-slate-400 font-mono">{formatIstDate(u.createdAt)}</span>
      ),
    },
    {
      header: 'Actions',
      render: (u: User) => (
        <button
          onClick={() => handleOpenEditUser(u)}
          className="inline-flex items-center gap-1 font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 hover:underline transition cursor-pointer"
        >
          <Pencil className="w-3.5 h-3.5" /> Edit
        </button>
      ),
    },
  ];

  return (
    <div className="space-y-3">
      {/* Toast Alert */}
      {actionSuccess && (
        <div className="p-2.5 bg-emerald-50 dark:bg-emerald-950/80 border border-emerald-300 dark:border-emerald-500 text-emerald-800 dark:text-emerald-300 text-xs font-bold rounded-md flex items-center gap-2">
          <CheckCircle className="w-4 h-4 text-emerald-600 dark:text-emerald-400" />
          {actionSuccess}
        </div>
      )}

      {/* Header Banner */}
      <div className="flex flex-wrap items-center justify-between gap-3 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-3 rounded-md shadow-xs">
        <div className="flex items-center gap-2.5">
          <UserCog className="w-5 h-5 text-purple-600 dark:text-purple-400 flex-shrink-0" />
          <div>
            <h1 className="text-sm font-bold text-slate-900 dark:text-white">
              Users & Roles
            </h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">
              System user accounts and role-based permissions
            </p>
          </div>
        </div>

        {/* Tab Controls */}
        <div className="flex items-center gap-2">
          <div className="flex bg-slate-100 dark:bg-slate-800 p-1 rounded-lg">
            <button
              onClick={() => setActiveTab('users')}
              className={`flex items-center gap-1.5 px-3 py-1.5 text-xs font-bold rounded-md transition uppercase ${
                activeTab === 'users'
                  ? 'bg-purple-600 text-white shadow-sm'
                  : 'text-slate-700 dark:text-slate-300 hover:text-slate-900 dark:hover:text-white'
              }`}
            >
              <Users className="w-3.5 h-3.5" /> Operators ({users.length})
            </button>
            <button
              onClick={() => setActiveTab('roles')}
              className={`flex items-center gap-1.5 px-3 py-1.5 text-xs font-bold rounded-md transition uppercase ${
                activeTab === 'roles'
                  ? 'bg-purple-600 text-white shadow-sm'
                  : 'text-slate-700 dark:text-slate-300 hover:text-slate-900 dark:hover:text-white'
              }`}
            >
              <Shield className="w-3.5 h-3.5" /> Roles & Permissions ({roles.length})
            </button>
          </div>

          {activeTab === 'users' ? (
            <button
              onClick={() => {
                setFormError('');
                setIsCreateOpen(true);
              }}
              className="flex items-center gap-1.5 px-3.5 py-2 bg-purple-600 hover:bg-purple-500 text-white text-xs font-bold rounded-md shadow-sm transition cursor-pointer uppercase"
            >
              <UserPlus className="w-4 h-4" /> Add Operator
            </button>
          ) : (
            <button
              onClick={() => {
                setFormError('');
                setNewRoleData({ name: '', description: '', permissions: [] });
                setIsCreateRoleOpen(true);
              }}
              className="flex items-center gap-1.5 px-3.5 py-2 bg-emerald-600 hover:bg-emerald-500 text-white text-xs font-bold rounded-md shadow-sm transition cursor-pointer uppercase"
            >
              <Plus className="w-4 h-4" /> Create Custom Role
            </button>
          )}
        </div>
      </div>

      {/* TAB 1: USERS DIRECTORY */}
      {activeTab === 'users' && (
        <DataTable
          columns={userColumns}
          data={users}
          isLoading={isLoading}
          onRefresh={loadData}
        />
      )}

      {/* TAB 2: ROLES & GRANULAR PERMISSIONS */}
      {activeTab === 'roles' && (
        <div className="space-y-6">
          {/* Overview Info Bar */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="p-4 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded-lg flex items-center justify-between shadow-sm">
              <div>
                <span className="text-xs text-slate-600 dark:text-slate-400 uppercase font-mono block">Active Roles</span>
                <span className="text-2xl font-black text-slate-900 dark:text-white font-mono">{roles.length}</span>
              </div>
              <Shield className="w-8 h-8 text-purple-600 dark:text-purple-400 opacity-80" />
            </div>
            <div className="p-4 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded-lg flex items-center justify-between shadow-sm">
              <div>
                <span className="text-xs text-slate-600 dark:text-slate-400 uppercase font-mono block">System Privileges</span>
                <span className="text-2xl font-black text-amber-600 dark:text-amber-400 font-mono">
                  {allPermissions.length} Granular
                </span>
              </div>
              <Key className="w-8 h-8 text-amber-600 dark:text-amber-400 opacity-80" />
            </div>
            <div className="p-4 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded-lg flex items-center justify-between shadow-sm">
              <div>
                <span className="text-xs text-slate-600 dark:text-slate-400 uppercase font-mono block">Security Framework</span>
                <span className="text-sm font-bold text-emerald-700 dark:text-emerald-400 block mt-1">
                  High-Assurance RBAC Protocol
                </span>
              </div>
              <Lock className="w-8 h-8 text-emerald-600 dark:text-emerald-400 opacity-80" />
            </div>
          </div>

          {/* Roles Cards Grid */}
          <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
            {roles.map((r) => {
              const isProtected = protectedRoles.includes(r.name);
              const grantedCount = r.permissions?.includes('all')
                ? allPermissions.length
                : r.permissions?.length || 0;

              return (
                <div
                  key={r.name}
                  className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 rounded-lg flex flex-col justify-between hover:border-purple-300 dark:hover:border-slate-700 transition shadow-sm"
                >
                  <div>
                    <div className="flex items-start justify-between gap-3 mb-2">
                      <div className="flex items-center gap-2.5">
                        <ShieldCheck className="w-5 h-5 text-purple-600 dark:text-purple-400 flex-shrink-0" />
                        <div>
                          <h3 className="text-base font-black text-slate-900 dark:text-white tracking-wide">{r.name}</h3>
                          <span
                            className={`text-[10px] font-mono font-bold uppercase tracking-wider inline-block mt-0.5 ${
                              isProtected
                                ? 'text-purple-600 dark:text-purple-400'
                                : 'text-cyan-600 dark:text-cyan-400'
                            }`}
                          >
                            {isProtected ? 'CORE SYSTEM ROLE' : 'CUSTOM ROLE'}
                          </span>
                        </div>
                      </div>

                      <div className="text-right">
                        <span className="text-xs font-mono font-black text-emerald-600 dark:text-emerald-400 block">
                          {grantedCount} / {allPermissions.length}
                        </span>
                        <span className="text-[10px] text-slate-500 dark:text-slate-400 uppercase tracking-wider">
                          Privileges
                        </span>
                      </div>
                    </div>

                    <p className="text-xs text-slate-600 dark:text-slate-400 mt-2 mb-4 leading-relaxed">
                      {r.description || 'Standard military establishment security role.'}
                    </p>

                    {/* Permissions preview direct text */}
                    <div className="text-xs text-slate-700 dark:text-slate-300 mb-4 leading-relaxed">
                      <span className="text-[11px] font-bold text-slate-500 dark:text-slate-400 uppercase tracking-wider mr-1.5">Privileges:</span>
                      {r.permissions?.includes('all') ? (
                        <span className="text-emerald-600 dark:text-emerald-400 font-semibold font-mono">
                          ★ Full System Access (All Privileges)
                        </span>
                      ) : (
                        <span className="font-mono text-[11px] text-purple-700 dark:text-purple-300">
                          {r.permissions && r.permissions.length > 0 ? (
                            <>
                              {r.permissions.slice(0, 7).join(', ')}
                              {r.permissions.length > 7 && (
                                <span className="text-slate-500 font-sans ml-1 font-semibold">
                                  +{r.permissions.length - 7} more
                                </span>
                              )}
                            </>
                          ) : (
                            <span className="text-slate-400 italic">No permissions assigned</span>
                          )}
                        </span>
                      )}
                    </div>
                  </div>

                  <div className="flex items-center justify-between pt-3 border-t border-slate-200 dark:border-slate-800/80">
                    <button
                      onClick={() => handleOpenRolePermissions(r)}
                      className="inline-flex items-center gap-1.5 font-bold text-xs text-purple-600 hover:text-purple-800 dark:text-purple-400 dark:hover:text-purple-300 hover:underline transition cursor-pointer"
                    >
                      <Settings className="w-3.5 h-3.5" /> Configure Privileges
                    </button>

                    {!isProtected && (
                      <button
                        onClick={() => handleDeleteRole(r.name)}
                        className="inline-flex items-center gap-1 font-bold text-xs text-rose-600 hover:text-rose-800 dark:text-rose-400 dark:hover:text-rose-300 hover:underline transition cursor-pointer"
                        title="Delete Role"
                      >
                        <Trash2 className="w-3.5 h-3.5" /> Delete
                      </button>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      )}

      {/* CONFIGURE ROLE PRIVILEGES MODAL */}
      <Modal
        isOpen={isRolePermModalOpen}
        onClose={() => setIsRolePermModalOpen(false)}
        title={`Role Privileges: ${selectedRole?.name}`}
        subtitle="Configure granular security authorizations for this role"
      >
        <div className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 dark:bg-rose-950/80 border border-rose-300 dark:border-rose-800 text-rose-800 dark:text-rose-300 text-xs rounded-md">
              {formError}
            </div>
          )}

          {/* Role Description Input */}
          <div>
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
              Role Operational Scope / Description
            </label>
            <input
              type="text"
              value={roleDescDraft}
              onChange={(e) => setRoleDescDraft(e.target.value)}
              placeholder="e.g. Authorized to oversee gate passes and issue clearances"
              className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-md p-2.5 text-xs text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
            />
          </div>

          {/* Quick Select Bar */}
          <div className="flex items-center justify-between bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-2.5 rounded-lg text-xs">
            <span className="font-mono text-slate-700 dark:text-slate-300">
              Selected:{' '}
              <strong className="text-amber-700 dark:text-amber-400">
                {rolePermissionsDraft.length}
              </strong>{' '}
              of {allPermissions.length} privileges
            </span>
            <div className="flex gap-2">
              <button
                type="button"
                onClick={() => setRolePermissionsDraft(allPermissions.map((p) => p.code))}
                className="px-2 py-1 bg-white hover:bg-purple-50 text-slate-700 text-[11px] font-bold rounded-md border border-slate-300 cursor-pointer"
              >
                Select All
              </button>
              <button
                type="button"
                onClick={() => setRolePermissionsDraft([])}
                className="px-2 py-1 bg-white hover:bg-purple-50 text-slate-700 text-[11px] font-bold rounded-md border border-slate-300 cursor-pointer"
              >
                Clear All
              </button>
            </div>
          </div>

          {/* Categorized Permissions Checkbox Grid */}
          <div className="max-h-[50vh] overflow-y-auto space-y-4 pr-1">
            {categories.map((cat) => {
              const permsInCat = allPermissions.filter((p) => p.category === cat);
              const allChecked = permsInCat.every((p) => rolePermissionsDraft.includes(p.code));

              return (
                <div
                  key={cat}
                  className="bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded-lg overflow-hidden"
                >
                  <div className="bg-slate-50 dark:bg-slate-800/60 px-3 py-2 border-b border-slate-200 dark:border-slate-800 flex items-center justify-between">
                    <span className="text-xs font-black text-slate-900 dark:text-white uppercase tracking-wider flex items-center gap-1.5">
                      <Layers className="w-3.5 h-3.5 text-amber-600 dark:text-amber-400" />
                      {cat}
                    </span>
                    <button
                      type="button"
                      onClick={() => handleToggleCategory(cat)}
                      className="text-[10px] text-amber-700 dark:text-amber-400 hover:underline font-mono uppercase font-bold cursor-pointer"
                    >
                      {allChecked ? 'Deselect Module' : 'Select Module'}
                    </button>
                  </div>

                  <div className="p-3 grid grid-cols-1 sm:grid-cols-2 gap-2">
                    {permsInCat.map((p) => {
                      const isChecked = rolePermissionsDraft.includes(p.code);
                      return (
                        <div
                          key={p.code}
                          onClick={() => handleTogglePermission(p.code)}
                          className={`p-2.5 rounded-md border transition cursor-pointer flex items-start gap-2.5 ${
                            isChecked
                              ? 'bg-purple-50 dark:bg-purple-950/25 border-purple-300 dark:border-purple-500/60'
                              : 'bg-white dark:bg-slate-900/40 border-slate-200 dark:border-slate-800 hover:border-purple-300 dark:hover:border-slate-700'
                          }`}
                        >
                          <div className="mt-0.5 text-purple-600 dark:text-purple-400">
                            {isChecked ? (
                              <CheckSquare className="w-4 h-4 text-emerald-600 dark:text-emerald-400" />
                            ) : (
                              <Square className="w-4 h-4 text-slate-400" />
                            )}
                          </div>
                          <div>
                            <div className="flex items-center gap-1.5">
                              <span className="text-xs font-bold text-slate-900 dark:text-white leading-tight">
                                {p.name}
                              </span>
                            </div>
                            <span className="text-[10px] font-mono text-purple-700 dark:text-purple-400 block mt-0.5">
                              {p.code}
                            </span>
                            <p className="text-[11px] text-slate-600 dark:text-slate-400 mt-1 leading-snug">
                              {p.description}
                            </p>
                          </div>
                        </div>
                      );
                    })}
                  </div>
                </div>
              );
            })}
          </div>

          {/* Action buttons */}
          <div className="flex justify-end gap-3 pt-3 border-t border-slate-200 dark:border-slate-800">
            <button
              type="button"
              onClick={() => setIsRolePermModalOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 text-xs font-semibold rounded-md transition border border-slate-300 cursor-pointer"
            >
              Cancel
            </button>
            <button
              type="button"
              onClick={handleSaveRolePrivileges}
              className="px-5 py-2 bg-purple-600 hover:bg-purple-500 text-white text-xs font-bold rounded-md shadow-md transition cursor-pointer"
            >
              Save Privileges
            </button>
          </div>
        </div>
      </Modal>

      {/* CREATE CUSTOM ROLE MODAL */}
      <Modal
        isOpen={isCreateRoleOpen}
        onClose={() => setIsCreateRoleOpen(false)}
        title="Create Custom Security Role"
        subtitle="Define custom role name, scope, and initial permissions"
      >
        <form onSubmit={handleCreateRoleSubmit} className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 border border-rose-300 text-rose-800 text-xs rounded-md">
              {formError}
            </div>
          )}

          <div>
            <label className="block text-xs font-bold text-slate-700 uppercase tracking-wider mb-1">
              Role Name *
            </label>
            <input
              type="text"
              required
              placeholder="e.g. VIP Reception Officer"
              value={newRoleData.name}
              onChange={(e) => setNewRoleData({ ...newRoleData, name: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-md p-2.5 text-xs text-slate-900 focus:border-emerald-500 focus:outline-none"
            />
          </div>

          <div>
            <label className="block text-xs font-bold text-slate-700 uppercase tracking-wider mb-1">
              Description / Responsibilities
            </label>
            <input
              type="text"
              placeholder="e.g. Handles civilian VIP visitor clearance and gate pass issuing"
              value={newRoleData.description}
              onChange={(e) => setNewRoleData({ ...newRoleData, description: e.target.value })}
              className="w-full bg-white border border-slate-300 rounded-md p-2.5 text-xs text-slate-900 focus:border-emerald-500 focus:outline-none"
            />
          </div>

          <div>
            <label className="block text-xs font-bold text-slate-700 uppercase tracking-wider mb-2">
              Select Initial Module Privileges ({newRoleData.permissions.length} selected)
            </label>
            <div className="max-h-60 overflow-y-auto space-y-2 bg-white border border-slate-200 p-2 rounded-lg">
              {allPermissions.map((p) => {
                const isSelected = newRoleData.permissions.includes(p.code);
                return (
                  <div
                    key={p.code}
                    onClick={() => {
                      setNewRoleData({
                        ...newRoleData,
                        permissions: isSelected
                          ? newRoleData.permissions.filter((c) => c !== p.code)
                          : [...newRoleData.permissions, p.code],
                      });
                    }}
                    className={`p-2 rounded-md border transition cursor-pointer flex items-center justify-between text-xs ${
                      isSelected
                        ? 'bg-emerald-50 border-emerald-300 text-emerald-900'
                        : 'bg-white border-slate-200 text-slate-700 hover:text-slate-900'
                    }`}
                  >
                    <div>
                      <span className="font-bold">{p.name}</span>
                      <span className="text-[10px] text-slate-500 block font-mono">
                        {p.category} • {p.code}
                      </span>
                    </div>
                    {isSelected ? (
                      <CheckSquare className="w-4 h-4 text-emerald-600" />
                    ) : (
                      <Square className="w-4 h-4 text-slate-400" />
                    )}
                  </div>
                );
              })}
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-3 border-t border-slate-200">
            <button
              type="button"
              onClick={() => setIsCreateRoleOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 text-xs font-semibold rounded-md transition border border-slate-300 cursor-pointer"
            >
              Cancel
            </button>
            <button
              type="submit"
              className="px-5 py-2 bg-emerald-600 hover:bg-emerald-500 text-white text-xs font-bold rounded-md shadow-md transition cursor-pointer uppercase"
            >
              Create Role
            </button>
          </div>
        </form>
      </Modal>

      {/* CREATE USER MODAL */}
      <Modal
        isOpen={isCreateOpen}
        onClose={() => setIsCreateOpen(false)}
        title="Add System Operator"
        subtitle="Create operator account and assign military system role"
      >
        <form onSubmit={handleCreateUserSubmit} className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 dark:bg-rose-950/80 border border-rose-300 dark:border-rose-800 rounded-md text-rose-800 dark:text-rose-300 text-xs">
              {formError}
            </div>
          )}

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Username *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. guard_operator"
                value={createData.username}
                onChange={(e) => setCreateData({ ...createData, username: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-md p-2.5 text-xs text-slate-900 dark:text-white font-mono focus:border-purple-500 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Full Name *
              </label>
              <input
                type="text"
                required
                placeholder="e.g. Subedar Major Gurpreet Singh"
                value={createData.fullName}
                onChange={(e) => setCreateData({ ...createData, fullName: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-md p-2.5 text-xs text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Assigned Role *
              </label>
              <select
                value={createData.role}
                onChange={(e) => setCreateData({ ...createData, role: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-md p-2.5 text-xs text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
              >
                {roles.map((r) => (
                  <option key={r.name} value={r.name}>
                    {r.name}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Initial Password *
              </label>
              <input
                type="password"
                required
                placeholder="Min 6 chars, uppercase & special"
                value={createData.password}
                onChange={(e) => setCreateData({ ...createData, password: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-md p-2.5 text-xs text-slate-900 dark:text-white font-mono focus:border-purple-500 focus:outline-none"
              />
            </div>

            <div className="col-span-2">
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Official Email (Optional)
              </label>
              <input
                type="email"
                placeholder="e.g. gurpreet.singh@vmfram.mil"
                value={createData.email}
                onChange={(e) => setCreateData({ ...createData, email: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-md p-2.5 text-xs text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
              />
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-3 border-t border-slate-200">
            <button
              type="button"
              onClick={() => setIsCreateOpen(false)}
              className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 text-xs font-semibold rounded-md transition border border-slate-300 cursor-pointer"
            >
              Cancel
            </button>
            <button
              type="submit"
              className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-md shadow-md transition cursor-pointer uppercase"
            >
              Create Account
            </button>
          </div>
        </form>
      </Modal>

      {/* EDIT USER MODAL */}
      <Modal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title={`Edit Operator: ${selectedUser?.username}`}
        subtitle="Update operator credentials, system role, and access state"
      >
        <form onSubmit={handleEditUserSubmit} className="space-y-4">
          {formError && (
            <div className="p-3 bg-rose-50 dark:bg-rose-950/80 border border-rose-300 dark:border-rose-800 rounded-md text-rose-800 dark:text-rose-300 text-xs">
              {formError}
            </div>
          )}

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Full Name *
              </label>
              <input
                type="text"
                required
                value={editData.fullName}
                onChange={(e) => setEditData({ ...editData, fullName: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-md p-2.5 text-xs text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Official Email
              </label>
              <input
                type="email"
                value={editData.email}
                onChange={(e) => setEditData({ ...editData, email: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-md p-2.5 text-xs text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Assigned Role *
              </label>
              <select
                value={editData.role}
                onChange={(e) => setEditData({ ...editData, role: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-md p-2.5 text-xs text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none"
              >
                {roles.map((r) => (
                  <option key={r.name} value={r.name}>
                    {r.name}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-1">
                Account Status *
              </label>
              <select
                value={editData.isActive ? 'true' : 'false'}
                onChange={(e) =>
                  setEditData({ ...editData, isActive: e.target.value === 'true' })
                }
                disabled={selectedUser?.username === 'admin'}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-md p-2.5 text-xs text-slate-900 dark:text-white focus:border-purple-500 focus:outline-none disabled:opacity-50"
              >
                <option value="true">Active (Access Allowed)</option>
                <option value="false">Disabled (Revoked Access)</option>
              </select>
            </div>

            <div className="col-span-2 pt-2 border-t border-slate-200 dark:border-slate-800">
              <label className="block text-xs font-bold text-amber-700 dark:text-amber-400 uppercase tracking-wider mb-1 flex items-center gap-1.5">
                <Key className="w-3.5 h-3.5" />
                Reset Password (Optional — Leave blank to keep current)
              </label>
              <input
                type="password"
                placeholder="Enter new password (min 6 chars, uppercase, lowercase, special char)"
                value={editData.newPassword}
                onChange={(e) => setEditData({ ...editData, newPassword: e.target.value })}
                className="w-full bg-white dark:bg-slate-900 border border-slate-300 dark:border-slate-700 rounded-md p-2.5 text-xs text-slate-900 dark:text-white font-mono focus:border-amber-500 focus:outline-none"
              />
            </div>
          </div>

          <div className="flex items-center justify-between pt-4 border-t border-slate-200 dark:border-slate-800">
            {selectedUser?.username !== 'admin' ? (
              <div>
                {!isConfirmingDelete ? (
                  <button
                    type="button"
                    onClick={() => setIsConfirmingDelete(true)}
                    className="flex items-center gap-1.5 px-3 py-1.5 bg-rose-50 hover:bg-rose-100 dark:bg-rose-950/40 dark:hover:bg-rose-950 text-rose-700 dark:text-rose-400 border border-rose-300 dark:border-rose-800 text-xs font-bold rounded-md transition cursor-pointer"
                  >
                    <Trash2 className="w-3.5 h-3.5" /> Delete User
                  </button>
                ) : (
                  <div className="flex items-center gap-2">
                    <span className="text-xs text-rose-700 dark:text-rose-400 font-bold">Confirm delete?</span>
                    <button
                      type="button"
                      onClick={handleDeleteUser}
                      className="px-2.5 py-1 bg-rose-600 hover:bg-rose-700 text-white text-xs font-bold rounded-md cursor-pointer"
                    >
                      Yes, Delete
                    </button>
                    <button
                      type="button"
                      onClick={() => setIsConfirmingDelete(false)}
                      className="px-2.5 py-1 bg-white hover:bg-slate-50 text-slate-700 text-xs rounded-md border border-slate-300 cursor-pointer"
                    >
                      Cancel
                    </button>
                  </div>
                )}
              </div>
            ) : (
              <span className="text-[11px] text-slate-500 font-mono">
                🛡️ Root administrator account protected
              </span>
            )}

            <div className="flex gap-3">
              <button
                type="button"
                onClick={() => setIsEditOpen(false)}
                className="px-4 py-2 bg-white hover:bg-purple-50 text-slate-700 text-xs font-semibold rounded-md transition border border-slate-300 cursor-pointer"
              >
                Cancel
              </button>
              <button
                type="submit"
                className="px-5 py-2 bg-purple-600 hover:bg-purple-700 text-white text-xs font-bold rounded-md shadow-md transition cursor-pointer uppercase"
              >
                Save Changes
              </button>
            </div>
          </div>
        </form>
      </Modal>
    </div>
  );
};
