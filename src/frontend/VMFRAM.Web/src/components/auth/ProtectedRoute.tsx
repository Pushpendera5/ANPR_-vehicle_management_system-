import React from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import { Activity } from 'lucide-react';

interface ProtectedRouteProps {
  children?: React.ReactNode;
}

export const ProtectedRoute: React.FC<ProtectedRouteProps> = ({ children }) => {
  const { isAuthenticated, isLoading } = useAuth();
  const location = useLocation();

  if (isLoading) {
    return (
      <div className="min-h-screen bg-[#fbf7f0] flex flex-col items-center justify-center text-slate-800">
        <Activity className="w-8 h-8 text-purple-700 animate-spin mb-3" />
        <span className="text-xs font-mono font-bold tracking-wider text-purple-700">
          VALIDATING DEFENCE SECURITY CLEARANCE...
        </span>
      </div>
    );
  }

  if (!isAuthenticated) {
    return <Navigate to="/login" state={{ from: location }} replace />;
  }

  return <>{children}</>;
};
