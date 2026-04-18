import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';

const STORAGE_KEY = 'selected_academic_year_id';

type AcademicYearContextValue = {
  selectedAcademicYearId: string | null;
  setSelectedAcademicYearId: (value: string | null) => void;
};

const AcademicYearContext = createContext<AcademicYearContextValue | undefined>(undefined);

export function AcademicYearProvider({ children }: { children: ReactNode }) {
  const [selectedAcademicYearId, setSelectedAcademicYearIdState] = useState<string | null>(() => {
    return localStorage.getItem(STORAGE_KEY);
  });

  useEffect(() => {
    if (selectedAcademicYearId) {
      localStorage.setItem(STORAGE_KEY, selectedAcademicYearId);
      return;
    }

    localStorage.removeItem(STORAGE_KEY);
  }, [selectedAcademicYearId]);

  const value = useMemo(
    () => ({
      selectedAcademicYearId,
      setSelectedAcademicYearId: setSelectedAcademicYearIdState,
    }),
    [selectedAcademicYearId],
  );

  return <AcademicYearContext.Provider value={value}>{children}</AcademicYearContext.Provider>;
}

export function useAcademicYear() {
  const context = useContext(AcademicYearContext);
  if (!context) {
    throw new Error('useAcademicYear must be used within AcademicYearProvider');
  }
  return context;
}
