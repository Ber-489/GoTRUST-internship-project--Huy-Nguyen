/**
 * shared/api/http.ts
 * Re-exports the central axiosClient as `http` so existing imports like
 * `import { http } from '@/shared/api/http'` continue to work.
 * The actual axios setup lives in services/axiosClient.ts.
 */
export { default as http } from '@/services/axiosClient';
