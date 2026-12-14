import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';

test('client build output exists', () => {
  assert.ok(fs.existsSync('dist/index.html'), 'dist/index.html should exist after build');
});

test('client api config exports API_BASE_URL with env fallback', () => {
  const apiContent = fs.readFileSync('src/app/api.ts', 'utf8');
  assert.match(apiContent, /export const API_BASE_URL/);
  assert.match(apiContent, /import\.meta\.env\.VITE_API_BASE_URL/);
});
