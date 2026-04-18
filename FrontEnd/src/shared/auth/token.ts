/**
 * Token storage supports both:
 * - localStorage when user checks "Ghi nhớ đăng nhập"
 * - sessionStorage when user logs in for the current browser session only
 */
const ACCESS_TOKEN_KEY = 'edupay.accessToken';
const REFRESH_TOKEN_KEY = 'edupay.refreshToken';

function getStoredValue(key: string): string | null {
  return localStorage.getItem(key) ?? sessionStorage.getItem(key);
}

function clearStoredValue(key: string): void {
  localStorage.removeItem(key);
  sessionStorage.removeItem(key);
}

function getStorage(rememberMe: boolean): Storage {
  return rememberMe ? localStorage : sessionStorage;
}

/** Get stored access token */
export function getAccessToken(): string | null {
  return getStoredValue(ACCESS_TOKEN_KEY);
}

/** Legacy helper: always writes access token to localStorage. Prefer saveTokens(). */
export function setAccessToken(token: string): void {
  clearStoredValue(ACCESS_TOKEN_KEY);
  localStorage.setItem(ACCESS_TOKEN_KEY, token);
}

/** Clear access token only */
export function clearAccessToken(): void {
  clearStoredValue(ACCESS_TOKEN_KEY);
}

/** Save both access and refresh tokens */
export function saveTokens(
  accessToken: string,
  refreshToken: string | null,
  rememberMe = true,
): void {
  clearTokens();
  const storage = getStorage(rememberMe);
  storage.setItem(ACCESS_TOKEN_KEY, accessToken);
  if (refreshToken) {
    storage.setItem(REFRESH_TOKEN_KEY, refreshToken);
  }
}

/** Clear all tokens (on logout) */
export function clearTokens(): void {
  clearStoredValue(ACCESS_TOKEN_KEY);
  clearStoredValue(REFRESH_TOKEN_KEY);
}

/** Get refresh token */
export function getRefreshToken(): string | null {
  return getStoredValue(REFRESH_TOKEN_KEY);
}
