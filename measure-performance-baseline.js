// Performance measurement: LCP, CLS, TBT per page × viewport (Chromium).
// Usage: node measure-performance.js [output.json]
const { chromium } = require('playwright');
const fs = require('fs');

const BASE = 'http://localhost:5046';
const pages = ["", "/CanHelp", "/Statistics", "/Cars"];
const viewports = {
    mobile: { width: 375, height: 667 },
    tablet: { width: 768, height: 1024 },
    desktop: { width: 1920, height: 1080 }
};

async function measure(browser, pagePath, vpName) {
    const page = await browser.newPage({ viewport: viewports[vpName] });

    // Collect CLS via buffered layout-shift entries
    await page.addInitScript(() => {
        window.__cls = 0;
        try {
            new PerformanceObserver((list) => {
                for (const entry of list.getEntries()) {
                    if (!entry.hadRecentInput) window.__cls += entry.value;
                }
            }).observe({ type: 'layout-shift', buffered: true });
        } catch (e) {}
        // LCP
        window.__lcp = 0;
        try {
            new PerformanceObserver((list) => {
                const entries = list.getEntries();
                if (entries.length) window.__lcp = entries[entries.length - 1].startTime;
            }).observe({ type: 'largest-contentful-paint', buffered: true });
        } catch (e) {}
        // Long tasks for TBT approximation (long tasks > 50ms after FCP)
        window.__longTasks = [];
        try {
            new PerformanceObserver((list) => {
                for (const entry of list.getEntries()) {
                    window.__longTasks.push({ start: entry.startTime, duration: entry.duration });
                }
            }).observe({ type: 'longtask', buffered: true });
        } catch (e) {}
    });

    const start = Date.now();
    try {
        await page.goto(BASE + pagePath, { waitUntil: 'load', timeout: 30000 });
    } catch (e) {
        await page.close();
        return { page: pagePath, viewport: vpName, error: 'load-failed: ' + e.message.split('\n')[0] };
    }
    // Let layout settle so LCP/CLS finalise
    await page.waitForTimeout(2000);

    const nav = await page.evaluate(() => {
        const nav = performance.getEntriesByType('navigation')[0] || {};
        return { ttfb: nav.responseStart || null, load: nav.loadEventEnd || null };
    });
    const vitals = await page.evaluate(() => ({
        lcp: window.__lcp || null,
        cls: window.__cls || 0,
        longTasks: window.__longTasks || []
    }));

    // TBT: sum of (duration - 50) for long tasks starting after FCP (~TTFB as proxy)
    const fcpProxy = nav.ttfb || 0;
    let tbt = 0;
    for (const t of vitals.longTasks) {
        if (t.start >= fcpProxy) tbt += Math.max(0, t.duration - 50);
    }

    await page.close();
    return {
        page: pagePath,
        viewport: vpName,
        ttfbMs: Math.round(nav.ttfb),
        lcpMs: vitals.lcp ? Math.round(vitals.lcp) : null,
        cls: Number(vitals.cls.toFixed(4)),
        tbtMs: Math.round(tbt),
        loadMs: nav.load ? Math.round(nav.load) : null,
        wallMs: Date.now() - start
    };
}

async function main() {
    const browser = await chromium.launch({ headless: true });
    const results = [];
    for (const p of pages) {
        for (const vp of ['mobile', 'tablet', 'desktop']) {
            const r = await measure(browser, p, vp);
            results.push(r);
            try { fs.writeFileSync('/tmp/perf-run.json', JSON.stringify(results, null, 2)); } catch(e) {}
            process.stderr.write(`${r.error ? 'ERR' : 'OK '} ${p} [${vp}]\n`);
        }
    }
    await browser.close();
    const out = process.argv[2] || 'perf-results.json';
    fs.writeFileSync(out, JSON.stringify(results, null, 2));
    console.log(`Wrote ${results.length} measurements to ${out}`);
}

main().catch(e => { console.error('FATAL', e); process.exit(1); });