import React, { createContext, useContext, useState, useEffect } from 'react';
import { authApi } from '../services/api';

export interface AuthUser {
  username: string;
  fullName: string;
  role: string;
  permissions?: string[];
  token: string;
  expiresAt?: string;
}

interface AuthContextType {
  user: AuthUser | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  hasPermission: (permission: string) => boolean;
  login: (username: string, password: string) => Promise<{ success: boolean; message?: string }>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

const TOKEN_KEY = 'vmfram_token';
const USER_KEY = 'vmfram_user';

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [isLoading, setIsLoading] = useState<boolean>(true);

  useEffect(() => {
    try {
      const storedToken = localStorage.getItem(TOKEN_KEY);
      const storedUser = localStorage.getItem(USER_KEY);
      if (storedToken && storedUser) {
        const parsedUser = JSON.parse(storedUser) as AuthUser;
        // Verify expiry if present
        if (parsedUser.expiresAt) {
          const expTime = new Date(parsedUser.expiresAt).getTime();
          if (Date.now() > expTime) {
            // Expired
            localStorage.removeItem(TOKEN_KEY);
            localStorage.removeItem(USER_KEY);
            setUser(null);
            setIsLoading(false);
            return;
          }
        }
        setUser(parsedUser);
      }
    } catch (err) {
      console.error('Failed to restore authentication state', err);
      localStorage.removeItem(TOKEN_KEY);
      localStorage.removeItem(USER_KEY);
    } finally {
      setIsLoading(false);
    }
  }, []);

  const login = async (username: string, password: string): Promise<{ success: boolean; message?: string }> => {
    try {
      const res = await authApi.login(username, password);
      if (res.success && res.data) {
        const authUser: AuthUser = {
          username: res.data.username,
          fullName: res.data.fullName,
          role: res.data.role,
          permissions: (res.data as any).permissions || [],
          token: res.data.token,
          expiresAt: (res.data as any).expiresAt,
        };
        localStorage.setItem(TOKEN_KEY, res.data.token);
        localStorage.setItem(USER_KEY, JSON.stringify(authUser));
        setUser(authUser);
        return { success: true, message: res.message || 'Login successful' };
      }
      return { success: false, message: res.message || 'Invalid credentials' };
    } catch (err: any) {
      const errorMsg =
        err.response?.data?.message ||
        err.response?.data?.errors?.[0] ||
        'Authentication failed. Please verify your username and password.';
      return { success: false, message: errorMsg };
    }
  };

  const hasPermission = (permission: string): boolean => {
    if (!user) return false;
    if (user.role === 'Super Administrator' || user.permissions?.includes('all')) return true;
    return !!user.permissions?.includes(permission);
  };

  const logout = () => {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    setUser(null);
  };

  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated: !!user,
        isLoading,
        hasPermission,
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = (): AuthContextType => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};
