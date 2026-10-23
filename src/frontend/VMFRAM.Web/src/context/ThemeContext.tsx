import React, { createContext, useContext, useState, useEffect } from 'react';

type Theme = 'light' | 'dark';

interface ThemeContextType {
  theme: Theme;
  toggleTheme: () => void;
  setTheme: (t: Theme) => void;
}

const ThemeContext = createContext<ThemeContextType>({
  theme: 'light',
  toggleTheme: () => {},
  setTheme: () => {},
});

export const ThemeProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  // Always default to 'light' clean theme
  const [theme, setThemeState] = useState<Theme>('light');

  const applyTheme = (t: Theme) => {
    const root = document.documentElement;
    const body = document.body;

    if (t === 'light') {
      root.classList.remove('dark');
      root.classList.add('light');
      body.classList.remove('dark-theme');
      body.classList.add('light-theme');
    } else {
      root.classList.remove('light');
      root.classList.add('dark');
      body.classList.remove('light-theme');
      body.classList.add('dark-theme');
    }
  };

  useEffect(() => {
    applyTheme(theme);
    localStorage.setItem('vmfram_theme', theme);
  }, [theme]);

  const toggleTheme = () => {
    setThemeState((prev) => (prev === 'light' ? 'dark' : 'light'));
  };

  const setTheme = (t: Theme) => {
    setThemeState(t);
  };

  return (
    <ThemeContext.Provider value={{ theme, toggleTheme, setTheme }}>
      {children}
    </ThemeContext.Provider>
  );
};

export const useTheme = () => useContext(ThemeContext);
