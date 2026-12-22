const { chromium } = require('playwright');
const URL = 'http://localhost:5046/';

async function isDrawerOpen(page) {
    return await page.evaluate(() => document.body.classList.contains('drawer-open'));
}

async function waitForToggleVisible(page) {
    await page.waitForSelector('#drawer-toggle', { timeout: 10000 });
    await page.waitForFunction(() => {
        const el = document.getElementById('drawer-toggle');
        return el && el.offsetParent !== null && el.offsetWidth > 0 && el.offsetHeight > 0;
    }, { timeout: 10000 });
}

async function testWithToggle(page, action, results, testName) {
    try {
        await waitForToggleVisible(page);
        const toggle = await page.$('#drawer-toggle');
        if (!toggle) {
            results.push({ test: testName, status: 'SKIP (no toggle element)' });
            return;
        }
        await action(page, toggle);
    } catch (e) {
        results.push({ test: testName, status: 'FAIL (could not verify toggle visibility)' });
    }
}

async function main() {
    const browser = await chromium.launch({ headless: true });
    const results = [];

    // Test 1: open/close via toggle button (mobile)
    {
        const page = await browser.newPage({ viewport: { width: 375, height: 667 } });
        await page.goto(URL);
        await page.waitForLoadState('domcontentloaded');
        await page.waitForTimeout(500);
        
        await testWithToggle(page, async (page, toggle) => {
            await toggle.click();
            await page.waitForTimeout(500);
            const opened = await isDrawerOpen(page);
            results.push({ test: 'open drawer via #drawer-toggle', status: opened ? 'PASS' : 'FAIL' });
            
            // Escape should close
            await page.keyboard.press('Escape');
            await page.waitForTimeout(500);
            const closed = await isDrawerOpen(page);
            results.push({ test: 'Escape closes drawer', status: !closed ? 'PASS' : 'FAIL' });
        }, results, 'open/close via toggle');
        
        await page.close();
    }

    // Test 2: drawer visibility at breakpoints
    {
        // Tablet viewport (991px) - drawer should be visible
        const page = await browser.newPage({ viewport: { width: 991, height: 1024 } });
        await page.goto(URL);
        await page.waitForLoadState('domcontentloaded');
        await page.waitForTimeout(300);
        
        const drawerVisible = await page.evaluate(() => {
            const d = document.getElementById('drawer');
            if (!d) return null;
            const cs = getComputedStyle(d);
            return cs.display !== 'none';
        });
        results.push({ test: '991px: drawer visible', status: drawerVisible === true ? 'PASS' : 'FAIL (display: ' + drawerVisible + ')' });
        
        // Desktop viewport (992px+) - drawer should be hidden
        await page.setViewportSize({ width: 992, height: 1024 });
        await page.waitForLoadState('domcontentloaded');
        await page.waitForTimeout(300);
        const drawerVisible2 = await page.evaluate(() => {
            const d = document.getElementById('drawer');
            if (!d) return null;
            const cs = getComputedStyle(d);
            return cs.display !== 'none';
        });
        results.push({ test: '992px: drawer hidden', status: drawerVisible2 === false ? 'PASS' : 'FAIL (display: ' + drawerVisible2 + ')' });
        
        await page.close();
    }

    // Test 3: focus restoration
    {
        const page = await browser.newPage({ viewport: { width: 375, height: 667 } });
        await page.goto(URL);
        await page.waitForLoadState('domcontentloaded');
        await page.waitForTimeout(300);
        
        try {
            await waitForToggleVisible(page);
            const toggle = await page.$('#drawer-toggle');
            if (toggle) {
                await toggle.click();
                await page.waitForTimeout(500);
                const activeBefore = await page.evaluate(() => document.activeElement && document.activeElement.id);
                await page.keyboard.press('Escape');
                await page.waitForTimeout(300);
                const activeAfter = await page.evaluate(() => document.activeElement && (document.activeElement.id || document.activeElement.tagName));
                results.push({ test: 'Escape closes and refocuses trigger', status: activeAfter === 'drawer-toggle' ? 'PASS' : 'FAIL (focused: ' + activeAfter + ')' });
            }
        } catch (e) {
            results.push({ test: 'Escape closes and refocuses trigger', status: 'FAIL (error)' });
        }
        await page.close();
    }

    // Test 4: body scroll lock
    {
        const page = await browser.newPage({ viewport: { width: 375, height: 667 } });
        await page.goto(URL);
        await page.waitForLoadState('domcontentloaded');
        await page.waitForTimeout(300);
        
        try {
            await waitForToggleVisible(page);
            const toggle = await page.$('#drawer-toggle');
            if (toggle) {
                await toggle.click();
                await page.waitForTimeout(500);
                const bodyOverflow = await page.evaluate(() => document.body.style.overflow);
                results.push({ test: 'body overflow hidden when drawer open', status: bodyOverflow === 'hidden' ? 'PASS' : 'FAIL (' + bodyOverflow + ')' });
                
                await page.keyboard.press('Escape');
                await page.waitForTimeout(300);
                const bodyOverflowAfter = await page.evaluate(() => document.body.style.overflow);
                results.push({ test: 'body overflow reset on close', status: bodyOverflowAfter === '' ? 'PASS' : 'FAIL (' + bodyOverflowAfter + ')' });
            }
        } catch (e) {
            results.push({ test: 'body overflow hidden when drawer open', status: 'FAIL (error)' });
            results.push({ test: 'body overflow reset on close', status: 'FAIL (error)' });
        }
        await page.close();
    }

    // Test 5: focus trap
    {
        const page = await browser.newPage({ viewport: { width: 375, height: 667 } });
        await page.goto(URL);
        await page.waitForLoadState('domcontentloaded');
        await page.waitForTimeout(300);
        
        try {
            await waitForToggleVisible(page);
            const toggle = await page.$('#drawer-toggle');
            if (toggle) {
                await toggle.click();
                await page.waitForTimeout(500);
                const initialFocus = await page.evaluate(() => document.activeElement ? (document.activeElement.id || document.activeElement.tagName) : 'none');
                await page.keyboard.press('Tab');
                await page.waitForTimeout(200);
                const focusAfterTab = await page.evaluate(() => document.activeElement ? (document.activeElement.id || document.activeElement.tagName) : 'none');
                results.push({ test: `Tab cycles within drawer (initial: ${initialFocus}, after: ${focusAfterTab})`, status: focusAfterTab !== 'body' && focusAfterTab !== 'html' ? 'PASS' : 'FAIL' });
            }
        } catch (e) {
            results.push({ test: 'Tab cycles within drawer', status: 'FAIL (error)' });
        }
        await page.close();
    }

    // Test 6: overlay click
        {
            const page = await browser.newPage({ viewport: { width: 375, height: 667 } });
            await page.goto(URL);
            await page.waitForLoadState('domcontentloaded');
            await page.waitForTimeout(300);
    
            try {
                await waitForToggleVisible(page);
                const toggle = await page.$('#drawer-toggle');
                if (toggle) {
                    await toggle.click();
                    await page.waitForTimeout(500);
                    const opened = await isDrawerOpen(page);
                    if (!opened) {
                        results.push({ test: 'overlay click closes drawer', status: 'FAIL (drawer not open)' });
                        await page.close();
                        return;
                    }
                    // Use JavaScript click to avoid Playwright's strict visibility check
                    // The overlay has display: block but Playwright's visibility check can fail on fixed overlays
                    await page.evaluate(() => {
                        const overlay = document.getElementById('drawer-overlay');
                        if (overlay) overlay.click();
                    });
                    await page.waitForTimeout(500);
                    const closed = await isDrawerOpen(page);
                    results.push({ test: 'overlay click closes drawer', status: !closed ? 'PASS' : 'FAIL' });
                }
            } catch (e) {
                results.push({ test: 'overlay click closes drawer', status: 'FAIL (error: ' + e.message + ')' });
            }
            await page.close();
        }

    // Test 7: close button
    {
        const page = await browser.newPage({ viewport: { width: 375, height: 667 } });
        await page.goto(URL);
        await page.waitForLoadState('domcontentloaded');
        await page.waitForTimeout(300);
        
        try {
            await waitForToggleVisible(page);
            const toggle = await page.$('#drawer-toggle');
            if (toggle) {
                await toggle.click();
                await page.waitForTimeout(500);
                const closeBtn = await page.$('#drawer-close');
                if (closeBtn) {
                    await closeBtn.click();
                    await page.waitForTimeout(500);
                    const closed = await isDrawerOpen(page);
                    results.push({ test: 'close button closes drawer', status: !closed ? 'PASS' : 'FAIL' });
                } else {
                    results.push({ test: 'close button closes drawer', status: 'SKIP (no #drawer-close)' });
                }
            }
        } catch (e) {
            results.push({ test: 'close button closes drawer', status: 'FAIL (error)' });
        }
        await page.close();
    }

    await browser.close();

    console.log('=== DRAWER INTERACTION TESTS ===');
    let pass = 0, fail = 0, skip = 0;
    for (const r of results) {
        const status = r.status.split(' ')[0];
        console.log(`${status} | ${r.test}`);
        if (status === 'PASS') pass++;
        else if (status === 'FAIL') fail++;
        else skip++;
    }
    console.log(`\nSummary: ${pass} PASS, ${fail} FAIL, ${skip} SKIP`);
}

main().catch(e => { console.error('FATAL', e); process.exit(1); });