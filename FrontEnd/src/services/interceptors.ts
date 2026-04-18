import type { AxiosError, InternalAxiosRequestConfig } from 'axios';
import axiosClient from './axiosClient';
import { getRefreshToken, saveTokens, clearTokens } from '@/shared/auth/token';
import { clearAuthUser } from '@/shared/auth/user';

/**
 * Response interceptor for axiosClient.
 * - Automatically calls POST /api/auth/refresh-token when a 401 is returned.
 * - Retries the original request with the new access token.
 * - If refresh fails, clears all tokens and redirects to /login.
 */

let isRefreshing = false;
let failedQueue: Array<{ resolve: (token: string) => void; reject: (err: unknown) => void }> = [];
export const SESSION_EXPIRED_MESSAGE = 'Đã hết phiên đăng nhập, vui lòng đăng nhập lại';
export const SESSION_EXPIRED_MESSAGE_KEY = 'edupay.sessionExpiredMessage';

function processQueue(error: unknown, token: string | null) {
  failedQueue.forEach((prom) => {
    if (error) {
      prom.reject(error);
    } else {
      prom.resolve(token as string);
    }
  });
  failedQueue = [];
}

function forceLogoutWithMessage(): void {
  sessionStorage.setItem(SESSION_EXPIRED_MESSAGE_KEY, SESSION_EXPIRED_MESSAGE);
  clearTokens();
  clearAuthUser();
  window.location.href = '/login';
}

axiosClient.interceptors.response.use(
  (response) => response,
  async (error: AxiosError) => {
    const originalRequest = error.config as InternalAxiosRequestConfig & { _retry?: boolean };
    const requestUrl = originalRequest?.url ?? '';
    const isRefreshRequest = requestUrl.includes('/auth/refresh-token');

    if (error.response?.status === 401 && !originalRequest._retry && !isRefreshRequest) {
      if (isRefreshing) {
        return new Promise((resolve, reject) => {
          failedQueue.push({ resolve, reject });
        }).then((token) => {
          originalRequest.headers.Authorization = `Bearer ${token}`;
          return axiosClient(originalRequest);
        });
      }

      originalRequest._retry = true;
      isRefreshing = true;

      const refreshToken = getRefreshToken();

      if (!refreshToken) {
        forceLogoutWithMessage();
        return Promise.reject(error);
      }

      try {
        const res = await axiosClient.post<{ accessToken: string; refreshToken: string }>(
          '/auth/refresh-token',
          {
          refreshToken,
          },
        );
        const newToken = res.data.accessToken;
        saveTokens(newToken, res.data.refreshToken);
        processQueue(null, newToken);
        originalRequest.headers.Authorization = `Bearer ${newToken}`;
        return axiosClient(originalRequest);
      } catch (refreshError) {
        processQueue(refreshError, null);
        forceLogoutWithMessage();
        return Promise.reject(refreshError);
      } finally {
        isRefreshing = false;
      }
    }

    return Promise.reject(error);
  },
);
