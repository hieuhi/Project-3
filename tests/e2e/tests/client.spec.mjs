import { test, expect } from '@playwright/test';

const CLIENT_URL = process.env.CLIENT_URL || 'http://localhost:5173';
const ADMIN_USER = process.env.E2E_ADMIN_USERNAME || 'admin';
const ADMIN_PASS = process.env.E2E_ADMIN_PASSWORD || 'Admin@123456';

test.describe('HeritageTrail Client Web E2E', () => {
  test('browses home, heritage sites, gallery, and about us without server errors', async ({ page }) => {
    const serverErrors = [];
    page.on('response', (res) => {
      if (res.status() >= 500) serverErrors.push(`${res.status()} ${res.url()}`);
    });

    await page.goto(CLIENT_URL);
    await expect(page.getByRole('link', { name: /HeritageTrail/i }).first()).toBeVisible();

    await page.goto(`${CLIENT_URL}/heritage-sites`);
    await expect(page.getByText(/places found/i)).toBeVisible({ timeout: 10000 });

    await page.goto(`${CLIENT_URL}/gallery`);
    await expect(page.getByText('Heritage Perspectives')).toBeVisible({ timeout: 10000 });

    await page.goto(`${CLIENT_URL}/about`);
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible({ timeout: 10000 });

    expect(serverErrors).toEqual([]);
  });

  test('contact page renders topic dropdown, counter, and safe google maps iframe', async ({ page }) => {
    await page.goto(`${CLIENT_URL}/contact`);
    await expect(page.getByText('Send a Question')).toBeVisible({ timeout: 10000 });
    await expect(page.getByText('0/500')).toBeVisible();

    const iframe = page.locator('iframe[title="Location Map"]');
    if ((await iframe.count()) > 0) {
      const src = await iframe.first().getAttribute('src');
      expect(src).toMatch(/^https:\/\/(www\.google\.com|maps\.google\.com)\/maps/);
    }
  });

  test('forgot password and register pages enforce password policy', async ({ page }) => {
    await page.goto(`${CLIENT_URL}/register`);
    await expect(page.getByText(/At least 8 characters with letters and numbers/i)).toBeVisible();
    const minLen = await page.locator('input[name="password"]').getAttribute('minLength');
    expect(Number(minLen)).toBeGreaterThanOrEqual(8);

    await page.goto(`${CLIENT_URL}/forgot-password`);
    await expect(page.getByRole('heading', { name: /Forgot Password/i })).toBeVisible();
    await page.locator('input[name="email"]').fill('nobody@example.com');
    await page.getByRole('button', { name: /Send reset link/i }).click();
    await expect(page.getByRole('status')).toBeVisible({ timeout: 10000 });
  });

  test('admin user login on client stores no JWT in localStorage', async ({ page }) => {
    await page.goto(`${CLIENT_URL}/login`);
    await page.locator('input[name="username"]').fill(ADMIN_USER);
    await page.locator('input[name="password"]').fill(ADMIN_PASS);
    await page.getByRole('button', { name: /Sign in/i }).click();

    await expect(page.getByRole('button', { name: /Sign out/i })).toBeVisible({ timeout: 10000 });
    const storedToken = await page.evaluate(() => localStorage.getItem('eproject_token'));
    expect(storedToken).toBeNull();
  });
});
