# Performance Test Report

- **Target**: `http://localhost:5186`
- **Date**: 2026-12-19T11:04:36.331Z

| Scenario | VUs | Duration | Total Req | RPS | Avg (ms) | p50 (ms) | p95 (ms) | p99 (ms) | Error % |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Public Read (10 VUs) | 10 | 10s | 36888 | 3688.4 | 2.7 | 2.3 | 5.2 | 7 | 0% |
| Public Read (50 VUs) | 50 | 15s | 60643 | 4040.4 | 12.4 | 11.7 | 16.4 | 19.7 | 0% |
| Auth Mixed Read (25 VUs) | 25 | 15s | 51470 | 3430.9 | 7.3 | 6.8 | 10.9 | 13.6 | 0% |
| Stress (50 VUs) | 50 | 10s | 34292 | 3427.5 | 14.6 | 13.9 | 19.6 | 24.3 | 0% |
| Stress (100 VUs) | 100 | 10s | 33826 | 3379.9 | 29.6 | 28.8 | 36 | 42.8 | 0% |
| Stress (150 VUs) | 150 | 10s | 34852 | 3478.2 | 43 | 42.3 | 51 | 61.6 | 0% |

## Rate Limit Resilience (15 rapid POST /api/Auth/login)
- **401 Unauthorized**: 10
- **429 Too Many Requests**: 5
- **Concurrent GET /api/categories probe**: HTTP 200 in 27ms
