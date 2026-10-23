import React, { useState } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import { Lock, User, Eye, EyeOff, AlertTriangle, ArrowRight, Check, ShieldCheck } from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import patrioticBg from '../assets/Patriotic Soldier Among Misty Mountains.png';

export const LoginPage: React.FC = () => {
  const navigate = useNavigate();
  const location = useLocation();
  const { login } = useAuth();

  const [rememberUser, setRememberUser] = useState<boolean>(() => {
    return typeof window !== 'undefined' && (localStorage.getItem('vmfram_remember_user') === 'true' || localStorage.getItem('vmfram_save_password') === 'true');
  });

  const [username, setUsername] = useState<string>(() => {
    if (typeof window !== 'undefined') {
      return localStorage.getItem('vmfram_saved_username') || '';
    }
    return '';
  });

  const [password, setPassword] = useState<string>('');

  const [showPassword, setShowPassword] = useState(false);
  const [errorMessage, setErrorMessage] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  const from = (location.state as any)?.from?.pathname || '/';

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrorMessage('');

    if (!username.trim() || !password) {
      setErrorMessage('Please enter both Username and Password.');
      return;
    }

    setIsSubmitting(true);
    try {
      const result = await login(username.trim(), password);
      if (result.success) {
        // Save or clear remembered username
        if (rememberUser) {
          localStorage.setItem('vmfram_remember_user', 'true');
          localStorage.setItem('vmfram_saved_username', username.trim());
        } else {
          localStorage.removeItem('vmfram_remember_user');
          localStorage.removeItem('vmfram_saved_username');
        }
        // Purge any legacy plaintext saved password
        localStorage.removeItem('vmfram_saved_password');
        localStorage.removeItem('vmfram_save_password');

        navigate(from, { replace: true });
      } else {
        setErrorMessage(result.message || 'Authentication failed. Invalid credentials.');
      }
    } catch {
      setErrorMessage('Failed to connect to authentication server.');
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="min-h-screen w-full flex flex-col lg:flex-row select-none relative" style={{ background: '#f5f0e8' }}>

      {/* Full-Screen Background: Patriotic Soldier Among Misty Mountains */}
      <img
        src={patrioticBg}
        alt="Indian Army Patriotic Soldier Among Misty Mountains"
        className="absolute inset-0 w-full h-full object-cover object-left pointer-events-none select-none z-0"
      />

      {/* Top Tricolor Accent Line */}
      <div className="absolute top-0 left-0 right-0 z-20">
        <div className="h-1 w-full bg-gradient-to-r from-[#FF9933] via-white to-[#138808]" />
      </div>

      {/* ============================================ */}
      {/* LEFT HALF: Clean Artwork Display Space       */}
      {/* ============================================ */}
      <div className="relative w-full lg:w-[55%] min-h-[200px] lg:min-h-screen z-1" />

      {/* ================================================ */}
      {/* RIGHT HALF: Fully Transparent Login Panel       */}
      {/* ================================================ */}
      <div className="w-full lg:w-[45%] flex items-center justify-center p-6 sm:p-10 lg:p-14 relative z-10">

        {/* 100% Transparent Container (Zero Box, Zero Background, Zero Border) */}
        <div className="w-full max-w-[380px] relative z-10">
          {/* Indian Army Emblem & Branding Section */}
          <div className="text-center mb-8">
            <div className="flex justify-center mb-3">
              <svg viewBox="0 0 120 100" width="95" height="80" className="mx-auto" xmlns="http://www.w3.org/2000/svg">
                <text x="60" y="28" textAnchor="middle" fontSize="24" fill="#4a3b1a">⚙</text>
                <line x1="22" y1="75" x2="98" y2="35" stroke="#4a3b1a" strokeWidth="2.5" strokeLinecap="round" />
                <line x1="22" y1="35" x2="98" y2="75" stroke="#4a3b1a" strokeWidth="2.5" strokeLinecap="round" />
                <circle cx="22" cy="75" r="3" fill="#4a3b1a" />
                <circle cx="98" cy="75" r="3" fill="#4a3b1a" />
                <circle cx="22" cy="35" r="3" fill="#4a3b1a" />
                <circle cx="98" cy="35" r="3" fill="#4a3b1a" />
                <circle cx="60" cy="55" r="14" fill="none" stroke="#4a3b1a" strokeWidth="2" />
                <text x="60" y="61" textAnchor="middle" fontSize="16" fill="#4a3b1a" fontWeight="bold">★</text>
              </svg>
            </div>

            <h2 className="text-2xl sm:text-3xl font-black tracking-[0.28em] uppercase" style={{ color: '#253526' }}>
              INDIAN ARMY
            </h2>
            <div className="flex items-center justify-center gap-3 mt-2">
              <div className="h-px w-8 rounded-full" style={{ background: 'rgba(74, 59, 26, 0.45)' }} />
              <p className="text-[11px] font-bold tracking-[0.24em] uppercase" style={{ color: '#4d5d4e' }}>
                NATION &nbsp;|&nbsp; HONOUR &nbsp;|&nbsp; COURAGE
              </p>
              <div className="h-px w-8 rounded-full" style={{ background: 'rgba(74, 59, 26, 0.45)' }} />
            </div>
          </div>

          {/* Error Alert */}
          {errorMessage && (
            <div className="mb-4 p-3.5 bg-red-500/10 backdrop-blur-sm border border-red-300/60 text-xs flex items-center gap-2.5 font-medium rounded-xl text-red-800 shadow-sm">
              <AlertTriangle className="w-4 h-4 shrink-0 text-red-600" />
              <span>{errorMessage}</span>
            </div>
          )}

          {/* Login Form */}
          <form onSubmit={handleSubmit} className="space-y-4">
            {/* Global style to prevent browser autofill from making inputs white */}
            <style>{`
              input:-webkit-autofill,
              input:-webkit-autofill:hover, 
              input:-webkit-autofill:focus, 
              input:-webkit-autofill:active {
                -webkit-text-fill-color: #1a241b !important;
                transition: background-color 99999s ease-in-out 0s;
                background-color: transparent !important;
              }
            `}</style>

            {/* Username */}
            <div className="relative">
              <div className="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none text-stone-600">
                <User className="w-[18px] h-[18px]" />
              </div>
              <input
                type="text"
                required
                value={username}
                onChange={(e) => setUsername(e.target.value)}
                placeholder="Username"
                className="w-full pl-12 pr-4 py-3.5 text-sm font-semibold rounded-xl focus:outline-none transition-all duration-200 placeholder:text-stone-500 bg-transparent"
                style={{
                  background: 'transparent',
                  backgroundColor: 'transparent',
                  border: '1.5px solid rgba(45, 60, 45, 0.35)',
                  color: '#1a241b',
                }}
                onFocus={(e) => {
                  e.target.style.borderColor = '#2d5a27';
                  e.target.style.background = 'transparent';
                  e.target.style.backgroundColor = 'transparent';
                  e.target.style.boxShadow = '0 0 0 3px rgba(45, 90, 39, 0.12)';
                }}
                onBlur={(e) => {
                  e.target.style.borderColor = 'rgba(45, 60, 45, 0.35)';
                  e.target.style.background = 'transparent';
                  e.target.style.backgroundColor = 'transparent';
                  e.target.style.boxShadow = 'none';
                }}
              />
            </div>

            {/* Password */}
            <div className="relative">
              <div className="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none text-stone-600">
                <Lock className="w-[18px] h-[18px]" />
              </div>
              <input
                type={showPassword ? 'text' : 'password'}
                required
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                placeholder="Password"
                className="w-full pl-12 pr-12 py-3.5 text-sm font-semibold rounded-xl focus:outline-none transition-all duration-200 placeholder:text-stone-500 bg-transparent"
                style={{
                  background: 'transparent',
                  backgroundColor: 'transparent',
                  border: '1.5px solid rgba(45, 60, 45, 0.35)',
                  color: '#1a241b',
                }}
                onFocus={(e) => {
                  e.target.style.borderColor = '#2d5a27';
                  e.target.style.background = 'transparent';
                  e.target.style.backgroundColor = 'transparent';
                  e.target.style.boxShadow = '0 0 0 3px rgba(45, 90, 39, 0.12)';
                }}
                onBlur={(e) => {
                  e.target.style.borderColor = 'rgba(45, 60, 45, 0.35)';
                  e.target.style.background = 'transparent';
                  e.target.style.backgroundColor = 'transparent';
                  e.target.style.boxShadow = 'none';
                }}
              />
              <button
                type="button"
                onClick={() => setShowPassword(!showPassword)}
                className="absolute inset-y-0 right-0 pr-3.5 flex items-center transition text-stone-600 hover:text-stone-900 bg-transparent border-none cursor-pointer"
                tabIndex={-1}
              >
                {showPassword ? <EyeOff className="w-[18px] h-[18px]" /> : <Eye className="w-[18px] h-[18px]" />}
              </button>
            </div>

            {/* Password Save & Security Badge Row */}
            <div className="flex items-center justify-between text-xs pt-1 pb-0.5 select-none">
              <label className="flex items-center gap-2 cursor-pointer group">
                <div className="relative flex items-center">
                  <input
                    type="checkbox"
                    id="savePasswordToggle"
                    checked={rememberUser}
                    onChange={(e) => setRememberUser(e.target.checked)}
                    className="sr-only"
                  />
                  <div
                    className={`w-4 h-4 rounded-md border flex items-center justify-center transition-all ${
                      rememberUser
                        ? 'bg-[#2d5a27] border-[#2d5a27] text-white'
                        : 'bg-transparent border-stone-400 group-hover:border-stone-600'
                    }`}
                  >
                    {rememberUser && <Check className="w-3 h-3 stroke-[3]" />}
                  </div>
                </div>
                <span className="font-bold text-stone-800 group-hover:text-black transition-colors">
                  Remember Username
                </span>
              </label>

              <span className="text-[11px] font-semibold text-stone-600 flex items-center gap-1">
                <ShieldCheck className="w-3.5 h-3.5 text-[#2d5a27]" />
                Encrypted
              </span>
            </div>

            {/* Login Button */}
            <button
              type="submit"
              disabled={isSubmitting}
              className="w-full py-3.5 px-5 text-sm font-bold uppercase tracking-[0.2em] transition-all duration-200 flex items-center justify-center gap-2.5 rounded-xl cursor-pointer border-none disabled:opacity-50 transform hover:-translate-y-0.5 active:translate-y-0"
              style={{
                background: 'linear-gradient(135deg, #244b20 0%, #2d5a27 50%, #3a7233 100%)',
                color: '#ffffff',
                boxShadow: '0 4px 15px rgba(45, 90, 39, 0.35)',
              }}
              onMouseEnter={(e) => {
                e.currentTarget.style.background = 'linear-gradient(135deg, #2d5a27 0%, #387031 50%, #46883d 100%)';
                e.currentTarget.style.boxShadow = '0 6px 20px rgba(45, 90, 39, 0.45)';
              }}
              onMouseLeave={(e) => {
                e.currentTarget.style.background = 'linear-gradient(135deg, #244b20 0%, #2d5a27 50%, #3a7233 100%)';
                e.currentTarget.style.boxShadow = '0 4px 15px rgba(45, 90, 39, 0.35)';
              }}
            >
              {isSubmitting ? (
                <span>Authenticating...</span>
              ) : (
                <>
                  <span>Login</span>
                  <ArrowRight className="w-4 h-4" />
                </>
              )}
            </button>
          </form>

          {/* Bottom Tricolor Strip + Footer */}
          <div className="mt-8 pt-4">
            <div className="h-[2.5px] w-full bg-gradient-to-r from-[#FF9933] via-white to-[#138808] mb-3 rounded-full" />
            <div className="flex items-center justify-between text-[11px] font-semibold" style={{ color: '#4a554a' }}>
              <span>🇮🇳 Government of India • MoD</span>
              <span className="font-mono tracking-wide">VMFRAM v2.4</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
