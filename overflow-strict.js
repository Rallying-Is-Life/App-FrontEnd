const { chromium } = require('playwright');
const fs = require('fs');

const BASE = 'http://localhost:5046';
const pages = [
    '/', '/CanHelp', '/Statistics', '/Cars', '/Clubs', '/Drivers', '/CoDrivers',
    '/Rallies', '/RecoveryUnits', '/RescueUnits', '/Privacy', '/About',
    '/RallyProfile', '/Leaderboard', '/UserProfile', '/CarProfile', '/ClubProfile',
    '/PersonProfile', '/StageProfile', '/RecoveryProfile', '/EntryListSeeded',
    '/EntryListUnseeded', '/StageClassification', '/CrewDetail'
];
const viewports = {
    mobile: { width: 375, height: 667 },
    tablet: { width: 768, height: 1024 },
    desktop: { width: 1920, height: 1080 }
};

async function measureOverflow(page) {
    return await page.evaluate(() => {
        const scrollW = document.documentElement.scrollWidth;
        const innerW = window.innerWidth;
        return {
            overflow: scrollW > innerW,
            docWidth: scrollW,
            viewportWidth: innerW,
            excess: Math.max(0, scrollW - innerW)
        };
    });
}

async function main() {
    const browser = await chromium.launch({ headless: true });
    const results = [];
    let overflowCount = 0;

    for (const p of pages) {
        for (const [vpName, vpSize] of Object.entries(viewports)) {
            const page = await browser.newPage({ viewport: vpSize });
            try {
                await page.goto(BASE + p, { waitUntil: 'load', timeout: 30000 });
                await page.waitForTimeout(1000);
                const m = await measureOverflow(page);
                results.push({ page: p, viewport: vpName, ...m });
                if (m.overflow) overflowCount++;
                console.log(`${m.overflow ? 'OVERFLOW' : 'OK     '} ${p} [${vpName}]: doc=${m.docWidth} vp=${m.viewportWidth}${m.overflow ? ' EXCESS=' + m.excess : ''}`);
            } catch (e) {
                console.log(`ERROR  ${p} [${vpName}]: ${e.message.split('\n')[0]}`);
                results.push({ page: p, viewport: vpName, error: e.message.split('\n')[0] });
            }
            await page.close();
        }
    }
    await browser.close();

    console.log(`\nTotal: ${results.length}, Overflows: ${overflowCount}`);
    const out = process.argv[2] || 'overflow-strict.json';
    fs.writeFileSync(out, JSON.stringify({ total: results.length, overflows: overflowCount, method: 'strict documentElement.scrollWidth > window.innerWidth', results }, null, 2));
    console.log(`Written to ${out}`);
}

main().catch(e => { console.error('FATAL', e); process.exit(1); });