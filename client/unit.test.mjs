import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import { JSDOM } from 'jsdom';
import createDOMPurify from 'dompurify';

const { window } = new JSDOM('');
const DOMPurify = createDOMPurify(window);

function sanitizeHtml(html) {
  if (!html) return '';
  return DOMPurify.sanitize(html, {
    USE_PROFILES: { html: true },
    FORBID_TAGS: ['script', 'iframe', 'object', 'embed', 'style', 'form', 'base'],
  });
}

function isAllowedMapUrl(candidate) {
  try {
    const parsed = new URL(candidate);
    const allowedHost = parsed.hostname === 'www.google.com' || parsed.hostname === 'maps.google.com';
    return parsed.protocol === 'https:' && allowedHost && parsed.pathname.startsWith('/maps');
  } catch {
    return false;
  }
}

test('DOMPurify blocks XSS vectors while preserving safe HTML', () => {
  const dirty =
    '<p>Hello <strong>Heritage</strong></p>' +
    '<script>alert(1)</script>' +
    '<svg onload="alert(2)"></svg>' +
    '<iframe src="https://evil.example"></iframe>' +
    '<form action="https://evil.example"></form>' +
    '<a href="javascript:alert(3)">click</a>' +
    '<a href="https://example.com">safe</a>';

  const clean = sanitizeHtml(dirty);
  assert.match(clean, /<p>Hello <strong>Heritage<\/strong><\/p>/);
  assert.match(clean, /https:\/\/example\.com/);
  assert.doesNotMatch(clean, /<script/i);
  assert.doesNotMatch(clean, /<iframe/i);
  assert.doesNotMatch(clean, /<form/i);
  assert.doesNotMatch(clean, /onload/i);
  assert.doesNotMatch(clean, /javascript:/i);
});

test('Google Maps embed URL whitelist allows only HTTPS Google Maps paths', () => {
  assert.equal(isAllowedMapUrl('https://www.google.com/maps/embed?pb=!1m18'), true);
  assert.equal(isAllowedMapUrl('https://maps.google.com/maps?q=Hanoi&output=embed'), true);
  assert.equal(isAllowedMapUrl('https://evil.com/?output=embed'), false);
  assert.equal(isAllowedMapUrl('http://maps.google.com/maps?q=Hanoi&output=embed'), false);
  assert.equal(isAllowedMapUrl('javascript:alert(1)'), false);
});

test('client api.ts uses credentials include, CSRF header, and DOMPurify', () => {
  const content = fs.readFileSync('src/app/api.ts', 'utf8');
  assert.match(content, /DOMPurify\.sanitize/);
  assert.match(content, /credentials:\s*["']include["']/);
  assert.match(content, /"X-Requested-With":\s*"HeritageTrail"/);
  assert.doesNotMatch(content, /localStorage/);
});
