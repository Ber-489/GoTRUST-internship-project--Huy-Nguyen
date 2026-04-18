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
    <div className="min-h-screen overflow-x-auto bg-gray-120">
      <div className="mx-auto flex min-h-screen w-full min-w-[1280px]">
        <aside className="shrink-0">
          <Sidebar />
        </aside>

        <main className="min-w-[1024px] flex-1 overflow-x-auto bg-gray-50">
          <div className="sticky top-0 z-10 border-b bg-white">
            <Topbar />
          </div>
          <div className="min-h-[calc(100vh-64px)] overflow-x-auto bg-gray-50 p-6">
            <Outlet />
          </div>
        </main>
      </div>
    </div>
  );
}

