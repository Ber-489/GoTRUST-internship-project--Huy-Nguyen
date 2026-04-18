import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';

const STORAGE_KEY = 'selected_branch_scope_id';

type BranchScopeContextValue = {
  selectedBranchId: string;
  setSelectedBranchId: (value: string) => void;
};

const BranchScopeContext = createContext<BranchScopeContextValue | undefined>(undefined);

export function BranchScopeProvider({ children }: { children: ReactNode }) {
  const [selectedBranchId, setSelectedBranchIdState] = useState<string>(() => {
    const stored = localStorage.getItem(STORAGE_KEY);
    return stored === 'all' ? '' : (stored ?? '');
  });

  useEffect(() => {
    localStorage.setItem(STORAGE_KEY, selectedBranchId);
  }, [selectedBranchId]);

  const value = useMemo(
    () => ({
      selectedBranchId,
      setSelectedBranchId: setSelectedBranchIdState,
    }),
    [selectedBranchId],
  );

  return <BranchScopeContext.Provider value={value}>{children}</BranchScopeContext.Provider>;
}

export function useBranchScope() {
  const context = useContext(BranchScopeContext);
  if (!context) {
    throw new Error('useBranchScope must be used within BranchScopeProvider');
  }
  return context;
}
