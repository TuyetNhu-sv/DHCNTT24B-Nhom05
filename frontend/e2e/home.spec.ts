import { expect, test } from '@playwright/test';

test('trang tổng quan hiển thị khung dự án', async ({ page }) => {
  await page.goto('/');

  await expect(
    page.getByRole('heading', { name: 'CafeHub — gọi món bằng QR tại bàn' }),
  ).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Nền tảng đã dựng' })).toBeVisible();
});
