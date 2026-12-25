import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  testDir: '.',
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  retries: process.env.CI ? 2 : 0,
  workers: process.env.CI ? 1 : undefined,
  reporter: 'line',
  use: {
    baseURL: 'http://localhost:5046',
    trace: 'on-first-retry',
  },
  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
    {
      name: 'webkit',
      use: { ...devices['Desktop Safari'] },
    },
    {
      name: 'firefox',
      use: { ...devices['Desktop Firefox'] },
    },
  ],
  webServer: {
    command: 'ApiBaseUrl="https://dev-rallyingislife-api.azurewebsites.net" ClientID="dummy" TenantID="dummy" ClientSecret="dummy" dotnet run --urls "http://localhost:5046"',
    url: 'http://localhost:5046',
    reuseExistingServer: !process.env.CI,
    timeout: 120000,
  },
});