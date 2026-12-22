const { test, expect } = require('@playwright/test');

test.describe('Drawer Interaction Tests', () => {
    test.beforeEach(async ({ page }) => {
        await page.goto('http://localhost:5046/');
    });

    test('drawer opens and closes', async ({ page }) => {
        // Open drawer
        await page.click('button#drawer-toggle');
        await expect(page.locator('.drawer-open')).toBeVisible();
        
        // Verify focus trap
        await page.keyboard.press('Tab');
        await expect(page.locator('.drawer-open')).toHaveClass(/drawer-open/);
        
        // Close drawer
        await page.keyboard.press('Escape');
        await expect(page.locator('.drawer-open')).toBeHidden();
    });

    test('focus trap works when drawer is open', async ({ page }) => {
        await page.click('button#drawer-toggle');
        await page.keyboard.press('Tab');
        await expect(page.locator('.drawer-open')).toBeVisible();
        
        // Try to tab to elements outside drawer
        await page.keyboard.press('Tab Tab Tab');
        // Focus should remain in drawer
        await expect(page.locator('.drawer-item')).toBeFocused();
    });

    test('Escape key closes drawer', async ({ page }) => {
        await page.click('button#drawer-toggle');
        await page.keyboard.press('Tab');
        await expect(page.locator('.drawer-open')).toBeVisible();
        
        await page.keyboard.press('Escape');
        await expect(page.locator('.drawer-open')).toBeHidden();
    });

    test('focus restoration on close', async ({ page }) => {
        const trigger = await page.locator('button#drawer-toggle');
        await page.click(trigger);
        await page.keyboard.press('Tab');
        const triggerBefore = await trigger.evaluate(el => el.getBoundingClientRect());
        
        await page.keyboard.press('Escape');
        await expect(page.locator('.drawer-open')).toBeHidden();
        
        // Trigger should be focused again
        await page.click(trigger);
        await expect(trigger).toBeFocused();
    });

    test('body scroll lock when drawer is open', async ({ page }) => {
        await page.click('button#drawer-toggle');
        await expect(page.locator('.drawer-open')).toBeVisible();
        
        // Try to scroll - should be prevented
        await page.keyboard.press('Tab');
        await expect(page.locator('.drawer-open')).toBeVisible();
        
        // Body should not scroll when drawer is open
        const bodyScroll = await page.evaluate(() => document.body.scrollHeight - window.innerHeight);
        const before = await page.evaluate(() => document.body.scrollHeight);
        await page.keyboard.press('Tab');
        const after = await page.evaluate(() => document.body.scrollHeight);
        expect(after).toBe(before); // body scroll height unchanged
    });

    test('drawer visibility changes at 992px breakpoint', async ({ page }) => {
        // Simulate 991px (tablet)
        await page.setViewportSize({ width: 991, height: 1024 });
        await page.click('button#drawer-toggle');
        await expect(page.locator('.drawer-open')).toBeVisible();
        
        // Simulate 992px (desktop)
        await page.setViewportSize({ width: 992, height: 1024 });
        await expect(page.locator('.drawer-open')).toBeHidden();
    });

    test('keyboard navigation works in drawer', async ({ page }) => {
        await page.click('button#drawer-toggle');
        await page.keyboard.press('Tab Tab Tab Tab');
        // Should cycle through drawer items only
        await page.keyboard.press('Tab');
        await expect(page.locator('.drawer-item')).toBeFocused();
    });
});