import axios from 'axios';
import { getAccessToken } from '@/shared/auth/token';

/**
 * Central Axios instance (axiosClient).
 * - baseURL is relative so Vite proxy can forward /api -> backend.
 * - Authorization header is injected automatically if access token exists.
 */
const axiosClient = axios.create({
  baseURL: '/api',
  timeout: 15_000,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Request interceptor: attach Bearer token
axiosClient.interceptors.request.use((config) => {
  const token = getAccessToken();
  if (token) {
    config.headers = config.headers ?? {};
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export default axiosClient;
