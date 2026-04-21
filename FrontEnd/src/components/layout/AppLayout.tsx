import { Outlet } from 'react-router-dom';
import { Sidebar } from '@/components/layout/Sidebar';
import { Topbar } from '@/components/layout/Topbar';

/**
 * Home layout from requirement:
 * - Left: fixed-width sidebar
 * - Right: flexible area with sticky topbar + routed content
 */
export function AppLayout() {
  return (
    <div className="h-[100dvh] overflow-x-auto overflow-y-hidden bg-gray-120">
      <div className="mx-auto flex h-full min-h-0 w-full min-w-[1280px]">
        <aside className="flex h-full min-h-0 shrink-0">
          <Sidebar />
        </aside>

        <main className="flex min-h-0 min-w-[1024px] flex-1 flex-col overflow-hidden bg-gray-50">
          <div className="z-10 shrink-0 border-b bg-white">
            <Topbar />
          </div>
          <div className="min-h-0 flex-1 overflow-y-auto overflow-x-auto bg-gray-50 p-6">
            <Outlet />
          </div>
        </main>
      </div>
    </div>
  );
}

