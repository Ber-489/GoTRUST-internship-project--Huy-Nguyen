import { createContext, useContext, useMemo, useState, type ReactNode } from 'react';

type GlobalSearchContextValue = {
  globalSearch: string;
  setGlobalSearch: (value: string) => void;
};

const GlobalSearchContext = createContext<GlobalSearchContextValue | undefined>(undefined);

export function GlobalSearchProvider({ children }: { children: ReactNode }) {
  const [globalSearch, setGlobalSearch] = useState('');

  const value = useMemo(
    () => ({
      globalSearch,
      setGlobalSearch,
    }),
    [globalSearch],
  );

  return <GlobalSearchContext.Provider value={value}>{children}</GlobalSearchContext.Provider>;
}

export function useGlobalSearch() {
  const context = useContext(GlobalSearchContext);
  if (!context) {
    throw new Error('useGlobalSearch must be used within GlobalSearchProvider');
  }
  return context;
}
