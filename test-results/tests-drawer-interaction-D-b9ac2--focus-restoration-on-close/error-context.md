# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: tests/drawer-interaction.test.ts >> Drawer Interaction Tests >> focus restoration on close
- Location: tests/drawer-interaction.test.ts:42:5

# Error details

```
Error: page.click: selector: expected string, got object
```

# Page snapshot

```yaml
- generic [active] [ref=e1]:
  - link "Skip to main content" [ref=e2] [cursor=pointer]:
    - /url: "#main-content"
  - banner [ref=e3]:
    - navigation [ref=e4]:
      - generic [ref=e5]:
        - link "Love Rallying" [ref=e6] [cursor=pointer]:
          - /url: ""
        - generic [ref=e7]:
          - list [ref=e8]:
            - listitem [ref=e9]:
              - link "Home" [ref=e10] [cursor=pointer]:
                - /url: ""
            - listitem [ref=e11]:
              - link "Can You Help" [ref=e12] [cursor=pointer]:
                - /url: CanHelp
            - listitem [ref=e13]:
              - link "Statistics" [ref=e14] [cursor=pointer]:
                - /url: Statistics
            - listitem [ref=e15]:
              - button "Directories" [ref=e16] [cursor=pointer]
            - listitem [ref=e17]:
              - link "Privacy" [ref=e18] [cursor=pointer]:
                - /url: Privacy
            - listitem [ref=e19]:
              - link "About" [ref=e20] [cursor=pointer]:
                - /url: About
          - list [ref=e21]:
            - listitem [ref=e22]:
              - link "Sign in" [ref=e23] [cursor=pointer]:
                - /url: login
  - generic [ref=e24]:
    - complementary [ref=e25]:
      - navigation [ref=e27]:
        - list [ref=e28]:
          - listitem [ref=e29]:
            - link "Home" [ref=e30] [cursor=pointer]:
              - /url: ""
          - listitem [ref=e31]:
            - link "Can You Help" [ref=e32] [cursor=pointer]:
              - /url: CanHelp
          - listitem [ref=e33]:
            - link "Statistics" [ref=e34] [cursor=pointer]:
              - /url: Statistics
          - listitem [ref=e35]:
            - link "Cars" [ref=e36] [cursor=pointer]:
              - /url: Cars
          - listitem [ref=e37]:
            - link "Clubs" [ref=e38] [cursor=pointer]:
              - /url: Clubs
          - listitem [ref=e39]:
            - link "Drivers" [ref=e40] [cursor=pointer]:
              - /url: Drivers
          - listitem [ref=e41]:
            - link "Co-Drivers" [ref=e42] [cursor=pointer]:
              - /url: CoDrivers
          - listitem [ref=e43]:
            - link "Rallies" [ref=e44] [cursor=pointer]:
              - /url: Rallies
          - listitem [ref=e45]:
            - link "Recovery Units" [ref=e46] [cursor=pointer]:
              - /url: RecoveryUnits
          - listitem [ref=e47]:
            - link "Rescue Units" [ref=e48] [cursor=pointer]:
              - /url: RescueUnits
          - listitem [ref=e49]:
            - link "Privacy" [ref=e50] [cursor=pointer]:
              - /url: Privacy
          - listitem [ref=e51]:
            - link "About" [ref=e52] [cursor=pointer]:
              - /url: About
          - text: "}"
    - navigation "breadcrumb":
      - list
    - main [ref=e53]:
      - generic [ref=e54]:
        - heading "Love Rallying" [level=1] [ref=e55]
        - paragraph [ref=e56]: Love Rallying — a new, free platform for rally results (with live results to come), driver and car profiles, club profiles and all things rallying. Built on crowd-sourced data, the stats and information will grow immense. And best of all — no adverts.
        - generic [ref=e57]:
          - link [ref=e59] [cursor=pointer]:
            - /url: Clubs
            - generic [ref=e61]:
              - text: 🏁
              - heading "Clubs" [level=5] [ref=e62]
              - paragraph
          - link [ref=e64] [cursor=pointer]:
            - /url: Rallies
            - generic [ref=e66]:
              - text: 🏆
              - heading "Rallies" [level=5] [ref=e67]
              - paragraph
        - generic [ref=e68]:
          - link [ref=e70] [cursor=pointer]:
            - /url: Cars
            - generic [ref=e72]:
              - text: 🚗
              - heading "Cars" [level=5] [ref=e73]
              - paragraph
          - link [ref=e75] [cursor=pointer]:
            - /url: Drivers
            - generic [ref=e77]:
              - text: 👤
              - heading "Drivers" [level=5] [ref=e78]
              - paragraph
          - link [ref=e80] [cursor=pointer]:
            - /url: CoDrivers
            - generic [ref=e82]:
              - text: 👥
              - heading "Co-Drivers" [level=5] [ref=e83]
              - paragraph
        - generic [ref=e84]:
          - link [ref=e86] [cursor=pointer]:
            - /url: RescueUnits
            - generic [ref=e88]:
              - text: 🚑
              - heading "Rescue Units" [level=5] [ref=e89]
              - paragraph
          - link [ref=e91] [cursor=pointer]:
            - /url: RecoveryUnits
            - generic [ref=e93]:
              - text: 🔧
              - heading "Recovery Units" [level=5] [ref=e94]
              - paragraph
  - contentinfo [ref=e95]:
    - generic [ref=e96]:
      - list [ref=e97]:
        - listitem [ref=e98]:
          - link "Privacy" [ref=e99] [cursor=pointer]:
            - /url: Privacy
        - listitem [ref=e100]:
          - link "GitHub" [ref=e101] [cursor=pointer]:
            - /url: https://github.com/Rallying-Is-Life/
      - generic [ref=e102]: © 2026 - Love Rallying
```

# Test source

```ts
  1  | const { test, expect } = require('@playwright/test');
  2  | 
  3  | test.describe('Drawer Interaction Tests', () => {
  4  |     test.beforeEach(async ({ page }) => {
  5  |         await page.goto('http://localhost:5046/');
  6  |     });
  7  | 
  8  |     test('drawer opens and closes', async ({ page }) => {
  9  |         // Open drawer
  10 |         await page.click('button#drawer-toggle');
  11 |         await expect(page.locator('.drawer-open')).toBeVisible();
  12 |         
  13 |         // Verify focus trap
  14 |         await page.keyboard.press('Tab');
  15 |         await expect(page.locator('.drawer-open')).toHaveClass(/drawer-open/);
  16 |         
  17 |         // Close drawer
  18 |         await page.keyboard.press('Escape');
  19 |         await expect(page.locator('.drawer-open')).toBeHidden();
  20 |     });
  21 | 
  22 |     test('focus trap works when drawer is open', async ({ page }) => {
  23 |         await page.click('button#drawer-toggle');
  24 |         await page.keyboard.press('Tab');
  25 |         await expect(page.locator('.drawer-open')).toBeVisible();
  26 |         
  27 |         // Try to tab to elements outside drawer
  28 |         await page.keyboard.press('Tab Tab Tab');
  29 |         // Focus should remain in drawer
  30 |         await expect(page.locator('.drawer-item')).toBeFocused();
  31 |     });
  32 | 
  33 |     test('Escape key closes drawer', async ({ page }) => {
  34 |         await page.click('button#drawer-toggle');
  35 |         await page.keyboard.press('Tab');
  36 |         await expect(page.locator('.drawer-open')).toBeVisible();
  37 |         
  38 |         await page.keyboard.press('Escape');
  39 |         await expect(page.locator('.drawer-open')).toBeHidden();
  40 |     });
  41 | 
  42 |     test('focus restoration on close', async ({ page }) => {
  43 |         const trigger = await page.locator('button#drawer-toggle');
> 44 |         await page.click(trigger);
     |                    ^ Error: page.click: selector: expected string, got object
  45 |         await page.keyboard.press('Tab');
  46 |         const triggerBefore = await trigger.evaluate(el => el.getBoundingClientRect());
  47 |         
  48 |         await page.keyboard.press('Escape');
  49 |         await expect(page.locator('.drawer-open')).toBeHidden();
  50 |         
  51 |         // Trigger should be focused again
  52 |         await page.click(trigger);
  53 |         await expect(trigger).toBeFocused();
  54 |     });
  55 | 
  56 |     test('body scroll lock when drawer is open', async ({ page }) => {
  57 |         await page.click('button#drawer-toggle');
  58 |         await expect(page.locator('.drawer-open')).toBeVisible();
  59 |         
  60 |         // Try to scroll - should be prevented
  61 |         await page.keyboard.press('Tab');
  62 |         await expect(page.locator('.drawer-open')).toBeVisible();
  63 |         
  64 |         // Body should not scroll when drawer is open
  65 |         const bodyScroll = await page.evaluate(() => document.body.scrollHeight - window.innerHeight);
  66 |         const before = await page.evaluate(() => document.body.scrollHeight);
  67 |         await page.keyboard.press('Tab');
  68 |         const after = await page.evaluate(() => document.body.scrollHeight);
  69 |         expect(after).toBe(before); // body scroll height unchanged
  70 |     });
  71 | 
  72 |     test('drawer visibility changes at 992px breakpoint', async ({ page }) => {
  73 |         // Simulate 991px (tablet)
  74 |         await page.setViewportSize({ width: 991, height: 1024 });
  75 |         await page.click('button#drawer-toggle');
  76 |         await expect(page.locator('.drawer-open')).toBeVisible();
  77 |         
  78 |         // Simulate 992px (desktop)
  79 |         await page.setViewportSize({ width: 992, height: 1024 });
  80 |         await expect(page.locator('.drawer-open')).toBeHidden();
  81 |     });
  82 | 
  83 |     test('keyboard navigation works in drawer', async ({ page }) => {
  84 |         await page.click('button#drawer-toggle');
  85 |         await page.keyboard.press('Tab Tab Tab Tab');
  86 |         // Should cycle through drawer items only
  87 |         await page.keyboard.press('Tab');
  88 |         await expect(page.locator('.drawer-item')).toBeFocused();
  89 |     });
  90 | });
```