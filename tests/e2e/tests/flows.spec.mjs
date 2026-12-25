import { test, expect } from '@playwright/test';

const CLIENT_URL = process.env.CLIENT_URL || 'http://localhost:5173';
const ADMIN_URL = process.env.ADMIN_URL || 'http://localhost:5174';
const ADMIN_USER = process.env.E2E_ADMIN_USERNAME || 'admin';
const ADMIN_PASS = process.env.E2E_ADMIN_PASSWORD || 'Admin@123456';

async function loginAdmin(page) {
  await page.goto(ADMIN_URL);
  await expect(page.getByRole('heading', { name: 'Admin Portal' })).toBeVisible({ timeout: 10000 });
  await page.getByPlaceholder('Enter username').fill(ADMIN_USER);
  await page.getByPlaceholder('Enter password').fill(ADMIN_PASS);
  await page.getByRole('button', { name: 'Sign in' }).click();
  await expect(page.getByRole('button', { name: /Dashboard/i })).toBeVisible({ timeout: 10000 });
}

test.describe('Cross-Portal Write Flows E2E', () => {
  test('member submits query on Client and Admin filters by topic and replies', async ({ browser }) => {
    const clientCtx = await browser.newContext();
    const adminCtx = await browser.newContext();
    const clientPage = await clientCtx.newPage();
    const adminPage = await adminCtx.newPage();

    try {
      const serverErrors = [];
      clientPage.on('response', (res) => {
        if (res.status() >= 500) serverErrors.push(`client ${res.status()} ${res.url()}`);
      });
      adminPage.on('response', (res) => {
        if (res.status() >= 500) serverErrors.push(`admin ${res.status()} ${res.url()}`);
      });

      // Login on Client Web
      await clientPage.goto(`${CLIENT_URL}/login`);
      await clientPage.locator('input[name="username"]').fill(ADMIN_USER);
      await clientPage.locator('input[name="password"]').fill(ADMIN_PASS);
      await clientPage.getByRole('button', { name: /Sign in/i }).click();
      await expect(clientPage.getByRole('button', { name: /Sign out/i })).toBeVisible({ timeout: 10000 });

      // Submit unique query under "Visiting & Accessibility"
      const uniqueMsg = `E2E accessibility inquiry ${Date.now()} regarding ramp access.`;
      await clientPage.goto(`${CLIENT_URL}/contact`);
      await expect(clientPage.getByText('Send a Question')).toBeVisible({ timeout: 10000 });
      await clientPage.locator('select').selectOption('Visiting & Accessibility');
      await clientPage.locator('textarea').fill(uniqueMsg);
      await clientPage.getByRole('button', { name: /Send/i }).click();
      await expect(clientPage.getByText('Sent successfully!')).toBeVisible({ timeout: 10000 });

      // Login on Admin Portal and filter by topic
      await loginAdmin(adminPage);
      await adminPage.getByRole('button', { name: /Queries/i }).click();
      await expect(adminPage.getByRole('heading', { name: 'User Queries' })).toBeVisible({ timeout: 10000 });

      const topicSelect = adminPage.locator('.ant-select').first();
      await topicSelect.click();
      await adminPage.getByTitle('Visiting & Accessibility').click();

      const firstReplyBtn = adminPage.getByRole('button', { name: /Reply/i }).first();
      await expect(firstReplyBtn).toBeVisible({ timeout: 10000 });
      await firstReplyBtn.click();

      const modal = adminPage.locator('.ant-modal');
      await expect(modal).toBeVisible({ timeout: 10000 });
      await modal.locator('textarea').fill('Wheelchair ramps are available at the main gate.');
      await modal.getByRole('button', { name: /Send Reply|OK|Save/i }).click();
      await expect(adminPage.getByText(/Reply sent successfully/i)).toBeVisible({ timeout: 10000 });

      expect(serverErrors).toEqual([]);
    } finally {
      await clientCtx.close();
      await adminCtx.close();
    }
  });

  test('Admin creates and deletes a temporary category and verifies Audit Logs', async ({ page }) => {
    const serverErrors = [];
    page.on('response', (res) => {
      if (res.status() >= 500) serverErrors.push(`${res.status()} ${res.url()}`);
    });

    await loginAdmin(page);
    await page.getByRole('button', { name: /Categories/i }).click();
    await expect(page.getByRole('button', { name: /Add|Create|New/i }).first()).toBeVisible({ timeout: 10000 });

    const ts = Date.now();
    const catName = `E2E Temp ${ts}`;
    const catSlug = `e2e-temp-${ts}`;

    await page.getByRole('button', { name: /Add|Create|New/i }).first().click();
    const modal = page.locator('.ant-modal');
    await expect(modal).toBeVisible({ timeout: 10000 });

    const inputs = modal.locator('input[type="text"]');
    await inputs.nth(0).fill(catName);
    if ((await inputs.count()) > 1) {
      await inputs.nth(1).fill(catSlug);
    }
    await modal.getByRole('button', { name: /OK|Save|Create|Submit/i }).click();
    await expect(page.getByText(catName)).toBeVisible({ timeout: 10000 });

    // Clean up temporary category
    const row = page.locator('tr', { hasText: catName });
    await row.getByRole('button', { name: /Delete/i }).click();
    const popconfirm = page.locator('.ant-popover');
    if (await popconfirm.isVisible({ timeout: 3000 }).catch(() => false)) {
      await popconfirm.getByRole('button', { name: /OK|Yes|Confirm|Delete/i }).click();
    }
    await expect(page.getByText(catName)).toBeHidden({ timeout: 10000 });

    // Verify Audit Logs loads cleanly
    await page.getByRole('button', { name: /Audit Logs/i }).click();
    await expect(page.getByRole('heading', { name: 'Audit Logs' })).toBeVisible({ timeout: 10000 });

    expect(serverErrors).toEqual([]);
  });
});
