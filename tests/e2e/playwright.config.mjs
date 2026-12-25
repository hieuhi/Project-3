import { defineConfig } from '@playwright/test';

const useAutoServers = process.env.E2E_AUTO_SERVERS === '1';
const apiUrl = process.env.E2E_API_URL || 'http://localhost:5186';

export default defineConfig({
  testDir: './tests',
  timeout: 30000,
  retries: process.env.CI ? 1 : 0,
  use: {
    headless: true,
    viewport: { width: 1280, height: 800 },
    actionTimeout: 10000,
    screenshot: 'only-on-failure',
    trace: 'retain-on-failure',
  },
  reporter: [['list'], ['html', { open: 'never' }]],
  ...(useAutoServers
    ? {
        webServer: [
          {
            command: 'npm run dev',
            cwd: '../../client',
            url: 'http://localhost:5173',
            reuseExistingServer: !process.env.CI,
            timeout: 60000,
            env: {
              ...process.env,
              VITE_API_BASE_URL: apiUrl,
            },
          },
          {
            command: 'npm run dev',
            cwd: '../../admin',
            url: 'http://localhost:5174',
            reuseExistingServer: !process.env.CI,
            timeout: 60000,
            env: {
              ...process.env,
              VITE_API_BASE_URL: apiUrl,
            },
          },
        ],
      }
    : {}),
});
