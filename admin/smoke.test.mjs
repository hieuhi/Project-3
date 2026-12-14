import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';

test('admin build output exists', () => {
  assert.ok(fs.existsSync('dist/index.html'), 'dist/index.html should exist after build');
});

test('admin env config exports API_BASE_URL', () => {
  const envContent = fs.readFileSync('src/config/env.js', 'utf8');
  assert.match(envContent, /export const API_BASE_URL/);
});
