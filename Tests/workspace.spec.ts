import { expect, test } from '../Client/node_modules/@playwright/test';

const headers = { 'X-Product-Request': '1' };

test('isolates demo sessions, validates state changes, resets and exports reports', async ({ playwright, baseURL }) => {
  const first = await playwright.request.newContext({ baseURL });
  const second = await playwright.request.newContext({ baseURL });
  try {
    expect((await first.get('/api/dashboard')).status()).toBe(401);
    expect((await first.post('/api/demo')).status()).toBe(403);
    const start = await first.post('/api/demo', { headers, data: {} });
    expect(start.ok()).toBeTruthy();
    const firstState = await start.json();

    const customer = await first.post('/api/actions/import', { headers, data: { csv: 'Name,Segment\nTest Maple Co,Distribution' } });
    expect(customer.ok()).toBeTruthy();
    expect((await customer.json()).tables.customers.some((row: { values: { name: string } }) => row.values.name === 'Test Maple Co')).toBeTruthy();
    const opportunity = firstState.tables.opportunities[0].id;
    const move = await first.post('/api/actions/stage', { headers, data: { id: opportunity, stage: 'Won' } });
    expect(move.ok()).toBeTruthy();
    expect((await move.json()).tables.opportunities[0].values.stage).toBe('Won');

    const secondState = await (await second.post('/api/demo', { headers, data: {} })).json();
    expect(secondState.tables.customers.some((row: { values: { name: string } }) => row.values.name === 'Test Maple Co')).toBeFalsy();
    expect((await first.get('/api/staff/accounts')).status()).toBe(403);
    expect((await first.get('/api/reports/export.csv')).headers()['content-type']).toContain('text/csv');
    expect((await first.post('/api/demo/reset', { headers, data: {} })).ok()).toBeTruthy();
  } finally {
    await first.dispose();
    await second.dispose();
  }
});

test('works on a mobile viewport with keyboard-accessible controls', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 });
  await page.goto('/');
  await expect(page.getByRole('link', { name: 'Back to MAVIO Infotech' })).toHaveAttribute('href', 'https://mavio-infotech.onrender.com/');
  await page.getByRole('button', { name: 'Launch demo workspace' }).click();
  await expect(page.getByRole('heading', { name: 'Overview' })).toBeVisible();
  await page.getByRole('button', { name: 'Menu', exact: true }).click();
  await page.getByRole('button', { name: 'Sales pipeline' }).click();
  const card = page.locator('.deal').filter({ hasText: 'Regional rollout' });
  await card.getByLabel('Stage').selectOption('Won');
  await expect(page.locator('.lane').filter({ has: page.getByRole('heading', { name: 'Won', exact: true }) }).getByText('Regional rollout')).toBeVisible();
  await expect.poll(() => page.evaluate(() => document.documentElement.scrollWidth)).toBe(390);
});
