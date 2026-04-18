/**
 * Store minimal user profile returned from backend login.
 * This is used for showing the user name in Topbar.
 */
export type AuthUser = {
  id: string;
  fullName: string;
  email: string;
  role: string;
  phoneNumber?: string | null;
  isActive?: boolean;
};

const USER_KEY = 'edupay.user';

export function getAuthUser(): AuthUser | null {
  const raw = localStorage.getItem(USER_KEY) ?? sessionStorage.getItem(USER_KEY);
  if (!raw) return null;
  try {
    return JSON.parse(raw) as AuthUser;
  } catch {
    return null;
  }
}

export function setAuthUser(user: AuthUser, rememberMe = true): void {
  clearAuthUser();
  const storage = rememberMe ? localStorage : sessionStorage;
  storage.setItem(USER_KEY, JSON.stringify(user));
}

export function clearAuthUser(): void {
  localStorage.removeItem(USER_KEY);
  sessionStorage.removeItem(USER_KEY);
}
