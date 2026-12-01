// #1035: while the agent can't be reached, the panel's poll backs off instead of asking every second, and it is back to
// every second once the agent answers again.
const { test, expect } = require('@playwright/test');

test('the poll waits 2, 4, 8 and then 10 s between failed attempts', async ({ page }) => {
  await page.goto('/panel/');
  const waits = await page.evaluate(async () => {
    const { pollWait } = await import('/panel/main.js');
    return [0, 1, 2, 3, 4, 5, 20].map(pollWait);
  });
  expect(waits).toEqual([1000, 2000, 4000, 8000, 10000, 10000, 10000]);
});

test('an unreachable agent is asked less often, and a reachable one every second again', async ({ page }) => {
  await page.goto('/panel/');
  await expect(page.locator('#offline')).toBeHidden();
  await page.evaluate(() => {
    const demo = window.fetch;
    window.__polls = [];
    window.__down = true;
    window.fetch = async (input, init) => {
      if (String(typeof input === 'string' ? input : input.url).includes('/api/state')) {
        window.__polls.push(Date.now());
        if (window.__down) throw new TypeError('Failed to fetch');
      }
      return demo(input, init);
    };
  });
  await expect(page.locator('#offline')).toBeVisible();
  // asking every second, about 9 attempts would fit in the next 9 s; backing off (2 + 4 s, then 8 s), at most 3
  const from = await page.evaluate(() => window.__polls.length);
  await page.waitForTimeout(9000);
  const whileDown = await page.evaluate(() => window.__polls.length) - from;
  expect(whileDown).toBeGreaterThanOrEqual(1);
  expect(whileDown).toBeLessThanOrEqual(3);

  await page.evaluate(() => { window.__down = false; });
  await expect(page.locator('#offline')).toBeHidden({ timeout: 12_000 });
  const back = await page.evaluate(() => window.__polls.length);
  await page.waitForTimeout(3500);
  expect(await page.evaluate(() => window.__polls.length) - back).toBeGreaterThanOrEqual(2);
});
