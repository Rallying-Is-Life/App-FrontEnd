import { test, expect } from '@playwright/test';

const BASE_URL = 'http://localhost:5046';

test.describe('Phase 3 Home Page Responsive Verification - WebKit', () => {
  const viewports = [
    { name: 'Mobile 375x667', width: 375, height: 667 },
    { name: 'Tablet 768x1024', width: 768, height: 1024 },
    { name: 'Desktop 1920x1080', width: 1920, height: 1080 },
    { name: 'Breakpoint 991px', width: 991, height: 900 },
    { name: 'Breakpoint 992px', width: 992, height: 900 },
  ];

  for (const vp of viewports) {
    test(`${vp.name} - Home page layout`, async ({ page }) => {
      await page.setViewportSize({ width: vp.width, height: vp.height });
      await page.goto(BASE_URL + '/', { waitUntil: 'networkidle' });
      await page.waitForTimeout(500);

      // Check no horizontal overflow
      const overflow = await page.evaluate(() => {
        return document.documentElement.scrollWidth > window.innerWidth;
      });
      expect(overflow).toBe(false);

      // Hero section visible
      const hero = page.locator('.ril-hero');
      await expect(hero).toBeVisible();

      // Hero title
      const heroTitle = page.locator('#hero-title, .ril-hero h1');
      await expect(heroTitle).toBeVisible();

      // Primary CTAs in hero
      const exploreBtn = page.locator('a:has-text("Explore Rallies")');
      await expect(exploreBtn).toBeVisible();
      const statsBtn = page.locator('a:has-text("View Statistics")');
      await expect(statsBtn).toBeVisible();

      // Summary cards (6 cards in the grid section)
      const summaryCards = page.locator('section[aria-labelledby="summary-heading"] .summary-card');
      await expect(summaryCards).toHaveCount(6);

      // Check each summary card has correct title
      const cardTitles = [
        'Total Rallies',
        'Total Drivers',
        'Total Co-Drivers',
        'Total Cars',
        'Total Clubs',
        'Rescue + Recovery Units'
      ];
      
      for (const title of cardTitles) {
        const card = page.locator(`section[aria-labelledby="summary-heading"] .summary-card:has(.stat-label:has-text("${title}"))`);
        await expect(card).toBeVisible();
      }

      // Featured section (if data available)
      const featuredHeading = page.locator('#featured-heading');
      const hasFeatured = await featuredHeading.isVisible().catch(() => false);
      
      if (hasFeatured) {
        const featuredCards = page.locator('section[aria-labelledby="featured-heading"] .summary-card');
        await expect(featuredCards.first()).toBeVisible();
      }

      // Navigation layout checks
      const sidebar = page.locator('#sidebar');
      const drawer = page.locator('#drawer');
      const drawerToggle = page.locator('#drawer-toggle');
      const navbar = page.locator('.navbar');
      const mobileHeader = page.locator('#mobile-header');
      const desktopHeader = page.locator('header:not(#mobile-header)');

      if (vp.width >= 992) {
        // Desktop: sidebar visible, drawer hidden, hamburger hidden
        await expect(sidebar).toBeVisible();
        await expect(drawer).toBeHidden();
        await expect(drawerToggle).toBeHidden();
        
        // Desktop: no horizontal navbar/header (brand is in sidebar)
        await expect(navbar).toBeHidden();
        await expect(mobileHeader).toBeHidden();
        await expect(desktopHeader).toBeHidden();
     
        // Main content should have left margin
        const mainContent = page.locator('#main-content');
        const marginLeft = await mainContent.evaluate(el => window.getComputedStyle(el).marginLeft);
        expect(marginLeft).toBe('240px');
      } else {
        // Mobile/Tablet: sidebar hidden, drawer available, hamburger visible
        await expect(sidebar).toBeHidden();
        await expect(drawerToggle).toBeVisible();
        
        // Mobile/Tablet: mobile header visible
        await expect(mobileHeader).toBeVisible();
        await expect(navbar).toBeVisible();
        await expect(desktopHeader).toBeHidden();
        // Main content should have no left margin
        const mainContent = page.locator('#main-content');
        const marginLeft = await mainContent.evaluate(el => window.getComputedStyle(el).marginLeft);
        expect(marginLeft).toBe('0px');
      }

      // Navbar width: full-width on mobile/tablet, no navbar on desktop
      if (vp.width < 992) {
        const navbarWidth = await navbar.evaluate(el => el.getBoundingClientRect().width);
        // Mobile/Tablet: navbar full-width
        expect(navbarWidth).toBe(vp.width);
      }
    });
  }

  test('Accessibility - WCAG 2.2 AA checks', async ({ page }) => {
    await page.setViewportSize({ width: 1920, height: 1080 });
    await page.goto(BASE_URL + '/', { waitUntil: 'networkidle' });
    await page.waitForTimeout(500);

    // Skip link exists and works
    const skipLink = page.locator('.skip-link');
    await expect(skipLink).toHaveAttribute('href', '#main-content');

    // Semantic landmarks
    await expect(page.locator('main')).toBeVisible();
    // Header is hidden on desktop (brand in sidebar), but accessible via mobile header
    const header = page.locator('header');
    // At least one header exists (mobile header is in DOM but hidden on desktop)
    // We check that the mobile header is in the DOM
    await expect(page.locator('#mobile-header')).toHaveCount(1);
    await expect(page.locator('footer')).toBeVisible();

    // Heading hierarchy
    const h1 = page.locator('h1');
    await expect(h1).toHaveCount(1);
    await expect(h1.first()).toContainText('Love Rallying');

    // Touch targets >= 44x44px
    const touchTargets = await page.evaluate(() => {
      const cards = document.querySelectorAll('.summary-card');
      for (const card of cards) {
        const rect = card.getBoundingClientRect();
        if (rect.width < 44 || rect.height < 44) {
          return false;
        }
      }
      return true;
    });
    expect(touchTargets).toBe(true);
  });

  test('Reduced motion respected', async ({ page }) => {
    await page.setViewportSize({ width: 1920, height: 1080 });
    await page.emulateMedia({ reducedMotion: 'reduce' });
    await page.goto(BASE_URL + '/', { waitUntil: 'networkidle' });
    await page.waitForTimeout(500);

    const hasTransition = await page.evaluate(() => {
      const card = document.querySelector('.summary-card');
      if (!card) return false;
      const style = window.getComputedStyle(card);
      return style.transitionDuration !== '0s';
    });
    expect(hasTransition).toBe(false);
  });

  test('No JavaScript errors or failed network requests', async ({ page }) => {
    const jsErrors: string[] = [];
    const failedRequests: string[] = [];

    page.on('pageerror', (error) => {
      jsErrors.push(error.message);
    });

    page.on('response', (response) => {
      if (response.status() >= 400) {
        failedRequests.push(`${response.url()} - ${response.status()}`);
      }
    });

    await page.setViewportSize({ width: 1920, height: 1080 });
    await page.goto(BASE_URL + '/', { waitUntil: 'networkidle' });
    await page.waitForTimeout(1000);

    expect(jsErrors).toHaveLength(0);
    // Allow some 404s for missing favicon etc, but no 500s
    const serverErrors = failedRequests.filter(r => r.includes('500'));
    expect(serverErrors).toHaveLength(0);
  });
});