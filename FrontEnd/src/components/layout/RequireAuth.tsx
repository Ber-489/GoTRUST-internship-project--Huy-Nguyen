import type { PropsWithChildren } from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import { getAccessToken } from '@/shared/auth/token';

/**
 * Simple route guard.
 * If no token is present, redirect to /login and preserve "from" location.
 */
export function RequireAuth({ children }: PropsWithChildren) {
  const token = getAccessToken();
  const location = useLocation();

  if (!token) {
    return <Navigate to="/login" replace state={{ from: location.pathname }} />;
  }

  return children;
}

