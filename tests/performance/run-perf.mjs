import fs from 'node:fs';
import path from 'node:path';

const BASE_URL = (process.env.BASE_URL || 'http://localhost:5186').replace(/\/$/, '');
const ADMIN_USERNAME = process.env.ADMIN_USERNAME || 'admin';
const ADMIN_PASSWORD = process.env.ADMIN_PASSWORD || 'Admin@123456';

function percentile(sorted, p) {
  if (sorted.length === 0) return 0;
  const idx = Math.min(sorted.length - 1, Math.ceil((p / 100) * sorted.length) - 1);
  return sorted[Math.max(0, idx)];
}

async function runPool({ name, endpoints, concurrency, durationMs, headers = {} }) {
  const latencies = [];
  let total = 0;
  let errors = 0;
  let status429 = 0;
  const start = Date.now();
  const end = start + durationMs;
  let counter = 0;

  async function worker() {
    while (Date.now() < end) {
      const ep = endpoints[counter++ % endpoints.length];
      const t0 = performance.now();
      try {
        const res = await fetch(`${BASE_URL}${ep}`, { headers });
        await res.arrayBuffer();
        const ms = performance.now() - t0;
        latencies.push(ms);
        total++;
        if (res.status === 429) {
          status429++;
          errors++;
        } else if (!res.ok) {
          errors++;
        }
      } catch {
        const ms = performance.now() - t0;
        latencies.push(ms);
        total++;
        errors++;
      }
    }
  }

  await Promise.all(Array.from({ length: concurrency }, () => worker()));
  const elapsedSec = (Date.now() - start) / 1000;
  latencies.sort((a, b) => a - b);
  const avg = latencies.length ? latencies.reduce((a, b) => a + b, 0) / latencies.length : 0;

  return {
    name,
    concurrency,
    durationSec: Number(elapsedSec.toFixed(1)),
    total,
    rps: Number((total / elapsedSec).toFixed(1)),
    avgMs: Number(avg.toFixed(1)),
    p50Ms: Number(percentile(latencies, 50).toFixed(1)),
    p95Ms: Number(percentile(latencies, 95).toFixed(1)),
    p99Ms: Number(percentile(latencies, 99).toFixed(1)),
    errorRate: Number((total ? (errors / total) * 100 : 0).toFixed(2)),
    status429,
  };
}

async function loginAdmin() {
  const res = await fetch(`${BASE_URL}/api/Auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'X-Requested-With': 'HeritageTrail',
      'X-Client-Type': 'mobile',
    },
    body: JSON.stringify({ username: ADMIN_USERNAME, password: ADMIN_PASSWORD }),
  });
  if (!res.ok) throw new Error(`Admin login failed (${res.status})`);
  const data = await res.json();
  return data.token;
}

async function runRateLimitResilience() {
  const burstPromises = Array.from({ length: 15 }, () =>
    fetch(`${BASE_URL}/api/Auth/login`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'X-Requested-With': 'HeritageTrail',
        'X-Forwarded-For': '203.0.113.50',
      },
      body: JSON.stringify({ username: 'perf_nonexistent', password: 'wrong' }),
    }).then((r) => r.status)
  );

  const probeT0 = performance.now();
  const probePromise = fetch(`${BASE_URL}/api/categories`, {
    headers: { 'X-Forwarded-For': '203.0.113.51' },
  }).then(async (r) => {
    await r.arrayBuffer();
    return { status: r.status, ms: Number((performance.now() - probeT0).toFixed(1)) };
  });

  const [burstStatuses, probe] = await Promise.all([Promise.all(burstPromises), probePromise]);
  const count429 = burstStatuses.filter((s) => s === 429).length;
  const count401 = burstStatuses.filter((s) => s === 401).length;
  return { count429, count401, probe };
}

async function main() {
  console.log(`Target: ${BASE_URL}`);
  const results = [];

  // Warmup
  await fetch(`${BASE_URL}/api/categories`).catch(() => {});

  // Scenario 1: Public Read Load (10 -> 50 VUs)
  results.push(await runPool({
    name: 'Public Read (10 VUs)',
    endpoints: ['/api/heritage-sites', '/api/heritage-sites/featured', '/api/categories', '/api/programmes', '/api/gallery', '/api/about-us', '/api/contact-us'],
    concurrency: 10,
    durationMs: 10000,
    headers: { 'X-Forwarded-For': '203.0.113.10' },
  }));

  results.push(await runPool({
    name: 'Public Read (50 VUs)',
    endpoints: ['/api/heritage-sites', '/api/heritage-sites/featured', '/api/categories', '/api/programmes', '/api/gallery', '/api/about-us', '/api/contact-us'],
    concurrency: 50,
    durationMs: 15000,
    headers: { 'X-Forwarded-For': '203.0.113.11' },
  }));

  // Scenario 2: Authenticated Mixed Load (25 VUs)
  let authResult = null;
  try {
    const token = await loginAdmin();
    authResult = await runPool({
      name: 'Auth Mixed Read (25 VUs)',
      endpoints: ['/api/Auth/me', '/api/heritage-sites', '/api/Admin/audit-logs?take=20', '/api/members', '/api/queries'],
      concurrency: 25,
      durationMs: 15000,
      headers: { Authorization: `Bearer ${token}`, 'X-Forwarded-For': '203.0.113.12' },
    });
    results.push(authResult);
  } catch (err) {
    console.warn(`Skipping auth scenario: ${err.message}`);
  }

  // Scenario 3: Stress Test (50 -> 100 -> 150 VUs)
  for (const vus of [50, 100, 150]) {
    results.push(await runPool({
      name: `Stress (${vus} VUs)`,
      endpoints: ['/api/heritage-sites', '/api/programmes'],
      concurrency: vus,
      durationMs: 10000,
      headers: { 'X-Forwarded-For': `203.0.113.${20 + vus}` },
    }));
  }

  // Scenario 4: Rate Limit Resilience
  const rl = await runRateLimitResilience();

  const lines = [
    `# Performance Test Report`,
    ``,
    `- **Target**: \`${BASE_URL}\``,
    `- **Date**: ${new Date().toISOString()}`,
    ``,
    `| Scenario | VUs | Duration | Total Req | RPS | Avg (ms) | p50 (ms) | p95 (ms) | p99 (ms) | Error % |`,
    `| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |`,
    ...results.map((r) =>
      `| ${r.name} | ${r.concurrency} | ${r.durationSec}s | ${r.total} | ${r.rps} | ${r.avgMs} | ${r.p50Ms} | ${r.p95Ms} | ${r.p99Ms} | ${r.errorRate}% |`
    ),
    ``,
    `## Rate Limit Resilience (15 rapid POST /api/Auth/login)`,
    `- **401 Unauthorized**: ${rl.count401}`,
    `- **429 Too Many Requests**: ${rl.count429}`,
    `- **Concurrent GET /api/categories probe**: HTTP ${rl.probe.status} in ${rl.probe.ms}ms`,
    ``,
  ];

  const report = lines.join('\n');
  console.log('\n' + report);

  const outPath = path.join('tests', 'performance', 'PERF_REPORT.md');
  fs.mkdirSync(path.dirname(outPath), { recursive: true });
  fs.writeFileSync(outPath, report, 'utf8');
  console.log(`Saved report to ${outPath}`);
}

main().catch((err) => {
  console.error(err);
  process.exit(1);
});
