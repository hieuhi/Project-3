import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { apiRequest } from '../services/api';
import { fetchAuthUser, logout, getAuditLogs } from '../services/authService';
import { API_BASE_URL } from '../config/env';

describe('admin services', () => {
  const originalFetch = globalThis.fetch;

  beforeEach(() => {
    vi.restoreAllMocks();
  });

  afterEach(() => {
    globalThis.fetch = originalFetch;
  });

  it('apiRequest sends cookie credentials, CSRF header, and retries once after 401 refresh', async () => {
    const mockFetch = vi
      .fn()
      .mockResolvedValueOnce(
        new Response(JSON.stringify({ message: 'Expired' }), {
          status: 401,
          headers: { 'content-type': 'application/json' },
        })
      )
      .mockResolvedValueOnce(
        new Response(JSON.stringify({ message: 'OK' }), {
          status: 200,
          headers: { 'content-type': 'application/json' },
        })
      )
      .mockResolvedValueOnce(
        new Response(JSON.stringify([{ id: 10 }]), {
          status: 200,
          headers: { 'content-type': 'application/json' },
        })
      );

    globalThis.fetch = mockFetch;
    const data = await getAuditLogs(25);

    expect(data).toEqual([{ id: 10 }]);
    expect(mockFetch).toHaveBeenCalledTimes(3);
    expect(mockFetch.mock.calls[0][0]).toBe(`${API_BASE_URL}/api/Admin/audit-logs?take=25`);
    expect(mockFetch.mock.calls[0][1].credentials).toBe('include');
    expect(mockFetch.mock.calls[0][1].headers['X-Requested-With']).toBe('HeritageTrail');
    expect(mockFetch.mock.calls[1][0]).toBe(`${API_BASE_URL}/api/Auth/refresh`);
  });

  it('fetchAuthUser calls /api/Auth/me and returns null for non-Admin users', async () => {
    globalThis.fetch = vi.fn().mockResolvedValueOnce(
      new Response(JSON.stringify({ username: 'alice', role: 'User' }), {
        status: 200,
        headers: { 'content-type': 'application/json' },
      })
    );

    const user = await fetchAuthUser();
    expect(user).toBeNull();
    expect(globalThis.fetch).toHaveBeenCalledWith(
      `${API_BASE_URL}/api/Auth/me`,
      expect.objectContaining({ credentials: 'include' })
    );
  });

  it('logout posts to /api/Auth/logout with credentials include and CSRF header', async () => {
    const mockFetch = vi.fn().mockResolvedValueOnce(
      new Response(JSON.stringify({ message: 'Logged out' }), {
        status: 200,
        headers: { 'content-type': 'application/json' },
      })
    );
    globalThis.fetch = mockFetch;

    await logout();
    expect(mockFetch).toHaveBeenCalledWith(
      `${API_BASE_URL}/api/Auth/logout`,
      expect.objectContaining({
        method: 'POST',
        credentials: 'include',
        headers: expect.objectContaining({ 'X-Requested-With': 'HeritageTrail' }),
      })
    );
  });
});
