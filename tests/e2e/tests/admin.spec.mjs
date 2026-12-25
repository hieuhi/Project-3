import { test, expect } from '@playwright/test';

const ADMIN_URL = process.env.ADMIN_URL || 'http://localhost:5174';
const ADMIN_USER = process.env.E2E_ADMIN_USERNAME || 'admin';
const ADMIN_PASS = process.env.E2E_ADMIN_PASSWORD || 'Admin@123456';

test.describe('HeritageTrail Admin Portal E2E', () => {
  test('logs in with HttpOnly cookie, checks dashboard, queries, members, and audit logs', async ({ page }) => {
    const serverErrors = [];
    page.on('response', (res) => {
      if (res.status() >= 500) serverErrors.push(`${res.status()} ${res.url()}`);
    });

    await page.goto(ADMIN_URL);
    await expect(page.getByRole('heading', { name: 'Admin Portal' })).toBeVisible({ timeout: 10000 });

    await page.getByPlaceholder('Enter username').fill(ADMIN_USER);
    await page.getByPlaceholder('Enter password').fill(ADMIN_PASS);
    await page.getByRole('button', { name: 'Sign in' }).click();

    await expect(page.getByRole('button', { name: /Dashboard/i })).toBeVisible({ timeout: 10000 });

    const storedToken = await page.evaluate(() => localStorage.getItem('eproject_admin_token'));
    expect(storedToken).toBeNull();

    await page.getByRole('button', { name: /Queries/i }).click();
    await expect(page.getByRole('heading', { name: 'User Queries' })).toBeVisible({ timeout: 10000 });

    await page.getByRole('button', { name: /Users/i }).click();
    await expect(page.getByRole('heading', { name: 'Member List' })).toBeVisible({ timeout: 10000 });

    await page.getByRole('button', { name: /Audit Logs/i }).click();
    await expect(page.getByRole('heading', { name: 'Audit Logs' })).toBeVisible({ timeout: 10000 });

    expect(serverErrors).toEqual([]);
  });
});
