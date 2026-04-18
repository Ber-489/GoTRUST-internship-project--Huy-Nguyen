import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';
import { ThemeProvider } from 'next-themes';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { Toaster } from '@/components/ui/sonner';
import './index.css';
import App from './App';
import { TooltipProvider } from './components/ui/tooltip';
import '@/services/interceptors';
import { AcademicYearProvider } from '@/contexts/academic-year-context';
import { GlobalSearchProvider } from '@/contexts/global-search-context';
import { BranchScopeProvider } from '@/contexts/branch-scope-context';


// React Query client for caching and request deduping.
const queryClient = new QueryClient();

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <ThemeProvider attribute="class" defaultTheme="light" enableSystem>
      <QueryClientProvider client={queryClient}>
        <BrowserRouter>
          <AcademicYearProvider>
            <GlobalSearchProvider>
              <BranchScopeProvider>
                <TooltipProvider>
                  <App />
                </TooltipProvider>
              </BranchScopeProvider>
            </GlobalSearchProvider>
          </AcademicYearProvider>
        </BrowserRouter>
        <Toaster richColors />
      </QueryClientProvider>
    </ThemeProvider>
  </StrictMode>,
);
