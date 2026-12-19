import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';

test('admin api.js has no localStorage or circular authService import', () => {
  const content = fs.readFileSync('src/services/api.js', 'utf8');
  assert.doesNotMatch(content, /localStorage/);
  assert.doesNotMatch(content, /authService/);
  assert.match(content, /credentials:\s*["']include["']/);
  assert.match(content, /"X-Requested-With":\s*"HeritageTrail"/);
});

test('admin authService.js uses cookie-based /api/Auth/me and /api/Admin/audit-logs', () => {
  const content = fs.readFileSync('src/services/authService.js', 'utf8');
  assert.doesNotMatch(content, /localStorage/);
  assert.match(content, /\/api\/Auth\/me/);
  assert.match(content, /\/api\/Auth\/logout/);
  assert.match(content, /\/api\/Admin\/audit-logs/);
});

test('admin QueriesPage includes topicFilter in useMemo dependencies', () => {
  const content = fs.readFileSync('src/pages/QueriesPage.jsx', 'utf8');
  assert.match(content, /\[data,\s*searchText,\s*statusFilter,\s*topicFilter\]/);
});

test('admin MembersPage exposes Lock/Unlock control', () => {
  const content = fs.readFileSync('src/pages/MembersPage.jsx', 'utf8');
  assert.match(content, /updateMemberStatus/);
  assert.match(content, /Lock this account\?/);
});
