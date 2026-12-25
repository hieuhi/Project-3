import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import {
  sanitizeHtml,
  getSafeMapEmbedUrl,
  resolveImageUrl,
  apiRequest,
  API_BASE_URL,
} from '../api';

describe('client api helpers', () => {
  const originalFetch = globalThis.fetch;

  beforeEach(() => {
    vi.restoreAllMocks();
  });

  afterEach(() => {
    globalThis.fetch = originalFetch;
  });

  it('sanitizeHtml blocks XSS vectors while preserving safe HTML', () => {
    const dirty =
      '<p>Hello <strong>Heritage</strong></p>' +
      '<script>alert(1)</script>' +
      '<svg onload="alert(2)"></svg>' +
      '<iframe src="https://evil.example"></iframe>' +
      '<form action="https://evil.example"></form>' +
      '<a href="javascript:alert(3)">click</a>' +
      '<a href="https://example.com">safe</a>';

    const clean = sanitizeHtml(dirty);
    expect(clean).toContain('<p>Hello <strong>Heritage</strong></p>');
    expect(clean).toContain('https://example.com');
    expect(clean).not.toMatch(/<script/i);
    expect(clean).not.toMatch(/<iframe/i);
    expect(clean).not.toMatch(/<form/i);
    expect(clean).not.toMatch(/onload/i);
    expect(clean).not.toMatch(/javascript:/i);
  });

  it('getSafeMapEmbedUrl allows only HTTPS Google Maps URLs and extracts iframe src', () => {
    expect(getSafeMapEmbedUrl('https://www.google.com/maps/embed?pb=!1m18')).toBe(
      'https://www.google.com/maps/embed?pb=!1m18'
    );
    expect(
      getSafeMapEmbedUrl('<iframe src="https://maps.google.com/maps?q=Hue&output=embed"></iframe>')
    ).toBe('https://maps.google.com/maps?q=Hue&output=embed');

    expect(getSafeMapEmbedUrl('https://evil.com/?output=embed', 'Hanoi, Vietnam')).toBe(
      'https://maps.google.com/maps?q=Hanoi%2C%20Vietnam&output=embed'
    );
    expect(getSafeMapEmbedUrl('http://maps.google.com/maps?q=Hanoi&output=embed', 'Da Nang')).toBe(
      'https://maps.google.com/maps?q=Da%20Nang&output=embed'
    );
    expect(getSafeMapEmbedUrl('javascript:alert(1)', 'Hue')).toBe(
      'https://maps.google.com/maps?q=Hue&output=embed'
    );
  });

  it('resolveImageUrl keeps absolute URLs and prefixes relative uploads', () => {
    expect(resolveImageUrl(null)).toContain('placehold.co');
    expect(resolveImageUrl('https://cdn.example.com/a.jpg')).toBe('https://cdn.example.com/a.jpg');
    expect(resolveImageUrl('/uploads/a.jpg')).toBe(`${API_BASE_URL}/uploads/a.jpg`);
  });

  it('apiRequest sends credentials include, CSRF header, and performs single-flight 401 refresh', async () => {
    const mockFetch = vi
      .fn()
      // First protected call -> 401
      .mockResolvedValueOnce(
        new Response(JSON.stringify({ message: 'Unauthorized' }), {
          status: 401,
          headers: { 'content-type': 'application/json' },
        })
      )
      // Refresh call -> 200
      .mockResolvedValueOnce(
        new Response(JSON.stringify({ message: 'Refreshed' }), {
          status: 200,
          headers: { 'content-type': 'application/json' },
        })
      )
      // Retried call -> 200
      .mockResolvedValueOnce(
        new Response(JSON.stringify([{ id: 1 }]), {
          status: 200,
          headers: { 'content-type': 'application/json' },
        })
      );

    globalThis.fetch = mockFetch as typeof fetch;

    const result = await apiRequest('/api/queries/my');
    expect(result).toEqual([{ id: 1 }]);
    expect(mockFetch).toHaveBeenCalledTimes(3);

    const [firstUrl, firstOpts] = mockFetch.mock.calls[0];
    expect(firstUrl).toBe(`${API_BASE_URL}/api/queries/my`);
    expect(firstOpts.credentials).toBe('include');
    expect(firstOpts.headers['X-Requested-With']).toBe('HeritageTrail');

    const [refreshUrl, refreshOpts] = mockFetch.mock.calls[1];
    expect(refreshUrl).toBe(`${API_BASE_URL}/api/Auth/refresh`);
    expect(refreshOpts.method).toBe('POST');
    expect(refreshOpts.credentials).toBe('include');
  });
});
