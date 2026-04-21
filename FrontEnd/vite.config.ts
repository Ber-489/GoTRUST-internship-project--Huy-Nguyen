import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import path from 'node:path';

const DEV_CSP =
  "default-src 'self' http: https: data: blob:; script-src 'self' 'unsafe-inline' 'unsafe-eval' http: https:; style-src 'self' 'unsafe-inline' http: https:; img-src 'self' data: blob: http: https:; font-src 'self' data: http: https:; connect-src 'self' ws: wss: http: https:; frame-src 'self' blob: http: https:;";

// https://vite.dev/config/
export default defineConfig({
  // Keep this file small and explicit: alias + dev proxy for local API.
  plugins: [
    react(),
    {
      name: 'dev-csp-header',
      configureServer(server) {
        server.middlewares.use((_req, res, next) => {
          res.setHeader('Content-Security-Policy', DEV_CSP);
          next();
        });
      },
    },
  ],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
    },
  },
  server: {
    // Frontend runs on 5173; backend runs on 5062 from the current launch profile.
    // DevExpress Web Document Viewer relies on runtime code generation in dev,
    // so we allow unsafe-eval only for local development server responses.
    headers: {
      'Content-Security-Policy': DEV_CSP,
    },
    proxy: {
      '/api': {
        target: 'http://localhost:5062',
        changeOrigin: true,
      },
      // DevExpress Web Document Viewer: gọi cùng origin với Vite để tránh lệch CORS/cookie.
      '/DXXRDV': {
        target: 'http://localhost:5062',
        changeOrigin: true,
      },
    },
  },
});
